using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.Security;
using Gaziden_VTYS_Proje.Services;
using Gaziden_VTYS_Proje.UI.Theme;

namespace Gaziden_VTYS_Proje.UI.Controls.Admin
{
    public partial class ListingManagementControl : UserControl
    {
        private const string AllOption = "Tümü";
        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        private enum TabMode
        {
            All = 0,
            Active = 1,
            Inactive = 2,
            Sold = 3,
            Restricted = 4
        }

        private sealed class FilterOptionItem
        {
            public int? Id { get; private set; }
            public string Label { get; private set; }

            public FilterOptionItem(int? id, string label)
            {
                Id = id;
                Label = label ?? string.Empty;
            }

            public override string ToString()
            {
                return Label;
            }
        }

        private readonly List<Bitmap> _rowThumbnails = new List<Bitmap>();
        private AdminListingService _adminListingService;
        private CatalogService _catalogService;
        private AdminUserService _adminUserService;
        private SessionManager _sessionManager;
        private bool _filterOptionsLoaded;
        private List<AdminListingItemModel> _currentItems = new List<AdminListingItemModel>();
        private CancellationTokenSource _loadCts;
        private CancellationTokenSource _modelCts;
        private bool _isMutating;
        private TabMode _selectedTab = TabMode.All;
        private int _contextListingId;
        private bool _isInitializing;
        private bool _isModalOpen;

        public event EventHandler SessionInvalidated;

        public ListingManagementControl()
        {
            InitializeComponent();
            ApplyTheme();

            BrandVisualHelper.EnableDoubleBuffering(dgvListings);
            BrandVisualHelper.EnableDoubleBuffering(pnlFilterCard);

            PopulateStaticFilterOptions();
            UpdateTabVisuals();
            Disposed += ListingManagementControl_Disposed;
        }

        private void ListingManagementControl_Disposed(object sender, EventArgs e)
        {
            CancelPendingOperations();
            DisposeRowThumbnails();
            DisposeCurrentItems();
        }

        private void ApplyTheme()
        {
            BackColor = AppTheme.Background;
            pnlRoot.BackColor = AppTheme.Background;
            lblTitle.ForeColor = AppTheme.TextPrimary;
            lblDescription.ForeColor = AppTheme.TextSecondary;
            lblVisibleActiveHint.ForeColor = AppTheme.TextSecondary;

            AppTheme.ApplyPrimaryButton(btnRefresh);
            AppTheme.ApplyPrimaryButton(btnEmptyClear);

            lblTotalListings.ForeColor = AppTheme.TextPrimary;
            lblActiveListings.ForeColor = AppTheme.Success;
            lblInactiveListings.ForeColor = AppTheme.TextSecondary;
            lblSoldListings.ForeColor = AppTheme.Dark;
            lblRestrictedListings.ForeColor = AppTheme.Error;

            btnFilter.BackColor = AppTheme.Dark;
            btnFilter.ForeColor = AppTheme.Surface;
            btnFilter.FlatAppearance.MouseOverBackColor = AppTheme.DarkHover;

            btnClearFilters.BackColor = AppTheme.Surface;
            btnClearFilters.ForeColor = AppTheme.Dark;
            btnClearFilters.FlatAppearance.BorderColor = AppTheme.Border;

            lblFilterError.ForeColor = AppTheme.Error;
            lblResultCount.ForeColor = AppTheme.Dark;
            miRestrict.ForeColor = AppTheme.Error;
            miDelete.ForeColor = AppTheme.Error;
        }

