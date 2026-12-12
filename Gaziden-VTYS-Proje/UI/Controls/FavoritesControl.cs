using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.Data.Mock;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.UI.Theme;

namespace Gaziden_VTYS_Proje.UI.Controls
{
    public partial class FavoritesControl : UserControl
    {
        private sealed class FavoriteViewItem
        {
            public ListingPreviewModel Listing;
            public DateTime AddedAt;
        }

        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        private InMemoryListingStore _listingStore;
        private InMemoryFavoriteStore _favoriteStore;
        private InMemoryUserStore _userStore;
        private ListingStatus? _selectedStatusFilter;
        private bool _isInitializing;

        public event EventHandler ExploreListingsRequested;
        public event EventHandler<int> ListingSelected;

        public FavoritesControl()
        {
            InitializeComponent();
            ApplyTheme();

            BrandVisualHelper.EnableDoubleBuffering(flpFavorites);
            BrandVisualHelper.EnableDoubleBuffering(pnlFilterBar);
            BrandVisualHelper.EnableDoubleBuffering(pnlEmptyCard);

            PopulateSortOptions();
            UpdateStatusTabVisuals();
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
            if (!IsInDesignMode() && _listingStore != null && _favoriteStore != null)
            {
                RefreshData();
            }
        }

        private bool IsInDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode;
        }

        public void SetStores(InMemoryListingStore listingStore, InMemoryFavoriteStore favoriteStore)
        {
            _listingStore = listingStore;
            _favoriteStore = favoriteStore;
            if (!IsInDesignMode() && _listingStore != null && _favoriteStore != null)
            {
                RefreshData();
            }
        }

        public void SetUserStore(InMemoryUserStore userStore)
        {
            _userStore = userStore;
            if (!IsInDesignMode() && _listingStore != null && _favoriteStore != null)
            {
                RefreshData();
            }
        }

        private bool IsSellerActive(ListingPreviewModel listing)
        {
            if (listing == null || _userStore == null)
            {
                return true;
            }

            return _userStore.IsUserActive(listing.OwnerId);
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
                    items.Add(new FavoriteViewItem
                    {
                        Listing = listing,
                        AddedAt = fav.AddedAt
                    });
                }
            }

            int totalCount = items.Count;
            int activeCount = items.Count(x => x.Listing.Status == ListingStatus.Active && IsSellerActive(x.Listing));
            int inactiveCount = items.Count(x => x.Listing.Status == ListingStatus.Inactive || (x.Listing.Status == ListingStatus.Active && !IsSellerActive(x.Listing)));
            int soldCount = items.Count(x => x.Listing.Status == ListingStatus.Sold);
            int unavailableCount = inactiveCount + soldCount;

            lblTotalFavorites.Text = totalCount.ToString(TrCulture);
            lblActiveFavorites.Text = activeCount.ToString(TrCulture);
            lblUnavailableFavorites.Text = unavailableCount.ToString(TrCulture);

            btnAll.Text = string.Format(TrCulture, "Tümü ({0})", totalCount);
            btnActive.Text = string.Format(TrCulture, "Aktif ({0})", activeCount);
            btnInactive.Text = string.Format(TrCulture, "Pasif ({0})", inactiveCount);
            btnSold.Text = string.Format(TrCulture, "Satıldı ({0})", soldCount);

            ApplyFiltersAndRender(items);
        }

        private void ApplyFiltersAndRender(List<FavoriteViewItem> allFavorites)
        {
            IEnumerable<FavoriteViewItem> query = allFavorites;

            if (_selectedStatusFilter.HasValue)
            {
                ListingStatus status = _selectedStatusFilter.Value;
                query = query.Where(x => x.Listing.Status == status);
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
            EventHandler<int> handler = ListingSelected;
            if (handler != null)
            {
                handler(this, listingId);
            }
        }

        private void Card_FavoriteToggled(object sender, int listingId)
        {
            if (_favoriteStore != null && _listingStore != null)
            {
                _favoriteStore.RemoveFavorite(_listingStore.CurrentUserId, listingId);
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
