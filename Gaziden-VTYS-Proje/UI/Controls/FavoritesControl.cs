using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.Data.Mock;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.Security;
using Gaziden_VTYS_Proje.Services;
using Gaziden_VTYS_Proje.UI.Theme;

namespace Gaziden_VTYS_Proje.UI.Controls
{
    public partial class FavoritesControl : UserControl
    {
        private sealed class FavoriteViewItem
        {
            public ListingPreviewModel Listing;
            public DateTime AddedAt;
            public FavoriteDisplayCategory DisplayCategory;
            public bool CanOpenDetail;
        }

        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        private readonly List<FavoriteViewItem> _postgresFavorites = new List<FavoriteViewItem>();
        private readonly List<Image> _ownedCardImages = new List<Image>();
        private readonly HashSet<int> _inFlightFavoriteIds = new HashSet<int>();

        private InMemoryListingStore _listingStore;
        private InMemoryFavoriteStore _favoriteStore;
        private InMemoryUserStore _userStore;
        private FavoriteService _favoriteService;
        private SessionManager _sessionManager;
        private bool _isPostgresMode;
        private long _requestSequence;
        private CancellationTokenSource _loadCts;
        private CancellationTokenSource _mutationCts;
        private ListingStatus? _selectedStatusFilter;
        private bool _isInitializing;

        public event EventHandler ExploreListingsRequested;
        public event EventHandler<int> ListingSelected;
        public event EventHandler<int> FavoriteRemoved;
        public event EventHandler SessionInvalidated;

        public FavoritesControl()
        {
            InitializeComponent();
            ApplyTheme();

            BrandVisualHelper.EnableDoubleBuffering(flpFavorites);
            BrandVisualHelper.EnableDoubleBuffering(pnlFilterBar);
            BrandVisualHelper.EnableDoubleBuffering(pnlEmptyCard);

            PopulateSortOptions();
            UpdateStatusTabVisuals();
            Disposed += FavoritesControl_Disposed;
        }

        private void ApplyTheme()
        {
            BackColor = AppTheme.Background;
            lblTitle.ForeColor = AppTheme.TextPrimary;
            lblDescription.ForeColor = AppTheme.TextSecondary;

            AppTheme.ApplyPrimaryButton(btnExploreListings);
            AppTheme.ApplyPrimaryButton(btnEmptyExplore);

            pnlTotalCard.BackColor = AppTheme.Surface;
            pnlActiveCard.BackColor = AppTheme.Surface;
            pnlUnavailableCard.BackColor = AppTheme.Surface;

            lblTotalFavorites.ForeColor = AppTheme.TextPrimary;
            lblActiveFavorites.ForeColor = AppTheme.Success;
            lblUnavailableFavorites.ForeColor = AppTheme.TextSecondary;

            pnlFilterBar.BackColor = AppTheme.Surface;
            btnSearch.BackColor = AppTheme.Dark;
            btnSearch.ForeColor = AppTheme.Surface;
            btnSearch.FlatAppearance.MouseOverBackColor = AppTheme.DarkHover;

            btnClearFilters.BackColor = AppTheme.Surface;
            btnClearFilters.ForeColor = AppTheme.Dark;
            btnClearFilters.FlatAppearance.BorderColor = AppTheme.Border;

            lblResultCount.ForeColor = AppTheme.Dark;
            lblSortCaption.ForeColor = AppTheme.TextSecondary;

            flpFavorites.BackColor = AppTheme.Background;
            pnlEmptyState.BackColor = AppTheme.Background;
            pnlEmptyCard.BackColor = AppTheme.Surface;
            lblEmptyTitle.ForeColor = AppTheme.TextPrimary;
            lblEmptyDescription.ForeColor = AppTheme.TextSecondary;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            BrandVisualHelper.ApplyPlaceholder(txtSearch, "Favorilerinizde ara...");
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (IsInDesignMode())
            {
                return;
            }

            if (_isPostgresMode)
            {
                TriggerPostgresRefresh();
            }
            else if (_listingStore != null && _favoriteStore != null)
            {
                RefreshData();
            }
        }

