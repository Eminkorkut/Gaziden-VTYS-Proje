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
    public partial class VehicleManagementControl : UserControl
    {
        private sealed class BrandFilterItem
        {
            public int? BrandId;
            public string Text;
            public override string ToString() { return Text; }
        }

        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");
        private static readonly StringComparer TrComparer = StringComparer.Create(TrCulture, true);

        private PreviewAppContext _appContext;
        private SessionContext _sessionContext;
        private bool _isModelsTab;
        private int _contextBrandId;
        private int _contextModelId;
        private bool _isInitializing;
        private bool _isModalOpen;

        public VehicleManagementControl()
        {
            InitializeComponent();
            ApplyTheme();

            BrandVisualHelper.EnableDoubleBuffering(dgvBrands);
            BrandVisualHelper.EnableDoubleBuffering(dgvModels);
            BrandVisualHelper.EnableDoubleBuffering(pnlFilterHost);

            PopulateStaticOptions();
            UpdateTabState();
        }

        private void ApplyTheme()
        {
            BackColor = AppTheme.Background;
            pnlRoot.BackColor = AppTheme.Background;
            lblTitle.ForeColor = AppTheme.TextPrimary;
            lblDescription.ForeColor = AppTheme.TextSecondary;

            AppTheme.ApplyPrimaryButton(btnCreateBrand);
            AppTheme.ApplyPrimaryButton(btnEmptyAction);

            btnCreateModel.BackColor = AppTheme.Dark;
            btnCreateModel.ForeColor = AppTheme.Surface;
            btnCreateModel.FlatAppearance.MouseOverBackColor = AppTheme.DarkHover;

            btnRefresh.BackColor = AppTheme.Surface;
            btnRefresh.ForeColor = AppTheme.Dark;
            btnRefresh.FlatAppearance.BorderColor = AppTheme.Border;

            lblTotalBrands.ForeColor = AppTheme.TextPrimary;
            lblActiveBrands.ForeColor = AppTheme.Success;
            lblTotalModels.ForeColor = AppTheme.Dark;
            lblAvailableModels.ForeColor = AppTheme.Success;

            miBrandDelete.ForeColor = AppTheme.Error;
            miModelDelete.ForeColor = AppTheme.Error;
        }

        private void PopulateStaticOptions()
        {
            _isInitializing = true;
            try
            {
                cmbBrandStatus.Items.Clear();
                cmbBrandStatus.Items.Add("Durum: Tümü");
                cmbBrandStatus.Items.Add("Aktif");
                cmbBrandStatus.Items.Add("Pasif");
                cmbBrandStatus.SelectedIndex = 0;

                cmbBrandSort.Items.Clear();
                cmbBrandSort.Items.Add("Marka Adı A–Z");
                cmbBrandSort.Items.Add("Marka Adı Z–A");
                cmbBrandSort.Items.Add("En Yeni Eklenenler");
                cmbBrandSort.Items.Add("En Eski Eklenenler");
                cmbBrandSort.Items.Add("Model Sayısı Artan");
                cmbBrandSort.Items.Add("Model Sayısı Azalan");
                cmbBrandSort.SelectedIndex = 0;

                cmbModelStatus.Items.Clear();
                cmbModelStatus.Items.Add("Model: Tümü");
                cmbModelStatus.Items.Add("Aktif");
                cmbModelStatus.Items.Add("Pasif");
                cmbModelStatus.SelectedIndex = 0;

                cmbAvailability.Items.Clear();
                cmbAvailability.Items.Add("Kullanım: Tümü");
                cmbAvailability.Items.Add("Kullanılabilir");
                cmbAvailability.Items.Add("Kullanılamıyor");
                cmbAvailability.SelectedIndex = 0;

                cmbModelSort.Items.Clear();
                cmbModelSort.Items.Add("Model Adı A–Z");
                cmbModelSort.Items.Add("Model Adı Z–A");
                cmbModelSort.Items.Add("Marka Adı A–Z");
                cmbModelSort.Items.Add("En Yeni Eklenenler");
                cmbModelSort.Items.Add("En Eski Eklenenler");
                cmbModelSort.Items.Add("İlan Sayısı Artan");
                cmbModelSort.Items.Add("İlan Sayısı Azalan");
                cmbModelSort.SelectedIndex = 0;
            }
            finally
            {
                _isInitializing = false;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            BrandVisualHelper.ApplyPlaceholder(txtBrandSearch, "Marka adı veya marka no ara...");
            BrandVisualHelper.ApplyPlaceholder(txtModelSearch, "Model adı veya model no ara...");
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

        public void SwitchToBrandsTab()
        {
            _isModelsTab = false;
            UpdateTabState();
            RefreshData();
        }

        public void SwitchToModelsTab(int? filterBrandId = null)
        {
            _isModelsTab = true;
            UpdateTabState();

            if (_appContext != null)
            {
                RebuildBrandFilterDropdown(filterBrandId);
                RefreshData();
            }
        }

        private void UpdateTabState()
        {
            StyleTab(btnBrands, !_isModelsTab);
            StyleTab(btnModels, _isModelsTab);

            tlpBrandFilters.Visible = !_isModelsTab;
            tlpModelFilters.Visible = _isModelsTab;
        }

        private static void StyleTab(Button btn, bool active)
        {
            btn.BackColor = active ? AppTheme.Primary : AppTheme.Surface;
            btn.ForeColor = active ? AppTheme.Dark : AppTheme.TextSecondary;
            btn.FlatAppearance.BorderColor = active ? AppTheme.Primary : AppTheme.Border;
            btn.Font = new Font(
                active ? AppTheme.FontFamilySemibold : AppTheme.FontFamily,
                9F,
                active ? FontStyle.Bold : FontStyle.Regular);
        }

        public void RefreshData()
        {
            if (_appContext == null || _appContext.CatalogStore == null)
            {
                return;
            }

            InMemoryVehicleCatalogStore catalog = _appContext.CatalogStore;
            IReadOnlyList<VehicleBrandModel> allBrands = catalog.GetAllBrands();
            IReadOnlyList<VehicleModelEntry> allModels = catalog.GetAllModels();

            int activeBrandCount = allBrands.Count(b => b.IsActive);
            int availModelCount = allModels.Count(m => catalog.IsModelAvailable(m.Id));

            lblTotalBrands.Text = allBrands.Count.ToString("N0", TrCulture);
            lblActiveBrands.Text = activeBrandCount.ToString("N0", TrCulture);
            lblTotalModels.Text = allModels.Count.ToString("N0", TrCulture);
            lblAvailableModels.Text = availModelCount.ToString("N0", TrCulture);

            btnBrands.Text = string.Format(TrCulture, "Markalar ({0})", allBrands.Count);
            btnModels.Text = string.Format(TrCulture, "Modeller ({0})", allModels.Count);

            BrandFilterItem prevBrandSel = cmbBrandFilter.SelectedItem as BrandFilterItem;
            RebuildBrandFilterDropdown(prevBrandSel != null ? prevBrandSel.BrandId : null);

            if (_isModelsTab)
            {
                RenderModels(allModels);
            }
            else
            {
                RenderBrands(allBrands);
            }
        }

        private void RebuildBrandFilterDropdown(int? selectedBrandId)
        {
            if (_appContext == null || _appContext.CatalogStore == null)
            {
                return;
            }

            _isInitializing = true;
            try
            {
                cmbBrandFilter.Items.Clear();
                cmbBrandFilter.Items.Add(new BrandFilterItem { BrandId = null, Text = "Marka: Tümü" });

                foreach (VehicleBrandModel b in _appContext.CatalogStore.GetAllBrands().OrderBy(x => x.Name, TrComparer))
                {
                    string suffix = b.IsActive ? string.Empty : " (Pasif)";
                    cmbBrandFilter.Items.Add(new BrandFilterItem { BrandId = b.Id, Text = b.Name + suffix });
                }

                int matchIndex = 0;
                if (selectedBrandId.HasValue)
                {
                    for (int i = 0; i < cmbBrandFilter.Items.Count; i++)
                    {
                        BrandFilterItem item = (BrandFilterItem)cmbBrandFilter.Items[i];
                        if (item.BrandId.HasValue && item.BrandId.Value == selectedBrandId.Value)
                        {
                            matchIndex = i;
                            break;
                        }
                    }
                }
                cmbBrandFilter.SelectedIndex = matchIndex;
            }
            finally
            {
                _isInitializing = false;
            }
        }

        private void RenderBrands(IReadOnlyList<VehicleBrandModel> allBrands)
        {
            InMemoryVehicleCatalogStore catalog = _appContext.CatalogStore;
            InMemoryListingStore listings = _appContext.ListingStore;
            IEnumerable<VehicleBrandModel> query = allBrands;

            string search = (txtBrandSearch.Text ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(search))
            {
                CompareInfo cmp = TrCulture.CompareInfo;
                string cleanId = search.TrimStart('#');
                query = query.Where(b =>
                    b.Id.ToString(TrCulture).IndexOf(cleanId, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    cmp.IndexOf(b.Name ?? string.Empty, search, CompareOptions.IgnoreCase) >= 0);
            }

            if (cmbBrandStatus.SelectedIndex == 1) query = query.Where(b => b.IsActive);
            else if (cmbBrandStatus.SelectedIndex == 2) query = query.Where(b => !b.IsActive);

            string sort = cmbBrandSort.SelectedItem as string;
            switch (sort)
            {
                case "Marka Adı Z–A":
                    query = query.OrderByDescending(b => b.Name, TrComparer);
                    break;
                case "En Yeni Eklenenler":
                    query = query.OrderByDescending(b => b.CreatedAt).ThenByDescending(b => b.Id);
                    break;
                case "En Eski Eklenenler":
                    query = query.OrderBy(b => b.CreatedAt).ThenBy(b => b.Id);
                    break;
                case "Model Sayısı Artan":
                    query = query.OrderBy(b => catalog.GetModelsByBrandId(b.Id).Count).ThenBy(b => b.Name, TrComparer);
                    break;
                case "Model Sayısı Azalan":
                    query = query.OrderByDescending(b => catalog.GetModelsByBrandId(b.Id).Count).ThenBy(b => b.Name, TrComparer);
                    break;
                default:
                    query = query.OrderBy(b => b.Name, TrComparer);
                    break;
            }

            List<VehicleBrandModel> list = query.ToList();
            lblResultCount.Text = string.Format(TrCulture, "{0} marka bulundu", list.Count);
            dgvModels.Visible = false;

            if (list.Count == 0)
            {
                dgvBrands.Rows.Clear();
                dgvBrands.Visible = false;
                pnlEmptyState.Visible = true;
                lblEmptyTitle.Text = allBrands.Count == 0
                    ? "Henüz marka kaydı bulunmuyor."
                    : "Arama kriterlerinize uygun kayıt bulunamadı.";
                btnEmptyAction.Text = allBrands.Count == 0 ? "+ Yeni Marka" : "Filtreleri Temizle";
                btnEmptyAction.Tag = allBrands.Count == 0 ? "create_brand" : "clear_brands";
                btnEmptyAction.Left = Math.Max(16, (pnlEmptyState.Width - btnEmptyAction.Width) / 2);
                return;
            }

            pnlEmptyState.Visible = false;
            dgvBrands.Visible = true;
            dgvBrands.Rows.Clear();

            foreach (VehicleBrandModel b in list)
            {
                IReadOnlyList<VehicleModelEntry> brandModels = catalog.GetModelsByBrandId(b.Id);
                int availModels = brandModels.Count(m => catalog.IsModelAvailable(m.Id));
                int listingCount = listings != null ? listings.CountListingsByBrandId(b.Id, catalog) : 0;

                int idx = dgvBrands.Rows.Add(
                    "#" + b.Id.ToString(TrCulture),
                    b.Name,
                    brandModels.Count.ToString("N0", TrCulture),
                    availModels.ToString("N0", TrCulture),
                    listingCount.ToString("N0", TrCulture),
                    b.IsActive ? "Aktif" : "Pasif",
                    b.CreatedAt.ToString("dd.MM.yyyy", TrCulture));

                dgvBrands.Rows[idx].Tag = b.Id;
            }

            dgvBrands.ClearSelection();
        }

        private void RenderModels(IReadOnlyList<VehicleModelEntry> allModels)
        {
            InMemoryVehicleCatalogStore catalog = _appContext.CatalogStore;
            InMemoryListingStore listings = _appContext.ListingStore;
            IEnumerable<VehicleModelEntry> query = allModels;

            string search = (txtModelSearch.Text ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(search))
            {
                CompareInfo cmp = TrCulture.CompareInfo;
                string cleanId = search.TrimStart('#');
                query = query.Where(m =>
                    m.Id.ToString(TrCulture).IndexOf(cleanId, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    cmp.IndexOf(m.Name ?? string.Empty, search, CompareOptions.IgnoreCase) >= 0 ||
                    cmp.IndexOf(catalog.ResolveBrandName(m.BrandId), search, CompareOptions.IgnoreCase) >= 0);
            }

            BrandFilterItem selectedBrand = cmbBrandFilter.SelectedItem as BrandFilterItem;
            if (selectedBrand != null && selectedBrand.BrandId.HasValue)
            {
                int bid = selectedBrand.BrandId.Value;
                query = query.Where(m => m.BrandId == bid);
            }

            if (cmbModelStatus.SelectedIndex == 1) query = query.Where(m => m.IsActive);
            else if (cmbModelStatus.SelectedIndex == 2) query = query.Where(m => !m.IsActive);

            if (cmbAvailability.SelectedIndex == 1) query = query.Where(m => catalog.IsModelAvailable(m.Id));
            else if (cmbAvailability.SelectedIndex == 2) query = query.Where(m => !catalog.IsModelAvailable(m.Id));

            string sort = cmbModelSort.SelectedItem as string;
            switch (sort)
            {
                case "Model Adı Z–A":
                    query = query.OrderByDescending(m => m.Name, TrComparer);
                    break;
                case "Marka Adı A–Z":
                    query = query.OrderBy(m => catalog.ResolveBrandName(m.BrandId), TrComparer).ThenBy(m => m.Name, TrComparer);
                    break;
                case "En Yeni Eklenenler":
                    query = query.OrderByDescending(m => m.CreatedAt).ThenByDescending(m => m.Id);
                    break;
                case "En Eski Eklenenler":
                    query = query.OrderBy(m => m.CreatedAt).ThenBy(m => m.Id);
                    break;
                case "İlan Sayısı Artan":
                    query = query.OrderBy(m => listings != null ? listings.CountListingsByModelId(m.Id) : 0).ThenBy(m => m.Name, TrComparer);
                    break;
                case "İlan Sayısı Azalan":
                    query = query.OrderByDescending(m => listings != null ? listings.CountListingsByModelId(m.Id) : 0).ThenBy(m => m.Name, TrComparer);
                    break;
                default:
                    query = query.OrderBy(m => m.Name, TrComparer);
                    break;
            }

            List<VehicleModelEntry> list = query.ToList();
            lblResultCount.Text = string.Format(TrCulture, "{0} model bulundu", list.Count);
            dgvBrands.Visible = false;

            if (list.Count == 0)
            {
                dgvModels.Rows.Clear();
                dgvModels.Visible = false;
                pnlEmptyState.Visible = true;

                if (allModels.Count == 0)
                {
                    lblEmptyTitle.Text = "Henüz model kaydı bulunmuyor.";
                    btnEmptyAction.Text = "+ Yeni Model";
                    btnEmptyAction.Tag = "create_model";
                }
                else if (selectedBrand != null && selectedBrand.BrandId.HasValue && string.IsNullOrEmpty(search) && cmbModelStatus.SelectedIndex == 0 && cmbAvailability.SelectedIndex == 0)
                {
                    lblEmptyTitle.Text = "Bu markaya ait henüz model kaydı bulunmuyor.";
                    btnEmptyAction.Text = "+ Model Ekle";
                    btnEmptyAction.Tag = "create_model_for_brand";
                }
                else
                {
                    lblEmptyTitle.Text = "Arama kriterlerinize uygun kayıt bulunamadı.";
                    btnEmptyAction.Text = "Filtreleri Temizle";
                    btnEmptyAction.Tag = "clear_models";
                }

                btnEmptyAction.Left = Math.Max(16, (pnlEmptyState.Width - btnEmptyAction.Width) / 2);
                return;
            }

            pnlEmptyState.Visible = false;
            dgvModels.Visible = true;
            dgvModels.Rows.Clear();

            foreach (VehicleModelEntry m in list)
            {
                int listingCount = listings != null ? listings.CountListingsByModelId(m.Id) : 0;
                bool isAvail = catalog.IsModelAvailable(m.Id);

                int idx = dgvModels.Rows.Add(
                    "#" + m.Id.ToString(TrCulture),
                    catalog.ResolveBrandName(m.BrandId),
                    m.Name,
                    listingCount.ToString("N0", TrCulture),
                    m.IsActive ? "Aktif" : "Pasif",
                    isAvail ? "Kullanılabilir" : "Kullanılamıyor",
                    m.CreatedAt.ToString("dd.MM.yyyy", TrCulture));

                dgvModels.Rows[idx].Tag = m.Id;
            }

            dgvModels.ClearSelection();
        }

        public void OpenBrandEditor(int? brandId)
        {
            if (_isModalOpen || _appContext == null) return;
            _isModalOpen = true;
            try
            {
                using (BrandEditorForm form = new BrandEditorForm(_appContext.CatalogStore, _appContext.UserStore, _sessionContext, brandId))
                {
                    if (!form.LoadedSuccessfully) return;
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

        public void OpenModelEditor(int? modelId, int? preselectedBrandId)
        {
            if (_isModalOpen || _appContext == null) return;
            _isModalOpen = true;
            try
            {
                using (VehicleModelEditorForm form = new VehicleModelEditorForm(
                    _appContext.CatalogStore,
                    _appContext.UserStore,
                    _appContext.ListingStore,
                    _sessionContext,
                    modelId,
                    preselectedBrandId))
                {
                    if (!form.LoadedSuccessfully) return;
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

        private void BtnCreateBrand_Click(object sender, EventArgs e) { OpenBrandEditor(null); }
        private void BtnCreateModel_Click(object sender, EventArgs e)
        {
            BrandFilterItem sel = _isModelsTab ? (cmbBrandFilter.SelectedItem as BrandFilterItem) : null;
            OpenModelEditor(null, sel != null ? sel.BrandId : null);
        }
        private void BtnRefresh_Click(object sender, EventArgs e) { RefreshData(); }
        private void BtnBrands_Click(object sender, EventArgs e) { SwitchToBrandsTab(); }
        private void BtnModels_Click(object sender, EventArgs e) { SwitchToModelsTab(); }

        private void BrandFilter_Changed(object sender, EventArgs e) { if (!_isInitializing) RefreshData(); }
        private void ModelFilter_Changed(object sender, EventArgs e) { if (!_isInitializing) RefreshData(); }

        private void BtnBrandClear_Click(object sender, EventArgs e)
        {
            _isInitializing = true;
            try
            {
                txtBrandSearch.Text = string.Empty;
                cmbBrandStatus.SelectedIndex = 0;
                cmbBrandSort.SelectedIndex = 0;
            }
            finally { _isInitializing = false; }
            RefreshData();
        }

        private void BtnModelClear_Click(object sender, EventArgs e)
        {
            _isInitializing = true;
            try
            {
                txtModelSearch.Text = string.Empty;
                if (cmbBrandFilter.Items.Count > 0) cmbBrandFilter.SelectedIndex = 0;
                cmbModelStatus.SelectedIndex = 0;
                cmbAvailability.SelectedIndex = 0;
                cmbModelSort.SelectedIndex = 0;
            }
            finally { _isInitializing = false; }
            RefreshData();
        }

        private void BtnEmptyAction_Click(object sender, EventArgs e)
        {
            string act = btnEmptyAction.Tag as string;
            if (act == "create_brand") OpenBrandEditor(null);
            else if (act == "create_model") OpenModelEditor(null, null);
            else if (act == "create_model_for_brand")
            {
                BrandFilterItem sel = cmbBrandFilter.SelectedItem as BrandFilterItem;
                OpenModelEditor(null, sel != null ? sel.BrandId : null);
            }
            else if (act == "clear_brands") BtnBrandClear_Click(sender, e);
            else BtnModelClear_Click(sender, e);
        }

        private void ShowBrandMenu(int brandId, Point loc)
        {
            VehicleBrandModel b = _appContext.CatalogStore.GetBrandById(brandId);
            if (b == null) return;
            _contextBrandId = brandId;
            miBrandAddModel.Enabled = b.IsActive;
            miBrandDeactivate.Visible = b.IsActive;
            miBrandActivate.Visible = !b.IsActive;
            cmsBrandActions.Show(dgvBrands, loc);
        }

        private void ShowModelMenu(int modelId, Point loc)
        {
            VehicleModelEntry m = _appContext.CatalogStore.GetModelById(modelId);
            if (m == null) return;
            _contextModelId = modelId;
            miModelDeactivate.Visible = m.IsActive;
            miModelActivate.Visible = !m.IsActive;
            cmsModelActions.Show(dgvModels, loc);
        }

        private void DgvBrands_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvBrands.Columns[e.ColumnIndex].Name == "colBrandActions" && dgvBrands.Rows[e.RowIndex].Tag is int)
            {
                Rectangle rect = dgvBrands.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true);
                ShowBrandMenu((int)dgvBrands.Rows[e.RowIndex].Tag, new Point(rect.Left, rect.Bottom));
            }
        }

        private void DgvBrands_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvBrands.Rows[e.RowIndex].Tag is int)
            {
                SwitchToModelsTab((int)dgvBrands.Rows[e.RowIndex].Tag);
            }
        }

        private void DgvBrands_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0 && dgvBrands.Rows[e.RowIndex].Tag is int)
            {
                dgvBrands.ClearSelection();
                dgvBrands.Rows[e.RowIndex].Selected = true;
                ShowBrandMenu((int)dgvBrands.Rows[e.RowIndex].Tag, dgvBrands.PointToClient(Cursor.Position));
            }
        }

        private void DgvModels_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvModels.Columns[e.ColumnIndex].Name == "colModelActions" && dgvModels.Rows[e.RowIndex].Tag is int)
            {
                Rectangle rect = dgvModels.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true);
                ShowModelMenu((int)dgvModels.Rows[e.RowIndex].Tag, new Point(rect.Left, rect.Bottom));
            }
        }

        private void DgvModels_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0 && dgvModels.Rows[e.RowIndex].Tag is int)
            {
                dgvModels.ClearSelection();
                dgvModels.Rows[e.RowIndex].Selected = true;
                ShowModelMenu((int)dgvModels.Rows[e.RowIndex].Tag, dgvModels.PointToClient(Cursor.Position));
            }
        }

        private void MiBrandViewModels_Click(object sender, EventArgs e) { SwitchToModelsTab(_contextBrandId); }
        private void MiBrandEdit_Click(object sender, EventArgs e) { OpenBrandEditor(_contextBrandId); }
        private void MiBrandAddModel_Click(object sender, EventArgs e) { OpenModelEditor(null, _contextBrandId); }

        private void MiBrandDeactivate_Click(object sender, EventArgs e)
        {
            VehicleBrandModel b = _appContext.CatalogStore.GetBrandById(_contextBrandId);
            if (b == null) return;
            if (MessageBox.Show(string.Format(TrCulture, "'{0}' markasını pasifleştirmek istediğinizden emin misiniz?\n\nMevcut ilanlar silinmez ancak yeni ilanlarda bu marka ve modelleri seçilemez.", b.Name), "Gaziden - Marka Pasifleştirme", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

            string err;
            if (!_appContext.CatalogStore.SetBrandActive(_sessionContext, _appContext.UserStore, _contextBrandId, false, out err))
            {
                MessageBox.Show(err, "Gaziden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            RefreshData();
        }

        private void MiBrandActivate_Click(object sender, EventArgs e)
        {
            string err;
            if (!_appContext.CatalogStore.SetBrandActive(_sessionContext, _appContext.UserStore, _contextBrandId, true, out err))
            {
                MessageBox.Show(err, "Gaziden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            RefreshData();
        }

        private void MiBrandDelete_Click(object sender, EventArgs e)
        {
            VehicleBrandModel b = _appContext.CatalogStore.GetBrandById(_contextBrandId);
            if (b == null) return;
            if (MessageBox.Show(string.Format(TrCulture, "'{0}' (#{1}) markasını silmek istediğinizden emin misiniz?", b.Name, b.Id), "Gaziden - Marka Silme", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

            string err;
            if (!_appContext.CatalogStore.DeleteBrand(_sessionContext, _appContext.UserStore, _contextBrandId, _appContext.ListingStore, out err))
            {
                MessageBox.Show(err, "Gaziden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            RefreshData();
        }

        private void MiModelEdit_Click(object sender, EventArgs e) { OpenModelEditor(_contextModelId, null); }

        private void MiModelDeactivate_Click(object sender, EventArgs e)
        {
            string err;
            if (!_appContext.CatalogStore.SetModelActive(_sessionContext, _appContext.UserStore, _contextModelId, false, out err))
            {
                MessageBox.Show(err, "Gaziden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            RefreshData();
        }

        private void MiModelActivate_Click(object sender, EventArgs e)
        {
            string err;
            if (!_appContext.CatalogStore.SetModelActive(_sessionContext, _appContext.UserStore, _contextModelId, true, out err))
            {
                MessageBox.Show(err, "Gaziden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            RefreshData();
        }

        private void MiModelDelete_Click(object sender, EventArgs e)
        {
            VehicleModelEntry m = _appContext.CatalogStore.GetModelById(_contextModelId);
            if (m == null) return;
            if (MessageBox.Show(string.Format(TrCulture, "'{0}' (#{1}) modelini silmek istediğinizden emin misiniz?", m.Name, m.Id), "Gaziden - Model Silme", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

            string err;
            if (!_appContext.CatalogStore.DeleteModel(_sessionContext, _appContext.UserStore, _contextModelId, _appContext.ListingStore, out err))
            {
                MessageBox.Show(err, "Gaziden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            RefreshData();
        }

        private void DgvBrands_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvBrands.Columns[e.ColumnIndex].Name == "colBrandStatus" && e.Value != null)
            {
                e.CellStyle.ForeColor = e.Value.ToString() == "Aktif" ? AppTheme.Success : AppTheme.TextSecondary;
            }
        }

        private void DgvModels_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null) return;
            string col = dgvModels.Columns[e.ColumnIndex].Name;
            string val = e.Value.ToString();
            if (col == "colModelStatus")
            {
                e.CellStyle.ForeColor = val == "Aktif" ? AppTheme.Success : AppTheme.TextSecondary;
            }
            else if (col == "colModelAvailability")
            {
                e.CellStyle.ForeColor = val == "Kullanılabilir" ? AppTheme.Success : AppTheme.Error;
            }
        }

        private void StatIcon_Paint(object sender, PaintEventArgs e)
        {
            Panel p = sender as Panel;
            if (p == null) return;
            string key = p.Tag as string;
            if (string.IsNullOrEmpty(key)) return;
            Color c = (key == "shield" || key == "dashboard") ? AppTheme.Success : AppTheme.Dark;
            BrandVisualHelper.DrawNavigationIcon(e.Graphics, new Rectangle(2, 2, p.Width - 4, p.Height - 4), key, c);
        }

        private void CardBorder_Paint(object sender, PaintEventArgs e)
        {
            Panel p = sender as Panel;
            if (p != null) BrandVisualHelper.DrawRoundedCardBorder(e.Graphics, p.Size, AppTheme.CardBorder, 6, 1);
        }
    }
}
