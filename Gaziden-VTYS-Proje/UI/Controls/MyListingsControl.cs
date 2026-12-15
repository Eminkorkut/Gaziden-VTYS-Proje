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
    public partial class MyListingsControl : UserControl
    {
        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        private readonly List<Bitmap> _rowThumbnails = new List<Bitmap>();
        private readonly List<ListingPreviewModel> _postgresListings = new List<ListingPreviewModel>();
        private InMemoryListingStore _listingStore;
        private ListingService _listingService;
        private SessionManager _sessionManager;
        private bool _isPostgresMode;
        private bool _isMutating;
        private CancellationTokenSource _loadCts;
        private ListingStatus? _selectedStatusFilter;
        private int _contextListingId;
        private bool _isInitializing;

        public event EventHandler CreateListingRequested;
        public event EventHandler<int> ViewListingRequested;
        public event EventHandler<int> EditListingRequested;
        public event EventHandler SessionInvalidated;

        public MyListingsControl()
        {
            InitializeComponent();
            ApplyTheme();

            BrandVisualHelper.EnableDoubleBuffering(dgvMyListings);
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

            AppTheme.ApplyPrimaryButton(btnCreateListing);
            AppTheme.ApplyPrimaryButton(btnEmptyCreateListing);

            pnlTotalListings.BackColor = AppTheme.Surface;
            pnlActiveListings.BackColor = AppTheme.Surface;
            pnlInactiveListings.BackColor = AppTheme.Surface;
            pnlSoldListings.BackColor = AppTheme.Surface;

            lblTotalCount.ForeColor = AppTheme.TextPrimary;
            lblActiveCount.ForeColor = AppTheme.Success;
            lblInactiveCount.ForeColor = AppTheme.TextSecondary;
            lblSoldCount.ForeColor = AppTheme.Dark;

            pnlFilterBar.BackColor = AppTheme.Surface;
            btnSearch.BackColor = AppTheme.Dark;
            btnSearch.ForeColor = AppTheme.Surface;
            btnSearch.FlatAppearance.MouseOverBackColor = AppTheme.DarkHover;

            btnClearFilters.BackColor = AppTheme.Surface;
            btnClearFilters.ForeColor = AppTheme.Dark;
            btnClearFilters.FlatAppearance.BorderColor = AppTheme.Border;

            lblResultCount.ForeColor = AppTheme.Dark;
            lblSortCaption.ForeColor = AppTheme.TextSecondary;

            dgvMyListings.BackgroundColor = AppTheme.Surface;
            dgvMyListings.ColumnHeadersDefaultCellStyle.BackColor = AppTheme.Dark;
            dgvMyListings.ColumnHeadersDefaultCellStyle.ForeColor = AppTheme.Surface;
            dgvMyListings.GridColor = AppTheme.Divider;

            pnlEmptyState.BackColor = AppTheme.Background;
            pnlEmptyCard.BackColor = AppTheme.Surface;
            lblEmptyTitle.ForeColor = AppTheme.TextPrimary;
            lblEmptySubtitle.ForeColor = AppTheme.TextSecondary;
            miDelete.ForeColor = AppTheme.Error;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            BrandVisualHelper.ApplyPlaceholder(txtSearch, "İlan no, başlık, marka veya model ara...");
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
                BeginPostgresRefresh();
            }
            else if (_listingStore != null)
            {
                RefreshData();
            }
        }

        public void SetPostgresServices(ListingService listingService, SessionManager sessionManager)
        {
            if (listingService == null)
            {
                throw new ArgumentNullException("listingService");
            }

            if (sessionManager == null)
            {
                throw new ArgumentNullException("sessionManager");
            }

            _listingService = listingService;
            _sessionManager = sessionManager;
            _isPostgresMode = true;
            _listingStore = null;
        }

        public void CancelPendingOperations()
        {
            if (_loadCts != null)
            {
                try
                {
                    if (!_loadCts.IsCancellationRequested)
                    {
                        _loadCts.Cancel();
                    }
                }
                catch (ObjectDisposedException)
                {
                }
            }
        }

        private async void BeginPostgresRefresh()
        {
            await RefreshPostgresAsync();
        }

        public async Task RefreshPostgresAsync(int? selectListingIdAfterRefresh = null)
        {
            if (!_isPostgresMode || IsDisposed)
            {
                return;
            }

            CancellationTokenSource prev = _loadCts;
            CancellationTokenSource cts = new CancellationTokenSource();
            _loadCts = cts;
            if (prev != null)
            {
                try
                {
                    if (!prev.IsCancellationRequested)
                    {
                        prev.Cancel();
                    }
                }
                catch (ObjectDisposedException)
                {
                }
            }

            SessionContext activeSession = _sessionManager != null ? _sessionManager.CurrentSession : null;
            lblResultCount.Text = "İlanlarınız yükleniyor...";

            MyListingsReadResult result;
            try
            {
                result = await _listingService.GetMyListingsAsync(cts.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            if (IsDisposed || !IsHandleCreated || cts.IsCancellationRequested ||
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

                EventHandler inv = SessionInvalidated;
                if (inv != null)
                {
                    inv(this, EventArgs.Empty);
                }
                return;
            }

            if (!result.IsSuccess)
            {
                result.DisposeOwnedImages();
                lblResultCount.Text = "İlanlar yüklenemedi";
                MessageBox.Show(
                    this,
                    result.ErrorMessage ?? "İlanlarınız yüklenirken bir hata oluştu.",
                    "Gaziden",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DisposePostgresListingImages();
            _postgresListings.Clear();
            _postgresListings.AddRange(result.Listings);

            lblTotalCount.Text = result.TotalCount.ToString(TrCulture);
            lblActiveCount.Text = result.ActiveCount.ToString(TrCulture);
            lblInactiveCount.Text = result.InactiveCount.ToString(TrCulture);
            lblSoldCount.Text = result.SoldCount.ToString(TrCulture);

            btnAll.Text = string.Format(TrCulture, "Tüm İlanlar ({0})", result.TotalCount);
            btnActive.Text = string.Format(TrCulture, "Aktif ({0})", result.ActiveCount);
            btnInactive.Text = string.Format(TrCulture, "Pasif ({0})", result.InactiveCount);
            btnSold.Text = string.Format(TrCulture, "Satıldı ({0})", result.SoldCount);

            ApplyFiltersAndRender(_postgresListings);

            if (selectListingIdAfterRefresh.HasValue)
            {
                SelectRowByListingId(selectListingIdAfterRefresh.Value);
            }
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            CancelPendingOperations();
            if (_loadCts != null)
            {
                _loadCts.Dispose();
                _loadCts = null;
            }
            DisposePostgresListingImages();
            base.OnHandleDestroyed(e);
        }

        private void DisposePostgresListingImages()
        {
            for (int i = 0; i < _postgresListings.Count; i++)
            {
                if (_postgresListings[i] != null && _postgresListings[i].CoverImage != null)
                {
                    _postgresListings[i].CoverImage.Dispose();
                    _postgresListings[i].CoverImage = null;
                }
            }
        }

        private bool IsInDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode;
        }

        public void SetListingStore(InMemoryListingStore store)
        {
            _listingStore = store;
            if (!IsInDesignMode() && _listingStore != null)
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
                cmbSort.Items.Add("En Yeni İlanlar");
                cmbSort.Items.Add("En Eski İlanlar");
                cmbSort.Items.Add("Fiyat Artan");
                cmbSort.Items.Add("Fiyat Azalan");
                cmbSort.Items.Add("Model Yılı Artan");
                cmbSort.Items.Add("Model Yılı Azalan");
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
                ApplyFiltersAndRender(_postgresListings);
                return;
            }

            if (_listingStore == null)
            {
                return;
            }

            List<ListingPreviewModel> ownerListings = _listingStore
                .GetByOwnerId(_listingStore.CurrentUserId)
                .ToList();

            int totalCount = ownerListings.Count;
            int activeCount = ownerListings.Count(x => x.Status == ListingStatus.Active);
            int inactiveCount = ownerListings.Count(x => x.Status == ListingStatus.Inactive);
            int soldCount = ownerListings.Count(x => x.Status == ListingStatus.Sold);

            lblTotalCount.Text = totalCount.ToString(TrCulture);
            lblActiveCount.Text = activeCount.ToString(TrCulture);
            lblInactiveCount.Text = inactiveCount.ToString(TrCulture);
            lblSoldCount.Text = soldCount.ToString(TrCulture);

            btnAll.Text = string.Format(TrCulture, "Tüm İlanlar ({0})", totalCount);
            btnActive.Text = string.Format(TrCulture, "Aktif ({0})", activeCount);
            btnInactive.Text = string.Format(TrCulture, "Pasif ({0})", inactiveCount);
            btnSold.Text = string.Format(TrCulture, "Satıldı ({0})", soldCount);

            ApplyFiltersAndRender(ownerListings);
        }

        private void ApplyFiltersAndRender(List<ListingPreviewModel> ownerListings)
        {
            IEnumerable<ListingPreviewModel> query = ownerListings;

            if (_selectedStatusFilter.HasValue)
            {
                ListingStatus targetStatus = _selectedStatusFilter.Value;
                query = query.Where(x => x.Status == targetStatus);
            }

            string searchTerm = (txtSearch.Text ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(searchTerm))
            {
                CompareInfo compare = TrCulture.CompareInfo;
                string normalizedIdSearch = searchTerm.TrimStart('#');
                query = query.Where(item =>
                    item.Id.ToString(TrCulture).IndexOf(normalizedIdSearch, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    compare.IndexOf(item.Title ?? string.Empty, searchTerm, CompareOptions.IgnoreCase) >= 0 ||
                    compare.IndexOf(item.Brand ?? string.Empty, searchTerm, CompareOptions.IgnoreCase) >= 0 ||
                    compare.IndexOf(item.Model ?? string.Empty, searchTerm, CompareOptions.IgnoreCase) >= 0);
            }

            query = ApplySorting(query);
            List<ListingPreviewModel> filtered = query.ToList();

            lblResultCount.Text = string.Format(TrCulture, "{0} ilan bulundu", filtered.Count);

            if (filtered.Count == 0)
            {
                ShowEmptyState(ownerListings.Count, searchTerm);
                return;
            }

            pnlEmptyState.Visible = false;
            dgvMyListings.Visible = true;
            PopulateGridRows(filtered);
        }

        private IEnumerable<ListingPreviewModel> ApplySorting(IEnumerable<ListingPreviewModel> source)
        {
            string sort = cmbSort.SelectedItem as string;
            switch (sort)
            {
                case "En Eski İlanlar":
                    return source.OrderBy(x => x.ListingDate).ThenBy(x => x.Id);
                case "Fiyat Artan":
                    return source.OrderBy(x => x.Price).ThenByDescending(x => x.ListingDate);
                case "Fiyat Azalan":
                    return source.OrderByDescending(x => x.Price).ThenByDescending(x => x.ListingDate);
                case "Model Yılı Artan":
                    return source.OrderBy(x => x.ModelYear).ThenByDescending(x => x.ListingDate);
                case "Model Yılı Azalan":
                    return source.OrderByDescending(x => x.ModelYear).ThenByDescending(x => x.ListingDate);
                default:
                    return source.OrderByDescending(x => x.ListingDate).ThenByDescending(x => x.Id);
            }
        }

        private void ShowEmptyState(int totalOwnerCount, string searchTerm)
        {
            dgvMyListings.Rows.Clear();
            DisposeRowThumbnails();
            dgvMyListings.Visible = false;
            pnlEmptyState.Visible = true;

            if (totalOwnerCount == 0)
            {
                lblEmptyTitle.Text = "Henüz bir ilanınız bulunmuyor.";
                lblEmptySubtitle.Text = "İlk ilanınızı oluşturarak aracınızı satışa çıkarabilirsiniz.";
                btnEmptyCreateListing.Visible = true;
                btnEmptyClearFilters.Visible = false;
            }
            else if (!string.IsNullOrEmpty(searchTerm))
            {
                lblEmptyTitle.Text = "Aramanıza uygun ilan bulunamadı.";
                lblEmptySubtitle.Text = "Farklı anahtar kelimeler deneyebilir veya aktif filtreleri temizleyebilirsiniz.";
                btnEmptyCreateListing.Visible = false;
                btnEmptyClearFilters.Visible = true;
            }
            else
            {
                string statusName = _selectedStatusFilter.HasValue
                    ? _selectedStatusFilter.Value.ToTurkishText()
                    : string.Empty;
                lblEmptyTitle.Text = string.Format(TrCulture, "{0} ilanınız bulunmuyor.", statusName);
                lblEmptySubtitle.Text = "Diğer sekmeleri inceleyebilir veya yeni bir ilan oluşturabilirsiniz.";
                btnEmptyCreateListing.Visible = true;
                btnEmptyClearFilters.Visible = true;
            }

            CenterEmptyActions();
        }

        private void CenterEmptyActions()
        {
            int x = Math.Max(12, (pnlEmptyCard.ClientSize.Width - flpEmptyActions.Width) / 2);
            flpEmptyActions.Location = new Point(x, 120);
        }

        private void PopulateGridRows(List<ListingPreviewModel> listings)
        {
            int? selectedListingId = GetSelectedListingId();

            dgvMyListings.SuspendLayout();
            try
            {
                dgvMyListings.Rows.Clear();
                DisposeRowThumbnails();

                foreach (ListingPreviewModel item in listings)
                {
                    Bitmap thumb = CreateRowThumbnail(item);
                    _rowThumbnails.Add(thumb);

                    string infoText = string.Format(
                        TrCulture,
                        "{0}\r\n{1} {2} • {3} • {4:N0} km",
                        item.Title,
                        item.Brand,
                        item.Model,
                        item.ModelYear,
                        item.Mileage);

                    string statusDisplay = item.IsRestricted
                        ? string.Format(TrCulture, "{0} (Yönetici Kısıtlamalı)", item.Status.ToTurkishText())
                        : item.Status.ToTurkishText();

                    if (item.IsRestricted && !string.IsNullOrWhiteSpace(item.ModerationReason))
                    {
                        string notePart = string.IsNullOrWhiteSpace(item.ModerationNote) ? string.Empty : " — " + item.ModerationNote;
                        infoText += string.Format(TrCulture, "\r\n[Kısıtlama: {0}{1}]", item.ModerationReason, notePart);
                    }

                    int rowIndex = dgvMyListings.Rows.Add(
                        thumb,
                        "#" + item.Id.ToString(TrCulture),
                        infoText,
                        string.Format(TrCulture, "{0:N0} TL", item.Price),
                        item.ListingDate.ToString("dd.MM.yyyy", TrCulture),
                        statusDisplay,
                        "İşlemler ▾");

                    DataGridViewRow row = dgvMyListings.Rows[rowIndex];
                    row.Tag = item.Id;
                    row.Cells["colInfo"].Style.WrapMode = DataGridViewTriState.True;
                    row.Cells["colPrice"].Style.Font = new Font(AppTheme.FontFamilySemibold, 9.25F, FontStyle.Bold);
                    if (item.IsRestricted)
                    {
                        row.Cells["colStatus"].Style.ForeColor = AppTheme.Error;
                        row.Cells["colStatus"].ToolTipText = "Moderasyon Nedeni: " + (item.ModerationReason ?? "Belirtilmemiş");
                    }
                }

                if (selectedListingId.HasValue)
                {
                    SelectRowByListingId(selectedListingId.Value);
                }
            }
            finally
            {
                dgvMyListings.ResumeLayout(true);
            }
        }

        public int? GetSelectedListingId()
        {
            if (dgvMyListings.SelectedRows.Count == 0)
            {
                return null;
            }

            object tag = dgvMyListings.SelectedRows[0].Tag;
            return tag is int ? (int?)((int)tag) : null;
        }

        public void SelectRowByListingId(int listingId)
        {
            foreach (DataGridViewRow row in dgvMyListings.Rows)
            {
                if (row.Tag is int && (int)row.Tag == listingId)
                {
                    dgvMyListings.ClearSelection();
                    row.Selected = true;
                    break;
                }
            }
        }

        private static Bitmap CreateRowThumbnail(ListingPreviewModel item)
        {
            Bitmap bmp = new Bitmap(76, 50);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                if (item.CoverImage != null)
                {
                    BrandVisualHelper.DrawAspectFitImage(g, new Rectangle(0, 0, bmp.Width, bmp.Height), item.CoverImage);
                }
                else
                {
                    BrandVisualHelper.DrawVehicleThumbnail(g, bmp.Size, string.Empty, item.Model, item.Id);
                }
            }
            return bmp;
        }

        private void DisposeRowThumbnails()
        {
            foreach (Bitmap bmp in _rowThumbnails)
            {
                if (bmp != null)
                {
                    bmp.Dispose();
                }
            }
            _rowThumbnails.Clear();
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

        private void BtnCreateListing_Click(object sender, EventArgs e)
        {
            EventHandler handler = CreateListingRequested;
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

        private void DgvMyListings_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (dgvMyListings.Columns[e.ColumnIndex].Name == "colStatus" && e.Value != null)
            {
                string val = e.Value.ToString();
                e.CellStyle.Font = new Font(AppTheme.FontFamilySemibold, 9F, FontStyle.Bold);
                if (val == "Aktif")
                {
                    e.CellStyle.ForeColor = AppTheme.Success;
                }
                else if (val == "Pasif")
                {
                    e.CellStyle.ForeColor = AppTheme.TextSecondary;
                }
                else if (val == "Satıldı")
                {
                    e.CellStyle.ForeColor = AppTheme.Dark;
                }
            }
        }

        private void DgvMyListings_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (dgvMyListings.Columns[e.ColumnIndex].Name == "colActions")
            {
                int listingId;
                if (TryGetRowListingId(e.RowIndex, out listingId))
                {
                    Rectangle cellRect = dgvMyListings.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true);
                    ShowActionsMenuForListing(listingId, new Point(cellRect.Left, cellRect.Bottom));
                }
            }
        }

        private void DgvMyListings_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            int listingId;
            if (TryGetRowListingId(e.RowIndex, out listingId))
            {
                RaiseViewListing(listingId);
            }
        }

        private void DgvMyListings_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvMyListings.ClearSelection();
                dgvMyListings.Rows[e.RowIndex].Selected = true;

                int listingId;
                if (TryGetRowListingId(e.RowIndex, out listingId))
                {
                    Point pt = dgvMyListings.PointToClient(Cursor.Position);
                    ShowActionsMenuForListing(listingId, pt);
                }
            }
        }

        private bool TryGetRowListingId(int rowIndex, out int listingId)
        {
            listingId = 0;
            if (rowIndex < 0 || rowIndex >= dgvMyListings.Rows.Count)
            {
                return false;
            }

            object tag = dgvMyListings.Rows[rowIndex].Tag;
            if (tag is int)
            {
                listingId = (int)tag;
                return true;
            }
            return false;
        }

        private void ShowActionsMenuForListing(int listingId, Point locationInGrid)
        {
            ListingPreviewModel listing = null;
            if (_isPostgresMode)
            {
                listing = _postgresListings.FirstOrDefault(x => x.Id == listingId);
            }
            else if (_listingStore != null)
            {
                listing = _listingStore.GetById(listingId);
            }

            if (listing == null)
            {
                return;
            }

            _contextListingId = listingId;

            miEdit.Visible = listing.Status == ListingStatus.Active || listing.Status == ListingStatus.Inactive;
            miDeactivate.Visible = listing.Status == ListingStatus.Active;
            miReactivate.Visible = listing.Status == ListingStatus.Inactive && !listing.IsRestricted;
            miMarkAsSold.Visible = listing.Status == ListingStatus.Active || listing.Status == ListingStatus.Inactive;
            tssActions1.Visible = miDeactivate.Visible || miReactivate.Visible || miMarkAsSold.Visible;

            cmsListingActions.Show(dgvMyListings, locationInGrid);
        }

        private void MiView_Click(object sender, EventArgs e)
        {
            RaiseViewListing(_contextListingId);
        }

        private void MiEdit_Click(object sender, EventArgs e)
        {
            EventHandler<int> handler = EditListingRequested;
            if (handler != null)
            {
                handler(this, _contextListingId);
            }
        }

        private async void MiDeactivate_Click(object sender, EventArgs e)
        {
            if (_isPostgresMode)
            {
                await ChangeListingStatusPostgresAsync(_contextListingId, ListingStatus.Inactive, requireConfirmation: false);
                return;
            }
            ChangeListingStatus(_contextListingId, ListingStatus.Inactive, requireConfirmation: false);
        }

        private async void MiReactivate_Click(object sender, EventArgs e)
        {
            if (_isPostgresMode)
            {
                await ChangeListingStatusPostgresAsync(_contextListingId, ListingStatus.Active, requireConfirmation: false);
                return;
            }
            ChangeListingStatus(_contextListingId, ListingStatus.Active, requireConfirmation: false);
        }

        private async void MiMarkAsSold_Click(object sender, EventArgs e)
        {
            if (_isPostgresMode)
            {
                await ChangeListingStatusPostgresAsync(_contextListingId, ListingStatus.Sold, requireConfirmation: true);
                return;
            }
            ChangeListingStatus(_contextListingId, ListingStatus.Sold, requireConfirmation: true);
        }

        private async void MiDelete_Click(object sender, EventArgs e)
        {
            if (_isPostgresMode)
            {
                await DeleteListingPostgresAsync(_contextListingId, requireConfirmation: true);
                return;
            }
            DeleteListing(_contextListingId, requireConfirmation: true);
        }

        private async Task ChangeListingStatusPostgresAsync(int listingId, ListingStatus targetStatus, bool requireConfirmation)
        {
            if (_isMutating || !_isPostgresMode)
            {
                return;
            }

            ListingPreviewModel listing = _postgresListings.FirstOrDefault(x => x.Id == listingId);
            if (requireConfirmation && targetStatus == ListingStatus.Sold)
            {
                string titleText = listing != null ? "\n\nİlan: " + listing.Title : string.Empty;
                DialogResult confirm = MessageBox.Show(
                    this,
                    "Bu ilanı satıldı olarak işaretlemek istediğinizden emin misiniz?\n\nNot: Satıldı durumu geri alınamaz ve ilan tekrar düzenlenemez." + titleText,
                    "Gaziden — Satıldı Olarak İşaretle",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (confirm != DialogResult.Yes)
                {
                    return;
                }
            }

            _isMutating = true;
            UseWaitCursor = true;
            ListingMutationResult result;
            try
            {
                result = await _listingService.ChangeListingStatusAsync(listingId, targetStatus, CancellationToken.None);
            }
            finally
            {
                _isMutating = false;
                if (!IsDisposed)
                {
                    UseWaitCursor = false;
                }
            }

            if (IsDisposed)
            {
                return;
            }

            if (result.SessionInvalidated)
            {
                EventHandler inv = SessionInvalidated;
                if (inv != null) inv(this, EventArgs.Empty);
                return;
            }

            if (!result.IsSuccess)
            {
                MessageBox.Show(
                    this,
                    result.ErrorMessage ?? "İlan durumu güncellenemedi.",
                    "Gaziden",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                if (result.IsCommitOutcomeUncertain)
                {
                    await RefreshPostgresAsync(listingId);
                }
                return;
            }

            await RefreshPostgresAsync(listingId);
        }

        private async Task DeleteListingPostgresAsync(int listingId, bool requireConfirmation)
        {
            if (_isMutating || !_isPostgresMode)
            {
                return;
            }

            ListingPreviewModel listing = _postgresListings.FirstOrDefault(x => x.Id == listingId);
            if (requireConfirmation)
            {
                string titleLine = listing != null
                    ? string.Format(TrCulture, "\n\nİlan: #{0} — {1}", listing.Id, listing.Title)
                    : string.Format(TrCulture, "\n\nİlan No: #{0}", listingId);

                DialogResult confirm = MessageBox.Show(
                    this,
                    "Bu ilanı kalıcı olarak silmek istediğinizden emin misiniz? Bu işlem geri alınamaz." + titleLine,
                    "Gaziden — İlan Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (confirm != DialogResult.Yes)
                {
                    return;
                }
            }

            _isMutating = true;
            UseWaitCursor = true;
            ListingMutationResult result;
            try
            {
                result = await _listingService.DeleteListingAsync(listingId, CancellationToken.None);
            }
            finally
            {
                _isMutating = false;
                if (!IsDisposed)
                {
                    UseWaitCursor = false;
                }
            }

            if (IsDisposed)
            {
                return;
            }

            if (result.SessionInvalidated)
            {
                EventHandler inv = SessionInvalidated;
                if (inv != null) inv(this, EventArgs.Empty);
                return;
            }

            if (!result.IsSuccess)
            {
                MessageBox.Show(
                    this,
                    result.ErrorMessage ?? "İlan silinemedi.",
                    "Gaziden",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                if (result.IsCommitOutcomeUncertain)
                {
                    await RefreshPostgresAsync();
                }
                return;
            }

            await RefreshPostgresAsync();
        }

        public bool ChangeListingStatus(int listingId, ListingStatus targetStatus, bool requireConfirmation)
        {
            if (_listingStore == null)
            {
                return false;
            }

            if (requireConfirmation && targetStatus == ListingStatus.Sold)
            {
                DialogResult result = MessageBox.Show(
                    "Bu ilanı satıldı olarak işaretlemek istediğinizden emin misiniz?",
                    "Gaziden",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);

                if (result != DialogResult.Yes)
                {
                    return false;
                }
            }

            string errorMessage;
            bool ok = _listingStore.ChangeStatus(listingId, _listingStore.CurrentUserId, targetStatus, out errorMessage);
            if (!ok)
            {
                MessageBox.Show(
                    errorMessage ?? "İlan durumu güncellenemedi.",
                    "Gaziden",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            RefreshData();
            return true;
        }

        public bool DeleteListing(int listingId, bool requireConfirmation)
        {
            if (_listingStore == null)
            {
                return false;
            }

            if (requireConfirmation)
            {
                DialogResult result = MessageBox.Show(
                    "Bu ilanı silmek istediğinizden emin misiniz? Bu işlem geri alınamaz.",
                    "Gaziden",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (result != DialogResult.Yes)
                {
                    return false;
                }
            }

            string errorMessage;
            bool ok = _listingStore.Delete(listingId, _listingStore.CurrentUserId, out errorMessage);
            if (!ok)
            {
                MessageBox.Show(
                    errorMessage ?? "İlan silinemedi.",
                    "Gaziden",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            RefreshData();
            return true;
        }

        private void RaiseViewListing(int listingId)
        {
            EventHandler<int> handler = ViewListingRequested;
            if (handler != null)
            {
                handler(this, listingId);
            }
        }

        private void StatCard_Paint(object sender, PaintEventArgs e)
        {
            Panel card = sender as Panel;
            if (card == null)
            {
                return;
            }

            BrandVisualHelper.DrawRoundedCardBorder(e.Graphics, card.Size, AppTheme.CardBorder, 6, 1);

            string tag = card.Tag as string;
            Color accent = AppTheme.Dark;
            string iconKey = "listings";
            if (tag == "active")
            {
                accent = AppTheme.Success;
                iconKey = "home";
            }
            else if (tag == "inactive")
            {
                accent = AppTheme.TextSecondary;
                iconKey = "listings";
            }
            else if (tag == "sold")
            {
                accent = AppTheme.Primary;
                iconKey = "favorites";
            }

            Rectangle iconRect = new Rectangle(card.Width - 36, 14, 20, 20);
            BrandVisualHelper.DrawNavigationIcon(e.Graphics, iconRect, iconKey, accent);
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
