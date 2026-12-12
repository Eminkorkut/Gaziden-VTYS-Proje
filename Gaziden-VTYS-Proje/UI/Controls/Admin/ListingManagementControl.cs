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

        private readonly List<Bitmap> _rowThumbnails = new List<Bitmap>();
        private PreviewAppContext _appContext;
        private SessionContext _sessionContext;
        private TabMode _selectedTab = TabMode.All;
        private int _contextListingId;
        private bool _isInitializing;
        private bool _isModalOpen;

        public ListingManagementControl()
        {
            InitializeComponent();
            ApplyTheme();

            BrandVisualHelper.EnableDoubleBuffering(dgvListings);
            BrandVisualHelper.EnableDoubleBuffering(pnlFilterCard);

            PopulateStaticFilterOptions();
            UpdateTabVisuals();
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
                cmbBrand.Items.Add(AllOption);
                foreach (string b in MockVehicleCatalog.GetBrands())
                {
                    cmbBrand.Items.Add(b);
                }
                cmbBrand.SelectedIndex = 0;

                UpdateModelOptions(null);

                cmbSellerStatus.Items.Clear();
                cmbSellerStatus.Items.Add(AllOption);
                cmbSellerStatus.Items.Add("Aktif Hesap");
                cmbSellerStatus.Items.Add("Pasif Hesap");
                cmbSellerStatus.SelectedIndex = 0;

                cmbCity.Items.Clear();
                cmbCity.Items.Add(AllOption);
                foreach (string c in MockVehicleCatalog.GetCities())
                {
                    cmbCity.Items.Add(c);
                }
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

        private void UpdateModelOptions(string brand)
        {
            cmbModel.Items.Clear();
            cmbModel.Items.Add(AllOption);
            if (!string.IsNullOrWhiteSpace(brand) && !string.Equals(brand, AllOption, StringComparison.Ordinal))
            {
                if (_appContext != null && _appContext.CatalogStore != null)
                {
                    VehicleBrandModel b = _appContext.CatalogStore.FindBrandByName(brand);
                    if (b != null)
                    {
                        foreach (VehicleModelEntry m in _appContext.CatalogStore.GetModelsByBrandId(b.Id))
                        {
                            cmbModel.Items.Add(m.Name);
                        }
                    }
                }
                else
                {
                    foreach (string m in MockVehicleCatalog.GetModelsByBrand(brand))
                    {
                        cmbModel.Items.Add(m);
                    }
                }
            }
            cmbModel.SelectedIndex = 0;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            BrandVisualHelper.ApplyPlaceholder(txtSearch, "İlan no, başlık, marka, model, satıcı adı/ID/e-posta ara...");
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!IsInDesignMode() && _appContext != null)
            {
                RefreshData();
            }
        }

        private bool IsInDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode;
        }

        public void SetContext(PreviewAppContext appContext, SessionContext sessionContext)
        {
            _appContext = appContext;
            _sessionContext = sessionContext;
            if (!IsInDesignMode() && _appContext != null)
            {
                RefreshData();
            }
        }

        public void RefreshData()
        {
            if (_appContext == null || _appContext.ListingStore == null)
            {
                return;
            }

            SyncBrandFilterFromCatalog();

            string authError;
            IReadOnlyList<ListingPreviewModel> allListings = _appContext.ListingStore.GetAllForAdmin(
                _sessionContext,
                _appContext.UserStore,
                out authError);

            int total = allListings.Count;
            int active = allListings.Count(x => x.Status == ListingStatus.Active);
            int inactive = allListings.Count(x => x.Status == ListingStatus.Inactive);
            int sold = allListings.Count(x => x.Status == ListingStatus.Sold);
            int restricted = allListings.Count(x => x.IsRestricted);
            int visibleActive = allListings.Count(x => _appContext.ListingStore.IsListingVisible(x, _appContext.UserStore));

            lblTotalListings.Text = total.ToString("N0", TrCulture);
            lblActiveListings.Text = active.ToString("N0", TrCulture);
            lblInactiveListings.Text = inactive.ToString("N0", TrCulture);
            lblSoldListings.Text = sold.ToString("N0", TrCulture);
            lblRestrictedListings.Text = restricted.ToString("N0", TrCulture);
            lblVisibleActiveHint.Text = string.Format(TrCulture, "Normal kullanıcılara görünür aktif ilan: {0}", visibleActive);

            btnAll.Text = string.Format(TrCulture, "Tüm İlanlar ({0})", total);
            btnActive.Text = string.Format(TrCulture, "Aktif ({0})", active);
            btnInactive.Text = string.Format(TrCulture, "Pasif ({0})", inactive);
            btnSold.Text = string.Format(TrCulture, "Satıldı ({0})", sold);
            btnRestricted.Text = string.Format(TrCulture, "Yönetici Kısıtlamalı ({0})", restricted);

            ApplyFiltersAndRender(allListings);
        }

        private void SyncBrandFilterFromCatalog()
        {
            if (_appContext == null || _appContext.CatalogStore == null)
            {
                return;
            }

            string prevBrand = cmbBrand.SelectedItem as string;
            string prevModel = cmbModel.SelectedItem as string;

            _isInitializing = true;
            try
            {
                StringComparer cmp = StringComparer.Create(TrCulture, true);
                cmbBrand.Items.Clear();
                cmbBrand.Items.Add(AllOption);
                foreach (VehicleBrandModel b in _appContext.CatalogStore.GetAllBrands().OrderBy(x => x.Name, cmp))
                {
                    cmbBrand.Items.Add(b.Name);
                }

                int bIdx = !string.IsNullOrEmpty(prevBrand) ? cmbBrand.Items.IndexOf(prevBrand) : 0;
                cmbBrand.SelectedIndex = bIdx >= 0 ? bIdx : 0;

                UpdateModelOptions(cmbBrand.SelectedItem as string);
                int mIdx = !string.IsNullOrEmpty(prevModel) ? cmbModel.Items.IndexOf(prevModel) : 0;
                cmbModel.SelectedIndex = mIdx >= 0 ? mIdx : 0;
            }
            finally
            {
                _isInitializing = false;
            }
        }

        public void ClearFilters()
        {
            _isInitializing = true;
            try
            {
                _selectedTab = TabMode.All;
                txtSearch.Text = string.Empty;
                cmbBrand.SelectedIndex = 0;
                UpdateModelOptions(null);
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
            RefreshData();
        }

        private void ApplyFiltersAndRender(IReadOnlyList<ListingPreviewModel> allListings)
        {
            lblFilterError.Text = string.Empty;

            if (nudMinPrice.Value > 0 && nudMaxPrice.Value > 0 && nudMinPrice.Value > nudMaxPrice.Value)
            {
                lblFilterError.Text = "Minimum fiyat maksimum fiyattan büyük olamaz.";
                return;
            }

            if (dtpStartDate.Checked && dtpEndDate.Checked && dtpStartDate.Value.Date > dtpEndDate.Value.Date)
            {
                lblFilterError.Text = "Başlangıç tarihi bitiş tarihinden sonra olamaz.";
                return;
            }

            IEnumerable<ListingPreviewModel> query = allListings;

            // Durum sekmesi
            switch (_selectedTab)
            {
                case TabMode.Active:
                    query = query.Where(x => x.Status == ListingStatus.Active);
                    break;
                case TabMode.Inactive:
                    query = query.Where(x => x.Status == ListingStatus.Inactive);
                    break;
                case TabMode.Sold:
                    query = query.Where(x => x.Status == ListingStatus.Sold);
                    break;
                case TabMode.Restricted:
                    query = query.Where(x => x.IsRestricted);
                    break;
            }

            // Genel arama (ilan no, başlık, marka, model, satıcı adı, satıcı ID, satıcı e-posta)
            string search = (txtSearch.Text ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(search))
            {
                CompareInfo compare = TrCulture.CompareInfo;
                string cleanId = search.TrimStart('#');

                query = query.Where(item =>
                {
                    UserPreviewModel seller = ResolveSeller(item.OwnerId);
                    string sellerName = ResolveSellerDisplayName(item);
                    string sellerEmail = seller != null ? (seller.Email ?? string.Empty) : string.Empty;

                    return item.Id.ToString(TrCulture).IndexOf(cleanId, StringComparison.OrdinalIgnoreCase) >= 0 ||
                           item.OwnerId.ToString(TrCulture).IndexOf(cleanId, StringComparison.OrdinalIgnoreCase) >= 0 ||
                           compare.IndexOf(item.Title ?? string.Empty, search, CompareOptions.IgnoreCase) >= 0 ||
                           compare.IndexOf(item.Brand ?? string.Empty, search, CompareOptions.IgnoreCase) >= 0 ||
                           compare.IndexOf(item.Model ?? string.Empty, search, CompareOptions.IgnoreCase) >= 0 ||
                           compare.IndexOf(sellerName, search, CompareOptions.IgnoreCase) >= 0 ||
                           compare.IndexOf(sellerEmail, search, CompareOptions.IgnoreCase) >= 0;
                });
            }

            string selectedBrand = cmbBrand.SelectedItem as string;
            if (!string.IsNullOrEmpty(selectedBrand) && selectedBrand != AllOption)
            {
                query = query.Where(x => string.Equals(x.Brand, selectedBrand, StringComparison.OrdinalIgnoreCase));
            }

            string selectedModel = cmbModel.SelectedItem as string;
            if (!string.IsNullOrEmpty(selectedModel) && selectedModel != AllOption)
            {
                query = query.Where(x => string.Equals(x.Model, selectedModel, StringComparison.OrdinalIgnoreCase));
            }

            if (cmbSellerStatus.SelectedIndex == 1)
            {
                query = query.Where(x => _appContext.UserStore == null || _appContext.UserStore.IsUserActive(x.OwnerId));
            }
            else if (cmbSellerStatus.SelectedIndex == 2)
            {
                query = query.Where(x => _appContext.UserStore != null && !_appContext.UserStore.IsUserActive(x.OwnerId));
            }

            string selectedCity = cmbCity.SelectedItem as string;
            if (!string.IsNullOrEmpty(selectedCity) && selectedCity != AllOption)
            {
                query = query.Where(x => string.Equals(x.City, selectedCity, StringComparison.OrdinalIgnoreCase));
            }

            if (nudMinPrice.Value > 0)
            {
                decimal minP = nudMinPrice.Value;
                query = query.Where(x => x.Price >= minP);
            }

            if (nudMaxPrice.Value > 0)
            {
                decimal maxP = nudMaxPrice.Value;
                query = query.Where(x => x.Price <= maxP);
            }

            if (dtpStartDate.Checked)
            {
                DateTime start = dtpStartDate.Value.Date;
                query = query.Where(x => x.ListingDate.Date >= start);
            }

            if (dtpEndDate.Checked)
            {
                DateTime end = dtpEndDate.Value.Date;
                query = query.Where(x => x.ListingDate.Date <= end);
            }

            List<ListingPreviewModel> sorted = ApplySorting(query).ToList();
            lblResultCount.Text = string.Format(TrCulture, "{0} ilan bulundu", sorted.Count);

            if (sorted.Count == 0)
            {
                dgvListings.Rows.Clear();
                DisposeRowThumbnails();
                dgvListings.Visible = false;
                pnlEmptyState.Visible = true;
                lblEmptyTitle.Text = allListings.Count == 0
                    ? "Platformda henüz ilan bulunmuyor."
                    : "Arama kriterlerinize uygun ilan bulunamadı.";
                btnEmptyClear.Visible = allListings.Count > 0;
                btnEmptyClear.Left = Math.Max(16, (pnlEmptyState.Width - btnEmptyClear.Width) / 2);
                return;
            }

            pnlEmptyState.Visible = false;
            dgvListings.Visible = true;
            PopulateGrid(sorted);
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
                case "Kilometre Artan":
                    return source.OrderBy(x => x.Mileage).ThenByDescending(x => x.ListingDate);
                case "Kilometre Azalan":
                    return source.OrderByDescending(x => x.Mileage).ThenByDescending(x => x.ListingDate);
                default:
                    return source.OrderByDescending(x => x.ListingDate).ThenByDescending(x => x.Id);
            }
        }

        private void PopulateGrid(List<ListingPreviewModel> listings)
        {
            dgvListings.Rows.Clear();
            DisposeRowThumbnails();

            foreach (ListingPreviewModel item in listings)
            {
                Bitmap thumb = CreateRowThumbnail(item);
                _rowThumbnails.Add(thumb);

                string infoText = string.Format(
                    TrCulture,
                    "{0} ({1} {2}, {3})",
                    item.Title ?? string.Empty,
                    item.Brand ?? string.Empty,
                    item.Model ?? string.Empty,
                    item.ModelYear);

                string sellerName = ResolveSellerDisplayName(item);
                string sellerCol = string.Format(TrCulture, "{0} (#{1})", sellerName, item.OwnerId);
                string modText = item.IsRestricted
                    ? ("Kısıtlı: " + (item.ModerationReason ?? string.Empty))
                    : "Normal";

                int rowIdx = dgvListings.Rows.Add(
                    thumb,
                    "#" + item.Id.ToString(TrCulture),
                    infoText,
                    sellerCol,
                    string.Format(TrCulture, "{0:N0} TL", item.Price),
                    item.ListingDate.ToString("dd.MM.yyyy", TrCulture),
                    item.Status.ToTurkishText(),
                    modText);

                dgvListings.Rows[rowIdx].Tag = item.Id;
            }

            dgvListings.ClearSelection();
        }

        private static Bitmap CreateRowThumbnail(ListingPreviewModel listing)
        {
            Bitmap bmp = new Bitmap(68, 42);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                if (listing.CoverImage != null)
                {
                    BrandVisualHelper.DrawAspectFitImage(g, new Rectangle(0, 0, bmp.Width, bmp.Height), listing.CoverImage);
                }
                else
                {
                    BrandVisualHelper.DrawVehicleThumbnail(g, bmp.Size, string.Empty, listing.Model, listing.Id);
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

        private UserPreviewModel ResolveSeller(int ownerId)
        {
            if (_appContext == null || _appContext.UserStore == null || ownerId <= 0)
            {
                return null;
            }

            return _appContext.UserStore.GetById(ownerId);
        }

        private string ResolveSellerDisplayName(ListingPreviewModel listing)
        {
            UserPreviewModel user = ResolveSeller(listing.OwnerId);
            if (user != null && !string.IsNullOrWhiteSpace(user.FullName))
            {
                return user.FullName;
            }

            if (_appContext != null && _appContext.ListingStore != null)
            {
                ListingDetailModel detail = _appContext.ListingStore.GetDetailById(listing.Id);
                if (detail != null && !string.IsNullOrWhiteSpace(detail.SellerName))
                {
                    return detail.SellerName;
                }
            }

            return "Bilinmeyen Satıcı";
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
            RefreshData();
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
            if (_appContext == null)
            {
                return;
            }

            ListingPreviewModel listing = _appContext.ListingStore.GetById(listingId);
            if (listing == null)
            {
                return;
            }

            _contextListingId = listingId;
            bool isSold = listing.Status == ListingStatus.Sold;
            bool isRestricted = listing.IsRestricted;

            miEdit.Enabled = !isSold;
            miRestrict.Visible = !isRestricted && !isSold;
            miRemoveRestriction.Visible = isRestricted;

            cmsListingActions.Show(dgvListings, loc);
        }

        public void OpenListingDetail(int listingId)
        {
            if (_isModalOpen || _appContext == null)
            {
                return;
            }

            ListingDetailModel detail = _appContext.ListingStore.GetDetailById(listingId);
            if (detail == null)
            {
                MessageBox.Show("İlan bulunamadı.", "Gaziden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _isModalOpen = true;
            try
            {
                using (ListingDetailForm form = new ListingDetailForm(
                    detail,
                    _appContext.FavoriteStore,
                    _sessionContext != null ? _sessionContext.UserId : 0,
                    _appContext.UserStore,
                    _sessionContext))
                {
                    form.ShowDialog(FindForm());
                }
            }
            finally
            {
                _isModalOpen = false;
            }
        }

        public void OpenEditListing(int listingId)
        {
            if (_isModalOpen || _appContext == null)
            {
                return;
            }

            string err;
            if (!_appContext.ListingStore.CanEditByAdmin(listingId, _sessionContext, _appContext.UserStore, out err))
            {
                MessageBox.Show(err ?? "Bu ilan düzenlenemez.", "Gaziden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _isModalOpen = true;
            try
            {
                using (EditListingForm form = new EditListingForm(_appContext.ListingStore, _appContext.UserStore, _sessionContext, listingId))
                {
                    if (!form.LoadedSuccessfully)
                    {
                        return;
                    }

                    if (form.ShowDialog(FindForm()) == DialogResult.OK)
                    {
                        RefreshData();
                    }
                }
            }
            finally
            {
                _isModalOpen = false;
            }
        }

        public void OpenSellerDetail(int listingId)
        {
            if (_isModalOpen || _appContext == null)
            {
                return;
            }

            ListingPreviewModel listing = _appContext.ListingStore.GetById(listingId);
            if (listing == null)
            {
                return;
            }

            UserPreviewModel seller = ResolveSeller(listing.OwnerId);
            if (seller == null)
            {
                MessageBox.Show(
                    string.Format(TrCulture, "Satıcı kaydı (#{0}) ortak kullanıcı koleksiyonunda bulunamadı (veri tutarsızlığı).", listing.OwnerId),
                    "Gaziden - Satıcı Bulunamadı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            _isModalOpen = true;
            try
            {
                using (UserDetailForm form = new UserDetailForm(_appContext, seller.Id))
                {
                    if (form.LoadedSuccessfully)
                    {
                        form.ShowDialog(FindForm());
                    }
                }
            }
            finally
            {
                _isModalOpen = false;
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

        private void MiRestrict_Click(object sender, EventArgs e)
        {
            if (_isModalOpen || _appContext == null)
            {
                return;
            }

            ListingPreviewModel listing = _appContext.ListingStore.GetById(_contextListingId);
            if (listing == null)
            {
                return;
            }

            _isModalOpen = true;
            try
            {
                using (ListingModerationForm form = new ListingModerationForm(listing, ResolveSellerDisplayName(listing)))
                {
                    if (form.ShowDialog(FindForm()) == DialogResult.OK)
                    {
                        string err;
                        if (!_appContext.ListingStore.RestrictListing(
                            _contextListingId,
                            _sessionContext,
                            _appContext.UserStore,
                            form.SelectedReason,
                            form.ModerationNote,
                            out err))
                        {
                            MessageBox.Show(err ?? "Moderasyon kısıtlaması uygulanamadı.", "Gaziden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        RefreshData();
                    }
                }
            }
            finally
            {
                _isModalOpen = false;
            }
        }

        private void MiRemoveRestriction_Click(object sender, EventArgs e)
        {
            if (_appContext == null)
            {
                return;
            }

            ListingPreviewModel listing = _appContext.ListingStore.GetById(_contextListingId);
            if (listing == null)
            {
                return;
            }

            string msg = string.Format(
                TrCulture,
                "#{0} numaralı ilan üzerindeki yönetici kısıtlamasını kaldırmak istiyor musunuz?\n\nMevcut Moderasyon Nedeni: {1}",
                listing.Id,
                string.IsNullOrWhiteSpace(listing.ModerationReason) ? "Belirtilmemiş" : listing.ModerationReason);

            if (MessageBox.Show(msg, "Gaziden - Kısıtlamayı Kaldır", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            string err;
            if (!_appContext.ListingStore.RemoveRestriction(_contextListingId, _sessionContext, _appContext.UserStore, out err))
            {
                MessageBox.Show(err ?? "Kısıtlama kaldırılamadı.", "Gaziden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RefreshData();
        }

        private void MiDelete_Click(object sender, EventArgs e)
        {
            if (_appContext == null)
            {
                return;
            }

            ListingPreviewModel listing = _appContext.ListingStore.GetById(_contextListingId);
            if (listing == null)
            {
                return;
            }

            int affectedFavs = _appContext.FavoriteStore != null
                ? _appContext.FavoriteStore.GetFavoriteCountByListingId(listing.Id)
                : 0;

            string msg = string.Format(
                TrCulture,
                "İlan No: #{0}\nBaşlık: {1}\nSatıcı: {2}\nDurum: {3}\nEtkilenecek Favori Kaydı: {4}\n\nBu ilan platformdan kaldırılacak ve ilgili favori kayıtları temizlenecektir. İşlemi onaylıyor musunuz?",
                listing.Id,
                listing.Title ?? string.Empty,
                ResolveSellerDisplayName(listing),
                listing.Status.ToTurkishText(),
                affectedFavs);

            if (MessageBox.Show(msg, "Gaziden - İlan Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            string err;
            if (!_appContext.ListingStore.DeleteByAdmin(_contextListingId, _sessionContext, _appContext.UserStore, out err))
            {
                MessageBox.Show(err ?? "İlan silinemedi.", "Gaziden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RefreshData();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void BtnFilter_Click(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void BtnClearFilters_Click(object sender, EventArgs e)
        {
            ClearFilters();
        }

        private void CmbBrand_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isInitializing)
            {
                return;
            }

            _isInitializing = true;
            try
            {
                UpdateModelOptions(cmbBrand.SelectedItem as string);
            }
            finally
            {
                _isInitializing = false;
            }

            RefreshData();
        }

        private void FilterControl_Changed(object sender, EventArgs e)
        {
            if (!_isInitializing)
            {
                RefreshData();
            }
        }

        private void TxtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                RefreshData();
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