        private void PopulateStaticFilterOptions()
        {
            _isInitializing = true;
            try
            {
                cmbBrand.Items.Clear();
                cmbBrand.Items.Add(new FilterOptionItem(null, AllOption));
                cmbBrand.SelectedIndex = 0;

                cmbModel.Items.Clear();
                cmbModel.Items.Add(new FilterOptionItem(null, AllOption));
                cmbModel.SelectedIndex = 0;

                cmbSellerStatus.Items.Clear();
                cmbSellerStatus.Items.Add(AllOption);
                cmbSellerStatus.Items.Add("Aktif Hesap");
                cmbSellerStatus.Items.Add("Pasif Hesap");
                cmbSellerStatus.SelectedIndex = 0;

                cmbCity.Items.Clear();
                cmbCity.Items.Add(new FilterOptionItem(null, AllOption));
                cmbCity.SelectedIndex = 0;

                cmbSort.Items.Clear();
                cmbSort.Items.Add("En Yeni İlanlar");
                cmbSort.Items.Add("En Eski İlanlar");
                cmbSort.Items.Add("Fiyat Artan");
                cmbSort.Items.Add("Fiyat Azalan");
                cmbSort.Items.Add("Model Yılı Artan");
                cmbSort.Items.Add("Model Yılı Azalan");
                cmbSort.Items.Add("Kilometre Artan");
                cmbSort.Items.Add("Kilometre Azalan");
                cmbSort.SelectedIndex = 0;
            }
            finally
            {
                _isInitializing = false;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            BrandVisualHelper.ApplyPlaceholder(txtSearch, "İlan no, başlık, marka, model, satıcı adı/ID/e-posta ara...");
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (IsInDesignMode())
            {
                return;
            }

            if (_adminListingService != null)
            {
                await RefreshPostgresAsync();
            }
        }

        private bool IsInDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode;
        }

        public void SetPostgresServices(
            AdminListingService adminListingService,
            CatalogService catalogService,
            AdminUserService adminUserService,
            SessionManager sessionManager)
        {
            if (adminListingService == null) throw new ArgumentNullException("adminListingService");
            if (catalogService == null) throw new ArgumentNullException("catalogService");
            if (adminUserService == null) throw new ArgumentNullException("adminUserService");
            if (sessionManager == null) throw new ArgumentNullException("sessionManager");

            _adminListingService = adminListingService;
            _catalogService = catalogService;
            _adminUserService = adminUserService;
            _sessionManager = sessionManager;
            _filterOptionsLoaded = false;

            _isInitializing = true;
            try
            {
                cmbBrand.Items.Clear();
                cmbBrand.Items.Add(new FilterOptionItem(null, AllOption));
                cmbBrand.SelectedIndex = 0;

                cmbModel.Items.Clear();
                cmbModel.Items.Add(new FilterOptionItem(null, AllOption));
                cmbModel.SelectedIndex = 0;

                cmbCity.Items.Clear();
                cmbCity.Items.Add(new FilterOptionItem(null, AllOption));
                cmbCity.SelectedIndex = 0;
            }
            finally
            {
                _isInitializing = false;
            }
        }

        public void CancelPendingOperations()
        {
            if (_loadCts != null)
            {
                try { _loadCts.Cancel(); } catch (ObjectDisposedException) { }
                _loadCts.Dispose();
                _loadCts = null;
            }

            if (_modelCts != null)
            {
                try { _modelCts.Cancel(); } catch (ObjectDisposedException) { }
                _modelCts.Dispose();
                _modelCts = null;
            }
        }