        private bool IsInDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode;
        }

        public void SetPostgresServices(FavoriteService favoriteService, SessionManager sessionManager)
        {
            if (favoriteService == null)
            {
                throw new ArgumentNullException("favoriteService");
            }

            if (sessionManager == null)
            {
                throw new ArgumentNullException("sessionManager");
            }

            _favoriteService = favoriteService;
            _sessionManager = sessionManager;
            _isPostgresMode = true;
            _listingStore = null;
            _favoriteStore = null;
            _userStore = null;
        }

        public void CancelPendingOperations()
        {
            CancelTokenSourceSafely(_loadCts);
            CancelTokenSourceSafely(_mutationCts);
        }

        public async Task RefreshPostgresAsync()
        {
            if (!_isPostgresMode || IsDisposed)
            {
                return;
            }

            long mySeq = ++_requestSequence;
            CancellationTokenSource cts = ReplaceCancellationSource(ref _loadCts);
            SessionContext activeSession = _sessionManager != null ? _sessionManager.CurrentSession : null;

            lblResultCount.Text = "Favoriler yükleniyor...";
            MyFavoritesReadResult result = null;

            try
            {
                result = await _favoriteService.GetMyFavoritesAsync(cts.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            if (IsDisposed || !IsHandleCreated || mySeq != _requestSequence ||
                _sessionManager == null || !_sessionManager.IsSessionActive(activeSession))
            {
                if (result != null)
                {
                    result.DisposeOwnedImages();
                }
                return;
            }

            if (result == null || result.SessionInvalidated)
            {
                if (result != null)
                {
                    result.DisposeOwnedImages();
                }

                RaiseSessionInvalidated();
                return;
            }

            if (!result.IsSuccess)
            {
                result.DisposeOwnedImages();
                lblResultCount.Text = "Favoriler yüklenemedi";
                MessageBox.Show(
                    this,
                    string.IsNullOrWhiteSpace(result.ErrorMessage)
                        ? "Favorileriniz yüklenirken bir hata oluştu."
                        : result.ErrorMessage,
                    "Gaziden",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            ClearFavoriteCards();
            DisposeOwnedCardImages();
            _postgresFavorites.Clear();

            for (int i = 0; i < result.Items.Count; i++)
            {
                FavoriteListingItemModel item = result.Items[i];
                if (item == null || item.Listing == null)
                {
                    continue;
                }

                if (item.Listing.CoverImage != null)
                {
                    _ownedCardImages.Add(item.Listing.CoverImage);
                }

                _postgresFavorites.Add(new FavoriteViewItem
                {
                    Listing = item.Listing,
                    AddedAt = item.AddedAt,
                    DisplayCategory = item.DisplayCategory,
                    CanOpenDetail = item.CanOpenDetail
                });
            }

            UpdateCountersAndTabs(
                result.TotalCount,
                result.ActiveCount,
                result.UnavailableCount,
                result.SoldCount);

            ApplyFiltersAndRender(_postgresFavorites);
        }

        private async void TriggerPostgresRefresh()
        {
            await RefreshPostgresAsync();
        }

        public void SetStores(InMemoryListingStore listingStore, InMemoryFavoriteStore favoriteStore)
        {
            _listingStore = listingStore;
            _favoriteStore = favoriteStore;
            _isPostgresMode = false;
            if (!IsInDesignMode() && _listingStore != null && _favoriteStore != null)
            {
                RefreshData();
            }
        }

        public void SetUserStore(InMemoryUserStore userStore)
        {
            _userStore = userStore;
            if (!IsInDesignMode() && !_isPostgresMode && _listingStore != null && _favoriteStore != null)
            {
                RefreshData();
            }
        }

        private void PopulateSortOptions()
        {
            _isInitializing = true;
            try
            {
                cmbSort.Items.Clear();
                cmbSort.Items.Add("Son Favoriye Eklenenler");
                cmbSort.Items.Add("İlk Favoriye Eklenenler");
                cmbSort.Items.Add("Fiyat Artan");
                cmbSort.Items.Add("Fiyat Azalan");
                cmbSort.Items.Add("Model Yılı Azalan");
                cmbSort.Items.Add("Kilometre Artan");
                cmbSort.SelectedIndex = 0;
            }
            finally
            {
                _isInitializing = false;
            }
        }

        public void RefreshData()
        {
            if (_isPostgresMode)
            {
                ApplyFiltersAndRender(_postgresFavorites);
                return;
            }

            if (_listingStore == null || _favoriteStore == null)
            {
                return;
            }

            IReadOnlyList<FavoriteListingModel> userFavorites = _favoriteStore.GetFavoritesByUserId(_listingStore.CurrentUserId);
            List<FavoriteViewItem> items = new List<FavoriteViewItem>();

            foreach (FavoriteListingModel fav in userFavorites)
            {
                ListingPreviewModel listing = _listingStore.GetById(fav.ListingId);
                if (listing != null)
                {
                    bool isVisible = _listingStore.IsListingVisible(listing, _userStore);
                    listing.IsPubliclyVisible = isVisible;
                    FavoriteDisplayCategory category = FavoriteDisplayClassifier.Classify(listing.Status, isVisible);

                    items.Add(new FavoriteViewItem
                    {
                        Listing = listing,
                        AddedAt = fav.AddedAt,
                        DisplayCategory = category,
                        CanOpenDetail = category == FavoriteDisplayCategory.Active
                    });
                }
            }

            int totalCount = items.Count;
            int activeCount = items.Count(x => x.DisplayCategory == FavoriteDisplayCategory.Active);
            int soldCount = items.Count(x => x.DisplayCategory == FavoriteDisplayCategory.Sold);
            int unavailableCount = items.Count(x => x.DisplayCategory == FavoriteDisplayCategory.Unavailable);

            UpdateCountersAndTabs(totalCount, activeCount, unavailableCount, soldCount);
            ApplyFiltersAndRender(items);
        }

        private void UpdateCountersAndTabs(int totalCount, int activeCount, int unavailableCount, int soldCount)
        {
            int nonActiveCount = unavailableCount + soldCount;

            lblTotalFavorites.Text = totalCount.ToString(TrCulture);
            lblActiveFavorites.Text = activeCount.ToString(TrCulture);
            lblUnavailableFavorites.Text = nonActiveCount.ToString(TrCulture);

            btnAll.Text = string.Format(TrCulture, "Tümü ({0})", totalCount);
            btnActive.Text = string.Format(TrCulture, "Aktif ({0})", activeCount);
            btnInactive.Text = string.Format(TrCulture, "Yayında Değil ({0})", unavailableCount);
            btnSold.Text = string.Format(TrCulture, "Satıldı ({0})", soldCount);
        }

        private void ApplyFiltersAndRender(List<FavoriteViewItem> allFavorites)
        {
            IEnumerable<FavoriteViewItem> query = allFavorites;

            if (_selectedStatusFilter.HasValue)
            {
                ListingStatus status = _selectedStatusFilter.Value;
                if (status == ListingStatus.Active)
                {
                    query = query.Where(x => x.DisplayCategory == FavoriteDisplayCategory.Active);
                }
                else if (status == ListingStatus.Sold)
                {
                    query = query.Where(x => x.DisplayCategory == FavoriteDisplayCategory.Sold);
                }
                else
                {
                    query = query.Where(x => x.DisplayCategory == FavoriteDisplayCategory.Unavailable);
                }
            }

            string searchTerm = (txtSearch.Text ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(searchTerm))
            {
                CompareInfo compare = TrCulture.CompareInfo;
                string normalizedId = searchTerm.TrimStart('#');
                query = query.Where(item =>
                    item.Listing.Id.ToString(TrCulture).IndexOf(normalizedId, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    compare.IndexOf(item.Listing.Title ?? string.Empty, searchTerm, CompareOptions.IgnoreCase) >= 0 ||
                    compare.IndexOf(item.Listing.Brand ?? string.Empty, searchTerm, CompareOptions.IgnoreCase) >= 0 ||
                    compare.IndexOf(item.Listing.Model ?? string.Empty, searchTerm, CompareOptions.IgnoreCase) >= 0);
            }

            query = ApplySorting(query);
            List<FavoriteViewItem> filtered = query.ToList();

            lblResultCount.Text = string.Format(TrCulture, "{0} favori ilan", filtered.Count);

            if (filtered.Count == 0)
            {
                ShowEmptyState(allFavorites.Count, searchTerm);
                return;
            }

            pnlEmptyState.Visible = false;
            flpFavorites.Visible = true;
            RenderFavoriteCards(filtered);
        }

        private IEnumerable<FavoriteViewItem> ApplySorting(IEnumerable<FavoriteViewItem> source)
        {
            string sort = cmbSort.SelectedItem as string;
            switch (sort)
            {
                case "İlk Favoriye Eklenenler":
                    return source.OrderBy(x => x.AddedAt).ThenBy(x => x.Listing.Id);
                case "Fiyat Artan":
                    return source.OrderBy(x => x.Listing.Price).ThenByDescending(x => x.AddedAt);
                case "Fiyat Azalan":
                    return source.OrderByDescending(x => x.Listing.Price).ThenByDescending(x => x.AddedAt);
                case "Model Yılı Azalan":
                    return source.OrderByDescending(x => x.Listing.ModelYear).ThenByDescending(x => x.AddedAt);
                case "Kilometre Artan":
                    return source.OrderBy(x => x.Listing.Mileage).ThenByDescending(x => x.AddedAt);
                default:
                    return source.OrderByDescending(x => x.AddedAt).ThenByDescending(x => x.Listing.Id);
            }
        }

        private void RenderFavoriteCards(List<FavoriteViewItem> items)
        {
            flpFavorites.SuspendLayout();
            try
            {
                ClearFavoriteCards();

                foreach (FavoriteViewItem item in items)
                {
                    ListingCardControl card = new ListingCardControl();
                    card.AutoToggleModelOnFavoriteClick = false;
                    card.ShowStatusBadge = true;
                    card.BindListing(item.Listing);
                    if (_inFlightFavoriteIds.Contains(item.Listing.Id))
                    {
                        card.SetFavoriteBusy(true);
                    }
                    card.ListingClicked += Card_ListingClicked;
                    card.FavoriteToggled += Card_FavoriteToggled;
                    flpFavorites.Controls.Add(card);
                }
            }
            finally
            {
                flpFavorites.ResumeLayout(true);
            }
        }

        private void ClearFavoriteCards()
        {
            if (flpFavorites == null)
            {
                return;
            }

            while (flpFavorites.Controls.Count > 0)
            {
                Control ctrl = flpFavorites.Controls[0];
                flpFavorites.Controls.RemoveAt(0);

                ListingCardControl card = ctrl as ListingCardControl;
                if (card != null)
                {
                    card.ListingClicked -= Card_ListingClicked;
                    card.FavoriteToggled -= Card_FavoriteToggled;
                }

                ctrl.Dispose();
            }
        }

        private void DisposeOwnedCardImages()
        {
            for (int i = 0; i < _ownedCardImages.Count; i++)
            {
                if (_ownedCardImages[i] != null)
                {
                    _ownedCardImages[i].Dispose();
                }
            }

            _ownedCardImages.Clear();
        }

        private void FavoritesControl_Disposed(object sender, EventArgs e)
        {
            CancelPendingOperations();
            if (_loadCts != null)
            {
                _loadCts.Dispose();
                _loadCts = null;
            }

            if (_mutationCts != null)
            {
                _mutationCts.Dispose();
                _mutationCts = null;
            }

            DisposeOwnedCardImages();
        }

        private void ShowEmptyState(int totalFavoritesCount, string searchTerm)
        {
            ClearFavoriteCards();
            flpFavorites.Visible = false;
            pnlEmptyState.Visible = true;

            if (totalFavoritesCount == 0)
            {
                lblEmptyTitle.Text = "Henüz favori ilanınız bulunmuyor.";
                lblEmptyDescription.Text = "Beğendiğiniz araçları favorilerinize ekleyerek daha sonra kolayca ulaşabilirsiniz.";
                btnEmptyExplore.Visible = true;
                btnEmptyClearFilters.Visible = false;
            }
            else
            {
                lblEmptyTitle.Text = "Aramanıza uygun favori ilan bulunamadı.";
                lblEmptyDescription.Text = !string.IsNullOrEmpty(searchTerm)
                    ? "Farklı anahtar kelimeler deneyebilir veya filtreleri temizleyebilirsiniz."
                    : "Seçili durumda favori ilanınız bulunmuyor. Tüm favorilerinizi görmek için filtreleri temizleyebilirsiniz.";
                btnEmptyExplore.Visible = false;
                btnEmptyClearFilters.Visible = true;
            }

            int x = Math.Max(12, (pnlEmptyCard.ClientSize.Width - flpEmptyActions.Width) / 2);
            flpEmptyActions.Location = new Point(x, 160);
        }

        public void SelectStatusTab(ListingStatus? statusFilter)
        {
            _selectedStatusFilter = statusFilter;
            UpdateStatusTabVisuals();
            RefreshData();
        }

        public void SetSearchText(string text)
        {
            txtSearch.Text = text ?? string.Empty;
            RefreshData();
        }

        public void ClearFilters()
        {
            _isInitializing = true;
            try
            {
                _selectedStatusFilter = null;
                txtSearch.Text = string.Empty;
                cmbSort.SelectedIndex = 0;
            }
            finally
            {
                _isInitializing = false;
            }

            UpdateStatusTabVisuals();
            RefreshData();
        }

        private void UpdateStatusTabVisuals()
        {
            StyleTabButton(btnAll, !_selectedStatusFilter.HasValue);
            StyleTabButton(btnActive, _selectedStatusFilter == ListingStatus.Active);
            StyleTabButton(btnInactive, _selectedStatusFilter == ListingStatus.Inactive);
            StyleTabButton(btnSold, _selectedStatusFilter == ListingStatus.Sold);
        }

        private static void StyleTabButton(Button button, bool isActive)
        {
            button.BackColor = isActive ? AppTheme.Primary : AppTheme.Surface;
            button.ForeColor = isActive ? AppTheme.Dark : AppTheme.TextSecondary;
            button.FlatAppearance.BorderColor = isActive ? AppTheme.Primary : AppTheme.Border;
            button.Font = new Font(
                isActive ? AppTheme.FontFamilySemibold : AppTheme.FontFamily,
                9.25F,
                isActive ? FontStyle.Bold : FontStyle.Regular);
        }

        private void StatusTab_Click(object sender, EventArgs e)
        {
            if (sender == btnAll)
            {
                SelectStatusTab(null);
            }
            else if (sender == btnActive)
            {
                SelectStatusTab(ListingStatus.Active);
            }
            else if (sender == btnInactive)
            {
                SelectStatusTab(ListingStatus.Inactive);
            }
            else if (sender == btnSold)
            {
                SelectStatusTab(ListingStatus.Sold);
            }
        }

        private void BtnExploreListings_Click(object sender, EventArgs e)
        {
            EventHandler handler = ExploreListingsRequested;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void TxtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                RefreshData();
            }
        }

        private void BtnClearFilters_Click(object sender, EventArgs e)
        {
            ClearFilters();
        }

        private void CmbSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isInitializing)
            {
                return;
            }
            RefreshData();
        }

        private void Card_ListingClicked(object sender, int listingId)
        {
            if (_isPostgresMode)
            {
                FavoriteViewItem item = _postgresFavorites.FirstOrDefault(x => x.Listing != null && x.Listing.Id == listingId);
                if (item == null || !item.CanOpenDetail)
                {
                    MessageBox.Show(
                        this,
                        "Bu ilan şu anda yayında olmadığı için detayları görüntülenemiyor. Dilerseniz favorilerinizden kaldırabilirsiniz.",
                        "Gaziden",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }
            }

            EventHandler<int> handler = ListingSelected;
            if (handler != null)
            {
                handler(this, listingId);
            }
        }

        private async void Card_FavoriteToggled(object sender, int listingId)
        {
            if (_isPostgresMode)
            {
                await RemovePostgresFavoriteAsync(sender as ListingCardControl, listingId);
                return;
            }

            if (_favoriteStore != null && _listingStore != null)
            {
                _favoriteStore.RemoveFavorite(_listingStore.CurrentUserId, listingId);
            }
        }

        private async Task RemovePostgresFavoriteAsync(ListingCardControl card, int listingId)
        {
            if (!_isPostgresMode || _favoriteService == null || listingId <= 0 || _inFlightFavoriteIds.Contains(listingId))
            {
                return;
            }

            SessionContext activeSession = _sessionManager != null ? _sessionManager.CurrentSession : null;
            _inFlightFavoriteIds.Add(listingId);
            if (card != null && !card.IsDisposed)
            {
                card.SetFavoriteBusy(true);
            }

            if (_mutationCts == null || _mutationCts.IsCancellationRequested)
            {
                _mutationCts = new CancellationTokenSource();
            }

            FavoriteMutationResult result = null;
            try
            {
                result = await _favoriteService.RemoveFavoriteAsync(listingId, _mutationCts.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            finally
            {
                _inFlightFavoriteIds.Remove(listingId);
                if (card != null && !card.IsDisposed)
                {
                    card.SetFavoriteBusy(false);
                }
            }

            if (IsDisposed || !IsHandleCreated ||
                _sessionManager == null || !_sessionManager.IsSessionActive(activeSession))
            {
                return;
            }

            if (result == null || result.SessionInvalidated)
            {
                RaiseSessionInvalidated();
                return;
            }

            if (!result.IsSuccess)
            {
                MessageBox.Show(
                    this,
                    string.IsNullOrWhiteSpace(result.ErrorMessage)
                        ? "İlan favorilerden kaldırılamadı."
                        : result.ErrorMessage,
                    "Gaziden",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                if (result.IsCommitOutcomeUncertain)
                {
                    await RefreshPostgresAsync();
                }
                return;
            }

            EventHandler<int> removedHandler = FavoriteRemoved;
            if (removedHandler != null)
            {
                removedHandler(this, listingId);
            }

            await RefreshPostgresAsync();
        }

        private void RaiseSessionInvalidated()
        {
            EventHandler handler = SessionInvalidated;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        private static CancellationTokenSource ReplaceCancellationSource(ref CancellationTokenSource field)
        {
            CancellationTokenSource previous = field;
            CancellationTokenSource next = new CancellationTokenSource();
            field = next;
            CancelTokenSourceSafely(previous);
            return next;
        }

        private static void CancelTokenSourceSafely(CancellationTokenSource cts)
        {
            if (cts == null)
            {
                return;
            }

            try
            {
                if (!cts.IsCancellationRequested)
                {
                    cts.Cancel();
                }
            }
            catch (ObjectDisposedException)
            {
            }
        }

        private void PnlHeaderHeart_Paint(object sender, PaintEventArgs e)
        {
            BrandVisualHelper.DrawHeartIcon(e.Graphics, pnlHeaderHeart.ClientRectangle, isFavorite: true);
        }

        private void PnlEmptyHeart_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle((pnlEmptyHeart.Width - 40) / 2, 3, 40, 40);
            BrandVisualHelper.DrawHeartIcon(e.Graphics, rect, isFavorite: false);
        }

        private void CardBorder_Paint(object sender, PaintEventArgs e)
        {
            Panel p = sender as Panel;
            if (p != null)
            {
                BrandVisualHelper.DrawRoundedCardBorder(e.Graphics, p.Size, AppTheme.CardBorder, 6, 1);
            }
        }
    }
}