        public async Task RefreshPostgresAsync()
        {
            if (_adminListingService == null || IsDisposed)
            {
                return;
            }

            lblFilterError.Text = string.Empty;

            AdminListingFilterCriteria criteria = BuildPostgresFilterCriteria();
            string validationError = criteria.Validate();
            if (validationError != null)
            {
                lblFilterError.Text = validationError;
                return;
            }

            if (_loadCts != null)
            {
                try { _loadCts.Cancel(); } catch (ObjectDisposedException) { }
                _loadCts.Dispose();
            }

            CancellationTokenSource cts = new CancellationTokenSource();
            _loadCts = cts;

            btnRefresh.Enabled = false;
            btnFilter.Enabled = false;
            UseWaitCursor = true;

            try
            {
                if (!_filterOptionsLoaded)
                {
                    AdminListingFilterOptionsResult optResult = await _adminListingService.GetFilterOptionsAsync(cts.Token);
                    if (IsDisposed || cts.IsCancellationRequested)
                    {
                        return;
                    }

                    if (optResult.SessionInvalidated)
                    {
                        RaiseSessionInvalidated(optResult.ErrorMessage);
                        return;
                    }

                    if (optResult.IsSuccess)
                    {
                        PopulatePostgresFilterOptions(optResult.Brands, optResult.Cities);
                        _filterOptionsLoaded = true;
                    }
                }

                AdminListingListReadResult result = await _adminListingService.GetListingsAsync(criteria, cts.Token);
                if (IsDisposed || cts.IsCancellationRequested)
                {
                    if (result != null) result.DisposeOwnedImages();
                    return;
                }

                if (result == null || result.SessionInvalidated)
                {
                    if (result != null) result.DisposeOwnedImages();
                    RaiseSessionInvalidated(result != null ? result.ErrorMessage : null);
                    return;
                }

                if (!result.IsSuccess)
                {
                    result.DisposeOwnedImages();
                    lblFilterError.Text = result.ErrorMessage ?? "İlanlar yüklenemedi.";
                    return;
                }

                RenderPostgresListings(result);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            finally
            {
                if (!IsDisposed)
                {
                    btnRefresh.Enabled = true;
                    btnFilter.Enabled = true;
                    UseWaitCursor = false;
                }
            }
        }

        private void PopulatePostgresFilterOptions(List<VehicleBrandModel> brands, List<CityModel> cities)
        {
            int? prevBrandId = GetSelectedFilterId(cmbBrand);
            int? prevCityId = GetSelectedFilterId(cmbCity);

            _isInitializing = true;
            try
            {
                cmbBrand.Items.Clear();
                cmbBrand.Items.Add(new FilterOptionItem(null, AllOption));
                if (brands != null)
                {
                    for (int i = 0; i < brands.Count; i++)
                    {
                        string label = brands[i].IsActive ? brands[i].Name : (brands[i].Name + " (Pasif)");
                        cmbBrand.Items.Add(new FilterOptionItem(brands[i].Id, label));
                    }
                }
                SelectFilterOptionById(cmbBrand, prevBrandId);

                cmbCity.Items.Clear();
                cmbCity.Items.Add(new FilterOptionItem(null, AllOption));
                if (cities != null)
                {
                    for (int i = 0; i < cities.Count; i++)
                    {
                        cmbCity.Items.Add(new FilterOptionItem(cities[i].CityId, cities[i].Name));
                    }
                }
                SelectFilterOptionById(cmbCity, prevCityId);
            }
            finally
            {
                _isInitializing = false;
            }
        }

        private async Task LoadPostgresModelsForBrandAsync(int? brandId)
        {
            if (_modelCts != null)
            {
                try { _modelCts.Cancel(); } catch (ObjectDisposedException) { }
                _modelCts.Dispose();
            }

            _isInitializing = true;
            try
            {
                cmbModel.Items.Clear();
                cmbModel.Items.Add(new FilterOptionItem(null, AllOption));
                cmbModel.SelectedIndex = 0;
            }
            finally
            {
                _isInitializing = false;
            }

            if (!brandId.HasValue || brandId.Value <= 0 || _adminListingService == null)
            {
                return;
            }

            CancellationTokenSource cts = new CancellationTokenSource();
            _modelCts = cts;
            try
            {
                AdminListingModelsByBrandResult result = await _adminListingService.GetModelsByBrandForFilterAsync(brandId.Value, cts.Token);
                if (IsDisposed || cts.IsCancellationRequested)
                {
                    return;
                }

                if (result.SessionInvalidated)
                {
                    RaiseSessionInvalidated(result.ErrorMessage);
                    return;
                }

                if (!result.IsSuccess || result.Models == null)
                {
                    return;
                }

                _isInitializing = true;
                try
                {
                    cmbModel.Items.Clear();
                    cmbModel.Items.Add(new FilterOptionItem(null, AllOption));
                    for (int i = 0; i < result.Models.Count; i++)
                    {
                        string label = result.Models[i].IsActive ? result.Models[i].Name : (result.Models[i].Name + " (Pasif)");
                        cmbModel.Items.Add(new FilterOptionItem(result.Models[i].Id, label));
                    }
                    cmbModel.SelectedIndex = 0;
                }
                finally
                {
                    _isInitializing = false;
                }
            }
            catch (OperationCanceledException)
            {
            }
        }

        private AdminListingFilterCriteria BuildPostgresFilterCriteria()
        {
            AdminListingTabFilter tab = AdminListingTabFilter.All;
            switch (_selectedTab)
            {
                case TabMode.Active: tab = AdminListingTabFilter.Active; break;
                case TabMode.Inactive: tab = AdminListingTabFilter.Inactive; break;
                case TabMode.Sold: tab = AdminListingTabFilter.Sold; break;
                case TabMode.Restricted: tab = AdminListingTabFilter.Restricted; break;
            }

            UserStatus? sellerStatus = null;
            if (cmbSellerStatus.SelectedIndex == 1) sellerStatus = UserStatus.Active;
            else if (cmbSellerStatus.SelectedIndex == 2) sellerStatus = UserStatus.Inactive;

            AdminListingSortOption sortOption = AdminListingSortOption.Newest;
            switch (cmbSort.SelectedItem as string)
            {
                case "En Eski İlanlar": sortOption = AdminListingSortOption.Oldest; break;
                case "Fiyat Artan": sortOption = AdminListingSortOption.PriceAsc; break;
                case "Fiyat Azalan": sortOption = AdminListingSortOption.PriceDesc; break;
                case "Model Yılı Artan": sortOption = AdminListingSortOption.YearAsc; break;
                case "Model Yılı Azalan": sortOption = AdminListingSortOption.YearDesc; break;
                case "Kilometre Artan": sortOption = AdminListingSortOption.MileageAsc; break;
                case "Kilometre Azalan": sortOption = AdminListingSortOption.MileageDesc; break;
            }

            return new AdminListingFilterCriteria
            {
                Tab = tab,
                SearchText = (txtSearch.Text ?? string.Empty).Trim(),
                BrandId = GetSelectedFilterId(cmbBrand),
                ModelId = GetSelectedFilterId(cmbModel),
                SellerStatus = sellerStatus,
                CityId = GetSelectedFilterId(cmbCity),
                MinPrice = nudMinPrice.Value > 0 ? (decimal?)nudMinPrice.Value : null,
                MaxPrice = nudMaxPrice.Value > 0 ? (decimal?)nudMaxPrice.Value : null,
                StartDate = dtpStartDate.Checked ? (DateTime?)dtpStartDate.Value.Date : null,
                EndDate = dtpEndDate.Checked ? (DateTime?)dtpEndDate.Value.Date : null,
                SortOption = sortOption
            };
        }

        private void RenderPostgresListings(AdminListingListReadResult result)
        {
            AdminListingSummary s = result.Summary ?? new AdminListingSummary();

            lblTotalListings.Text = s.TotalListings.ToString("N0", TrCulture);
            lblActiveListings.Text = s.ActiveListings.ToString("N0", TrCulture);
            lblInactiveListings.Text = s.InactiveListings.ToString("N0", TrCulture);
            lblSoldListings.Text = s.SoldListings.ToString("N0", TrCulture);
            lblRestrictedListings.Text = s.RestrictedListings.ToString("N0", TrCulture);
            lblVisibleActiveHint.Text = string.Format(TrCulture, "Normal kullanıcılara görünür aktif ilan: {0}", s.VisibleListings);

            btnAll.Text = string.Format(TrCulture, "Tüm İlanlar ({0})", s.TotalListings);
            btnActive.Text = string.Format(TrCulture, "Aktif ({0})", s.ActiveListings);
            btnInactive.Text = string.Format(TrCulture, "Pasif ({0})", s.InactiveListings);
            btnSold.Text = string.Format(TrCulture, "Satıldı ({0})", s.SoldListings);
            btnRestricted.Text = string.Format(TrCulture, "Yönetici Kısıtlamalı ({0})", s.RestrictedListings);

            if (!string.IsNullOrWhiteSpace(result.PartialWarning))
            {
                lblFilterError.Text = result.PartialWarning;
            }

            dgvListings.Rows.Clear();
            DisposeRowThumbnails();
            DisposeCurrentItems();
            _currentItems = result.Listings ?? new List<AdminListingItemModel>();

            lblResultCount.Text = string.Format(TrCulture, "{0} ilan bulundu", _currentItems.Count);

            if (_currentItems.Count == 0)
            {
                dgvListings.Visible = false;
                pnlEmptyState.Visible = true;
                lblEmptyTitle.Text = s.TotalListings == 0
                    ? "Platformda henüz ilan bulunmuyor."
                    : "Arama kriterlerinize uygun ilan bulunamadı.";
                btnEmptyClear.Visible = s.TotalListings > 0;
                btnEmptyClear.Left = Math.Max(16, (pnlEmptyState.Width - btnEmptyClear.Width) / 2);
                return;
            }

            pnlEmptyState.Visible = false;
            dgvListings.Visible = true;

            for (int i = 0; i < _currentItems.Count; i++)
            {
                AdminListingItemModel item = _currentItems[i];
                Bitmap thumb = CreateRowThumbnail(item.CoverImage, item.Model, item.ListingId);
                _rowThumbnails.Add(thumb);

                string infoText = string.Format(
                    TrCulture,
                    "{0} ({1} {2}, {3})",
                    item.Title ?? string.Empty,
                    item.Brand ?? string.Empty,
                    item.Model ?? string.Empty,
                    item.ModelYear);

                string sellerName = string.IsNullOrWhiteSpace(item.SellerName) ? "Bilinmeyen Satıcı" : item.SellerName;
                string sellerCol = string.Format(TrCulture, "{0} (#{1})", sellerName, item.OwnerId);
                string modText = item.IsRestricted
                    ? ("Kısıtlı: " + (item.ModerationReason ?? string.Empty))
                    : "Normal";

                int rowIdx = dgvListings.Rows.Add(
                    thumb,
                    "#" + item.ListingId.ToString(TrCulture),
                    infoText,
                    sellerCol,
                    string.Format(TrCulture, "{0:N0} TL", item.Price),
                    item.ListingDate.ToLocalTime().ToString("dd.MM.yyyy", TrCulture),
                    item.Status.ToTurkishText(),
                    modText);

                dgvListings.Rows[rowIdx].Tag = item.ListingId;
            }

            dgvListings.ClearSelection();
        }

        private AdminListingItemModel FindCurrentPostgresItem(int listingId)
        {
            if (_currentItems == null)
            {
                return null;
            }

            for (int i = 0; i < _currentItems.Count; i++)
            {
                if (_currentItems[i].ListingId == listingId)
                {
                    return _currentItems[i];
                }
            }

            return null;
        }

        private void DisposeCurrentItems()
        {
            if (_currentItems == null)
            {
                return;
            }

            for (int i = 0; i < _currentItems.Count; i++)
            {
                if (_currentItems[i] != null && _currentItems[i].CoverImage != null)
                {
                    _currentItems[i].CoverImage.Dispose();
                    _currentItems[i].CoverImage = null;
                }
            }

            _currentItems.Clear();
        }

        private static int? GetSelectedFilterId(ComboBox combo)
        {
            FilterOptionItem item = combo.SelectedItem as FilterOptionItem;
            return item != null ? item.Id : null;
        }

        private static void SelectFilterOptionById(ComboBox combo, int? id)
        {
            if (!id.HasValue)
            {
                combo.SelectedIndex = combo.Items.Count > 0 ? 0 : -1;
                return;
            }

            for (int i = 0; i < combo.Items.Count; i++)
            {
                FilterOptionItem item = combo.Items[i] as FilterOptionItem;
                if (item != null && item.Id.HasValue && item.Id.Value == id.Value)
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }

            combo.SelectedIndex = combo.Items.Count > 0 ? 0 : -1;
        }

        private void RaiseSessionInvalidated(string message)
        {
            if (!string.IsNullOrWhiteSpace(message))
            {
                MessageBox.Show(FindForm(), message, "Gaziden — Oturum", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            EventHandler handler = SessionInvalidated;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        private async void TriggerPostgresRefreshAsync()
        {
            await RefreshPostgresAsync();
        }

        public void ClearFilters()
        {
            _isInitializing = true;
            try
            {
                _selectedTab = TabMode.All;
                txtSearch.Text = string.Empty;
                cmbBrand.SelectedIndex = 0;
                cmbModel.Items.Clear();
                cmbModel.Items.Add(new FilterOptionItem(null, AllOption));
                cmbModel.SelectedIndex = 0;
                cmbSellerStatus.SelectedIndex = 0;
                cmbCity.SelectedIndex = 0;
                nudMinPrice.Value = 0;
                nudMaxPrice.Value = 0;
                dtpStartDate.Checked = false;
                dtpEndDate.Checked = false;
                cmbSort.SelectedIndex = 0;
                lblFilterError.Text = string.Empty;
            }
            finally
            {
                _isInitializing = false;
            }

            UpdateTabVisuals();
            TriggerPostgresRefreshAsync();
        }

        private static Bitmap CreateRowThumbnail(Image coverImage, string modelName, int listingId)
        {
            Bitmap bmp = new Bitmap(68, 42);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                if (coverImage != null)
                {
                    BrandVisualHelper.DrawAspectFitImage(g, new Rectangle(0, 0, bmp.Width, bmp.Height), coverImage);
                }
                else
                {
                    BrandVisualHelper.DrawVehicleThumbnail(g, bmp.Size, string.Empty, modelName, listingId);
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

        private void UpdateTabVisuals()
        {
            StyleTab(btnAll, _selectedTab == TabMode.All);
            StyleTab(btnActive, _selectedTab == TabMode.Active);
            StyleTab(btnInactive, _selectedTab == TabMode.Inactive);
            StyleTab(btnSold, _selectedTab == TabMode.Sold);
            StyleTab(btnRestricted, _selectedTab == TabMode.Restricted);
        }

        private static void StyleTab(Button btn, bool active)
        {
            btn.BackColor = active ? AppTheme.Primary : AppTheme.Surface;
            btn.ForeColor = active ? AppTheme.Dark : AppTheme.TextSecondary;
            btn.FlatAppearance.BorderColor = active ? AppTheme.Primary : AppTheme.Border;
            btn.Font = new Font(
                active ? AppTheme.FontFamilySemibold : AppTheme.FontFamily,
                8.75F,
                active ? FontStyle.Bold : FontStyle.Regular);
        }

        private void StatusTab_Click(object sender, EventArgs e)
        {
            if (sender == btnAll) _selectedTab = TabMode.All;
            else if (sender == btnActive) _selectedTab = TabMode.Active;
            else if (sender == btnInactive) _selectedTab = TabMode.Inactive;
            else if (sender == btnSold) _selectedTab = TabMode.Sold;
            else if (sender == btnRestricted) _selectedTab = TabMode.Restricted;

            UpdateTabVisuals();
            TriggerPostgresRefreshAsync();
        }

        private bool TryGetRowListingId(int rowIndex, out int listingId)
        {
            listingId = 0;
            if (rowIndex < 0 || rowIndex >= dgvListings.Rows.Count)
            {
                return false;
            }

            object tag = dgvListings.Rows[rowIndex].Tag;
            if (tag is int)
            {
                listingId = (int)tag;
                return true;
            }
            return false;
        }

        private void ShowActionsMenuForListing(int listingId, Point loc)
        {
            AdminListingItemModel item = FindCurrentPostgresItem(listingId);
            if (item == null)
            {
                return;
            }

            _contextListingId = listingId;
            bool isSoldPg = item.Status == ListingStatus.Sold;
            bool isRestrictedPg = item.IsRestricted;

            miEdit.Enabled = !isSoldPg;
            miRestrict.Visible = !isRestrictedPg && !isSoldPg;
            miRemoveRestriction.Visible = isRestrictedPg;

            cmsListingActions.Show(dgvListings, loc);
        }

        public void OpenListingDetail(int listingId)
        {
            if (_isModalOpen || _adminListingService == null || _sessionManager == null)
            {
                return;
            }

            _isModalOpen = true;
            bool invalidated = false;
            try
            {
                using (ListingDetailForm form = new ListingDetailForm(_adminListingService, _sessionManager, listingId))
                {
                    form.ShowDialog(FindForm());
                    invalidated = form.SessionInvalidated;
                }
            }
            finally
            {
                _isModalOpen = false;
            }

            if (invalidated)
            {
                RaiseSessionInvalidated(null);
            }
        }

        public void OpenEditListing(int listingId)
        {
            if (_isModalOpen || _adminListingService == null || _catalogService == null || _sessionManager == null)
            {
                return;
            }

            AdminListingItemModel item = FindCurrentPostgresItem(listingId);
            if (item != null && item.Status == ListingStatus.Sold)
            {
                MessageBox.Show(FindForm(), "Satıldı durumundaki ilanlar düzenlenemez.", "Gaziden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _isModalOpen = true;
            bool saved = false;
            bool invalidated = false;
            try
            {
                using (EditListingForm form = new EditListingForm(_catalogService, _adminListingService, _sessionManager, listingId))
                {
                    if (form.ShowDialog(FindForm()) == DialogResult.OK)
                    {
                        saved = true;
                    }
                    invalidated = form.SessionInvalidated;
                }
            }
            finally
            {
                _isModalOpen = false;
            }

            if (invalidated)
            {
                RaiseSessionInvalidated(null);
            }
            else if (saved)
            {
                TriggerPostgresRefreshAsync();
            }
        }

        public void OpenSellerDetail(int listingId)
        {
            if (_isModalOpen || _adminUserService == null || _sessionManager == null)
            {
                return;
            }

            AdminListingItemModel item = FindCurrentPostgresItem(listingId);
            if (item == null || item.OwnerId <= 0)
            {
                return;
            }

            _isModalOpen = true;
            bool invalidated = false;
            try
            {
                using (UserDetailForm form = new UserDetailForm(_adminUserService, _sessionManager, item.OwnerId))
                {
                    form.ShowDialog(FindForm());
                    invalidated = form.SessionInvalidated;
                }
            }
            finally
            {
                _isModalOpen = false;
            }

            if (invalidated)
            {
                RaiseSessionInvalidated(null);
            }
        }

        private void MiView_Click(object sender, EventArgs e)
        {
            OpenListingDetail(_contextListingId);
        }

        private void MiEdit_Click(object sender, EventArgs e)
        {
            OpenEditListing(_contextListingId);
        }

        private void MiViewSeller_Click(object sender, EventArgs e)
        {
            OpenSellerDetail(_contextListingId);
        }

        private async void MiRestrict_Click(object sender, EventArgs e)
        {
            if (_isModalOpen || _isMutating)
            {
                return;
            }

            AdminListingItemModel item = FindCurrentPostgresItem(_contextListingId);
            if (item == null || _adminListingService == null)
            {
                return;
            }

            if (item.Status == ListingStatus.Sold)
            {
                MessageBox.Show(FindForm(), "Satıldı durumundaki ilanlara yönetici kısıtlaması uygulanamaz.", "Gaziden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedReason = null;
            string note = null;
            _isModalOpen = true;
            try
            {
                using (ListingModerationForm form = new ListingModerationForm(item.ToPreviewForModeration(), item.SellerName))
                {
                    if (form.ShowDialog(FindForm()) != DialogResult.OK)
                    {
                        return;
                    }

                    selectedReason = form.SelectedReason;
                    note = form.ModerationNote;
                }
            }
            finally
            {
                _isModalOpen = false;
            }

            _isMutating = true;
            UseWaitCursor = true;
            AdminModerationMutationResult result;
            try
            {
                result = await _adminListingService.RestrictListingAsync(item.ListingId, selectedReason, note);
            }
            finally
            {
                _isMutating = false;
                if (!IsDisposed) UseWaitCursor = false;
            }

            if (IsDisposed) return;

            if (result.SessionInvalidated)
            {
                RaiseSessionInvalidated(result.ErrorMessage);
                return;
            }

            if (!result.IsSuccess)
            {
                MessageBox.Show(FindForm(), result.ErrorMessage ?? "Moderasyon kısıtlaması uygulanamadı.", "Gaziden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (result.IsCommitOutcomeUncertain)
                {
                    await RefreshPostgresAsync();
                }
                return;
            }

            await RefreshPostgresAsync();
        }

        private async void MiRemoveRestriction_Click(object sender, EventArgs e)
        {
            if (_isMutating)
            {
                return;
            }

            AdminListingItemModel item = FindCurrentPostgresItem(_contextListingId);
            if (item == null || _adminListingService == null)
            {
                return;
            }

            string msgPg = string.Format(
                TrCulture,
                "#{0} numaralı ilan üzerindeki yönetici kısıtlamasını kaldırmak istiyor musunuz?\n\nMevcut Moderasyon Nedeni: {1}\nMevcut İlan Durumu ({2}) korunacaktır.",
                item.ListingId,
                string.IsNullOrWhiteSpace(item.ModerationReason) ? "Belirtilmemiş" : item.ModerationReason,
                item.Status.ToTurkishText());

            if (MessageBox.Show(FindForm(), msgPg, "Gaziden - Kısıtlamayı Kaldır", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            _isMutating = true;
            UseWaitCursor = true;
            AdminModerationMutationResult result;
            try
            {
                result = await _adminListingService.RemoveListingRestrictionAsync(item.ListingId, null);
            }
            finally
            {
                _isMutating = false;
                if (!IsDisposed) UseWaitCursor = false;
            }

            if (IsDisposed) return;

            if (result.SessionInvalidated)
            {
                RaiseSessionInvalidated(result.ErrorMessage);
                return;
            }

            if (!result.IsSuccess)
            {
                MessageBox.Show(FindForm(), result.ErrorMessage ?? "Kısıtlama kaldırılamadı.", "Gaziden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (result.IsCommitOutcomeUncertain)
                {
                    await RefreshPostgresAsync();
                }
                return;
            }

            await RefreshPostgresAsync();
        }

        private async void MiDelete_Click(object sender, EventArgs e)
        {
            if (_isMutating)
            {
                return;
            }

            AdminListingItemModel item = FindCurrentPostgresItem(_contextListingId);
            if (item == null || _adminListingService == null)
            {
                return;
            }

            string msgPg = string.Format(
                TrCulture,
                "İlan No: #{0}\nBaşlık: {1}\nSatıcı: {2}\nDurum: {3}\nEtkilenecek Favori Kaydı: {4}\n\nBu ilan platformdan kalıcı olarak kaldırılacak ve ilgili favori, fotoğraf ve moderasyon geçmişi kayıtları temizlenecektir. İşlemi onaylıyor musunuz?",
                item.ListingId,
                item.Title ?? string.Empty,
                string.IsNullOrWhiteSpace(item.SellerName) ? "Bilinmeyen Satıcı" : item.SellerName,
                item.Status.ToTurkishText(),
                item.FavoriteCount);

            if (MessageBox.Show(FindForm(), msgPg, "Gaziden - İlan Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            _isMutating = true;
            UseWaitCursor = true;
            ListingMutationResult result;
            try
            {
                result = await _adminListingService.DeleteListingAsync(item.ListingId);
            }
            finally
            {
                _isMutating = false;
                if (!IsDisposed) UseWaitCursor = false;
            }

            if (IsDisposed) return;

            if (result.SessionInvalidated)
            {
                RaiseSessionInvalidated(result.ErrorMessage);
                return;
            }

            if (!result.IsSuccess)
            {
                MessageBox.Show(FindForm(), result.ErrorMessage ?? "İlan silinemedi.", "Gaziden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (result.IsCommitOutcomeUncertain)
                {
                    await RefreshPostgresAsync();
                }
                return;
            }

            await RefreshPostgresAsync();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            _filterOptionsLoaded = false;
            TriggerPostgresRefreshAsync();
        }

        private void BtnFilter_Click(object sender, EventArgs e)
        {
            TriggerPostgresRefreshAsync();
        }

        private void BtnClearFilters_Click(object sender, EventArgs e)
        {
            ClearFilters();
        }

        private async void CmbBrand_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isInitializing)
            {
                return;
            }

            int? brandId = GetSelectedFilterId(cmbBrand);
            await LoadPostgresModelsForBrandAsync(brandId);
            if (!IsDisposed)
            {
                await RefreshPostgresAsync();
            }
        }

        private void FilterControl_Changed(object sender, EventArgs e)
        {
            if (!_isInitializing)
            {
                TriggerPostgresRefreshAsync();
            }
        }

        private void TxtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                TriggerPostgresRefreshAsync();
            }
        }

        private void DgvListings_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (dgvListings.Columns[e.ColumnIndex].Name == "colActions")
            {
                int id;
                if (TryGetRowListingId(e.RowIndex, out id))
                {
                    Rectangle rect = dgvListings.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true);
                    ShowActionsMenuForListing(id, new Point(rect.Left, rect.Bottom));
                }
            }
        }

        private void DgvListings_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            int id;
            if (TryGetRowListingId(e.RowIndex, out id))
            {
                OpenListingDetail(id);
            }
        }

        private void DgvListings_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvListings.ClearSelection();
                dgvListings.Rows[e.RowIndex].Selected = true;

                int id;
                if (TryGetRowListingId(e.RowIndex, out id))
                {
                    Point pt = dgvListings.PointToClient(Cursor.Position);
                    ShowActionsMenuForListing(id, pt);
                }
            }
        }

        private void DgvListings_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null)
            {
                return;
            }

            string colName = dgvListings.Columns[e.ColumnIndex].Name;
            string val = e.Value.ToString();

            if (colName == "colStatus")
            {
                if (val == "Aktif") e.CellStyle.ForeColor = AppTheme.Success;
                else if (val == "Pasif") e.CellStyle.ForeColor = AppTheme.TextSecondary;
                else e.CellStyle.ForeColor = AppTheme.Dark;
            }
            else if (colName == "colModeration")
            {
                e.CellStyle.ForeColor = val.StartsWith("Kısıtlı", StringComparison.Ordinal)
                    ? AppTheme.Error
                    : AppTheme.TextSecondary;
            }
        }

        private void StatIcon_Paint(object sender, PaintEventArgs e)
        {
            Panel p = sender as Panel;
            if (p == null) return;
            string key = p.Tag as string;
            if (string.IsNullOrEmpty(key)) return;

            Color c = AppTheme.Dark;
            if (key == "vehicles") c = AppTheme.Success;
            else if (key == "shield") c = AppTheme.Error;
            else if (key == "dashboard") c = AppTheme.TextSecondary;

            BrandVisualHelper.DrawNavigationIcon(e.Graphics, new Rectangle(2, 2, p.Width - 4, p.Height - 4), key, c);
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
