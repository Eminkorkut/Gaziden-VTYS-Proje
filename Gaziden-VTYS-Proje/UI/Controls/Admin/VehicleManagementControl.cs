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
    public partial class VehicleManagementControl : UserControl
    {
        private sealed class BrandFilterItem
        {
            public int? BrandId;
            public string Text;
            public override string ToString() { return Text; }
        }

        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        private AdminCatalogService _adminCatalogService;
        private SessionManager _sessionManager;
        private List<VehicleBrandModel> _pgAllBrands = new List<VehicleBrandModel>();
        private List<AdminBrandStatisticsItem> _pgBrands = new List<AdminBrandStatisticsItem>();
        private List<AdminModelListItem> _pgModels = new List<AdminModelListItem>();
        private CancellationTokenSource _loadCts;
        private bool _isMutating;
        private bool _isModelsTab;
        private int _contextBrandId;
        private int _contextModelId;
        private bool _isInitializing;
        private bool _isModalOpen;

        public event EventHandler SessionInvalidated;

        public VehicleManagementControl()
        {
            InitializeComponent();
            ApplyTheme();

            BrandVisualHelper.EnableDoubleBuffering(dgvBrands);
            BrandVisualHelper.EnableDoubleBuffering(dgvModels);
            BrandVisualHelper.EnableDoubleBuffering(pnlFilterHost);

            PopulateStaticOptions();
            UpdateTabState();
            Disposed += VehicleManagementControl_Disposed;
        }

        private void VehicleManagementControl_Disposed(object sender, EventArgs e)
        {
            CancelPendingOperations();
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

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (IsInDesignMode())
            {
                return;
            }

            if (_adminCatalogService != null)
            {
                await RefreshPostgresAsync();
            }
        }

        private bool IsInDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode;
        }

        public void SetPostgresServices(AdminCatalogService adminCatalogService, SessionManager sessionManager)
        {
            if (adminCatalogService == null) throw new ArgumentNullException("adminCatalogService");
            if (sessionManager == null) throw new ArgumentNullException("sessionManager");

            _adminCatalogService = adminCatalogService;
            _sessionManager = sessionManager;

            _isInitializing = true;
            try
            {
                cmbBrandFilter.Items.Clear();
                cmbBrandFilter.Items.Add(new BrandFilterItem { BrandId = null, Text = "Marka: Tümü" });
                cmbBrandFilter.SelectedIndex = 0;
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
        }

        public async Task RefreshPostgresAsync(int? forceBrandFilterId = null)
        {
            if (_adminCatalogService == null || IsDisposed)
            {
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
            UseWaitCursor = true;

            try
            {
                AdminBrandFilterCriteria brandFilter = BuildPostgresBrandFilter();
                AdminModelFilterCriteria modelFilter = BuildPostgresModelFilter(forceBrandFilterId);

                AdminCatalogSnapshotReadResult result = await _adminCatalogService.GetCatalogSnapshotAsync(brandFilter, modelFilter, cts.Token);
                if (IsDisposed || cts.IsCancellationRequested)
                {
                    return;
                }

                if (result == null || result.SessionInvalidated)
                {
                    RaiseSessionInvalidated(result != null ? result.ErrorMessage : null);
                    return;
                }

                if (!result.IsSuccess)
                {
                    MessageBox.Show(FindForm(), result.ErrorMessage ?? "Katalog verileri yüklenemedi.", "Gaziden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                RenderPostgresSnapshot(result, forceBrandFilterId);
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
                    UseWaitCursor = false;
                }
            }
        }

        private AdminBrandFilterCriteria BuildPostgresBrandFilter()
        {
            bool? isActive = null;
            if (cmbBrandStatus.SelectedIndex == 1) isActive = true;
            else if (cmbBrandStatus.SelectedIndex == 2) isActive = false;

            AdminBrandSortOption sort = AdminBrandSortOption.NameAsc;
            switch (cmbBrandSort.SelectedItem as string)
            {
                case "Marka Adı Z–A": sort = AdminBrandSortOption.NameDesc; break;
                case "En Yeni Eklenenler": sort = AdminBrandSortOption.Newest; break;
                case "En Eski Eklenenler": sort = AdminBrandSortOption.Oldest; break;
                case "Model Sayısı Artan": sort = AdminBrandSortOption.ModelCountAsc; break;
                case "Model Sayısı Azalan": sort = AdminBrandSortOption.ModelCountDesc; break;
            }

            return new AdminBrandFilterCriteria
            {
                SearchText = (txtBrandSearch.Text ?? string.Empty).Trim(),
                IsActiveFilter = isActive,
                SortOption = sort
            };
        }

        private AdminModelFilterCriteria BuildPostgresModelFilter(int? forceBrandFilterId)
        {
            BrandFilterItem selBrand = cmbBrandFilter.SelectedItem as BrandFilterItem;
            int? brandId = forceBrandFilterId.HasValue
                ? forceBrandFilterId
                : (selBrand != null ? selBrand.BrandId : null);

            bool? isActive = null;
            if (cmbModelStatus.SelectedIndex == 1) isActive = true;
            else if (cmbModelStatus.SelectedIndex == 2) isActive = false;

            bool? isAvailable = null;
            if (cmbAvailability.SelectedIndex == 1) isAvailable = true;
            else if (cmbAvailability.SelectedIndex == 2) isAvailable = false;

            AdminModelSortOption sort = AdminModelSortOption.NameAsc;
            switch (cmbModelSort.SelectedItem as string)
            {
                case "Model Adı Z–A": sort = AdminModelSortOption.NameDesc; break;
                case "Marka Adı A–Z": sort = AdminModelSortOption.BrandNameAsc; break;
                case "En Yeni Eklenenler": sort = AdminModelSortOption.Newest; break;
                case "En Eski Eklenenler": sort = AdminModelSortOption.Oldest; break;
                case "İlan Sayısı Artan": sort = AdminModelSortOption.ListingCountAsc; break;
                case "İlan Sayısı Azalan": sort = AdminModelSortOption.ListingCountDesc; break;
            }

            return new AdminModelFilterCriteria
            {
                SearchText = (txtModelSearch.Text ?? string.Empty).Trim(),
                BrandId = brandId,
                IsActiveFilter = isActive,
                IsAvailableFilter = isAvailable,
                SortOption = sort
            };
        }

        private void RenderPostgresSnapshot(AdminCatalogSnapshotReadResult result, int? forceBrandFilterId)
        {
            AdminCatalogSummary s = result.Summary ?? new AdminCatalogSummary();
            _pgAllBrands = result.AllBrands ?? new List<VehicleBrandModel>();
            _pgBrands = result.Brands ?? new List<AdminBrandStatisticsItem>();
            _pgModels = result.Models ?? new List<AdminModelListItem>();

            lblTotalBrands.Text = s.TotalBrands.ToString("N0", TrCulture);
            lblActiveBrands.Text = s.ActiveBrands.ToString("N0", TrCulture);
            lblTotalModels.Text = s.TotalModels.ToString("N0", TrCulture);
            lblAvailableModels.Text = s.AvailableModels.ToString("N0", TrCulture);

            btnBrands.Text = string.Format(TrCulture, "Markalar ({0})", s.TotalBrands);
            btnModels.Text = string.Format(TrCulture, "Modeller ({0})", s.TotalModels);

            BrandFilterItem prevBrandSel = cmbBrandFilter.SelectedItem as BrandFilterItem;
            int? targetBrandId = forceBrandFilterId.HasValue
                ? forceBrandFilterId
                : (prevBrandSel != null ? prevBrandSel.BrandId : null);
            RebuildPostgresBrandFilterDropdown(targetBrandId);

            if (_isModelsTab)
            {
                RenderPostgresModels(s.TotalModels);
            }
            else
            {
                RenderPostgresBrands(s.TotalBrands);
            }
        }

        private void RebuildPostgresBrandFilterDropdown(int? selectedBrandId)
        {
            _isInitializing = true;
            try
            {
                cmbBrandFilter.Items.Clear();
                cmbBrandFilter.Items.Add(new BrandFilterItem { BrandId = null, Text = "Marka: Tümü" });

                for (int i = 0; i < _pgAllBrands.Count; i++)
                {
                    VehicleBrandModel b = _pgAllBrands[i];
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

        private void RenderPostgresBrands(long totalBrandCount)
        {
            lblResultCount.Text = string.Format(TrCulture, "{0} marka bulundu", _pgBrands.Count);
            dgvModels.Visible = false;

            if (_pgBrands.Count == 0)
            {
                dgvBrands.Rows.Clear();
                dgvBrands.Visible = false;
                pnlEmptyState.Visible = true;
                lblEmptyTitle.Text = totalBrandCount == 0
                    ? "Henüz marka kaydı bulunmuyor."
                    : "Arama kriterlerinize uygun kayıt bulunamadı.";
                btnEmptyAction.Text = totalBrandCount == 0 ? "+ Yeni Marka" : "Filtreleri Temizle";
                btnEmptyAction.Tag = totalBrandCount == 0 ? "create_brand" : "clear_brands";
                btnEmptyAction.Left = Math.Max(16, (pnlEmptyState.Width - btnEmptyAction.Width) / 2);
                return;
            }

            pnlEmptyState.Visible = false;
            dgvBrands.Visible = true;
            dgvBrands.Rows.Clear();

            for (int i = 0; i < _pgBrands.Count; i++)
            {
                AdminBrandStatisticsItem b = _pgBrands[i];
                int idx = dgvBrands.Rows.Add(
                    "#" + b.BrandId.ToString(TrCulture),
                    b.Name,
                    b.ModelCount.ToString("N0", TrCulture),
                    b.UsableModelCount.ToString("N0", TrCulture),
                    b.ListingCount.ToString("N0", TrCulture),
                    b.IsActive ? "Aktif" : "Pasif",
                    b.CreatedAt.ToLocalTime().ToString("dd.MM.yyyy", TrCulture));

                dgvBrands.Rows[idx].Tag = b.BrandId;
            }

            dgvBrands.ClearSelection();
        }

        private void RenderPostgresModels(long totalModelCount)
        {
            lblResultCount.Text = string.Format(TrCulture, "{0} model bulundu", _pgModels.Count);
            dgvBrands.Visible = false;

            BrandFilterItem selectedBrand = cmbBrandFilter.SelectedItem as BrandFilterItem;
            string search = (txtModelSearch.Text ?? string.Empty).Trim();

            if (_pgModels.Count == 0)
            {
                dgvModels.Rows.Clear();
                dgvModels.Visible = false;
                pnlEmptyState.Visible = true;

                if (totalModelCount == 0)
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

            for (int i = 0; i < _pgModels.Count; i++)
            {
                AdminModelListItem m = _pgModels[i];
                int idx = dgvModels.Rows.Add(
                    "#" + m.ModelId.ToString(TrCulture),
                    m.BrandName,
                    m.Name,
                    m.ListingCount.ToString("N0", TrCulture),
                    m.IsActive ? "Aktif" : "Pasif",
                    m.IsAvailable ? "Kullanılabilir" : "Kullanılamıyor",
                    m.CreatedAt.ToLocalTime().ToString("dd.MM.yyyy", TrCulture));

                dgvModels.Rows[idx].Tag = m.ModelId;
            }

            dgvModels.ClearSelection();
        }

        private AdminBrandStatisticsItem FindPgBrand(int brandId)
        {
            for (int i = 0; i < _pgBrands.Count; i++)
            {
                if (_pgBrands[i].BrandId == brandId) return _pgBrands[i];
            }
            return null;
        }

        private AdminModelListItem FindPgModel(int modelId)
        {
            for (int i = 0; i < _pgModels.Count; i++)
            {
                if (_pgModels[i].ModelId == modelId) return _pgModels[i];
            }
            return null;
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

        private async void TriggerPostgresRefreshAsync(int? forceBrandFilterId = null)
        {
            await RefreshPostgresAsync(forceBrandFilterId);
        }

        public void SwitchToBrandsTab()
        {
            _isModelsTab = false;
            UpdateTabState();
            TriggerPostgresRefreshAsync();
        }

        public void SwitchToModelsTab(int? filterBrandId = null)
        {
            _isModelsTab = true;
            UpdateTabState();
            TriggerPostgresRefreshAsync(filterBrandId);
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

        public void OpenBrandEditor(int? brandId)
        {
            if (_isModalOpen || _adminCatalogService == null || _sessionManager == null) return;
            _isModalOpen = true;
            bool saved = false;
            bool invalidated = false;
            try
            {
                using (BrandEditorForm form = new BrandEditorForm(_adminCatalogService, _sessionManager, brandId))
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

            if (invalidated) RaiseSessionInvalidated(null);
            else if (saved) TriggerPostgresRefreshAsync();
        }

        public void OpenModelEditor(int? modelId, int? preselectedBrandId)
        {
            if (_isModalOpen || _adminCatalogService == null || _sessionManager == null) return;
            _isModalOpen = true;
            bool saved = false;
            bool invalidated = false;
            try
            {
                using (VehicleModelEditorForm form = new VehicleModelEditorForm(_adminCatalogService, _sessionManager, modelId, preselectedBrandId))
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

            if (invalidated) RaiseSessionInvalidated(null);
            else if (saved) TriggerPostgresRefreshAsync();
        }

        private void BtnCreateBrand_Click(object sender, EventArgs e) { OpenBrandEditor(null); }
        private void BtnCreateModel_Click(object sender, EventArgs e)
        {
            BrandFilterItem sel = _isModelsTab ? (cmbBrandFilter.SelectedItem as BrandFilterItem) : null;
            OpenModelEditor(null, sel != null ? sel.BrandId : null);
        }
        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            TriggerPostgresRefreshAsync();
        }
        private void BtnBrands_Click(object sender, EventArgs e) { SwitchToBrandsTab(); }
        private void BtnModels_Click(object sender, EventArgs e) { SwitchToModelsTab(); }

        private void BrandFilter_Changed(object sender, EventArgs e)
        {
            if (_isInitializing) return;
            TriggerPostgresRefreshAsync();
        }
        private void ModelFilter_Changed(object sender, EventArgs e)
        {
            if (_isInitializing) return;
            TriggerPostgresRefreshAsync();
        }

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
            TriggerPostgresRefreshAsync();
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
            TriggerPostgresRefreshAsync();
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
            AdminBrandStatisticsItem bPg = FindPgBrand(brandId);
            if (bPg == null) return;
            _contextBrandId = brandId;
            miBrandAddModel.Enabled = bPg.IsActive;
            miBrandDeactivate.Visible = bPg.IsActive;
            miBrandActivate.Visible = !bPg.IsActive;
            cmsBrandActions.Show(dgvBrands, loc);
        }

        private void ShowModelMenu(int modelId, Point loc)
        {
            AdminModelListItem mPg = FindPgModel(modelId);
            if (mPg == null) return;
            _contextModelId = modelId;
            miModelDeactivate.Visible = mPg.IsActive;
            miModelActivate.Visible = !mPg.IsActive;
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

        private async void MiBrandDeactivate_Click(object sender, EventArgs e)
        {
            if (_isMutating) return;

            AdminBrandStatisticsItem bPg = FindPgBrand(_contextBrandId);
            if (bPg == null || _adminCatalogService == null) return;
            if (MessageBox.Show(FindForm(), string.Format(TrCulture, "'{0}' markasını pasifleştirmek istediğinizden emin misiniz?\n\nMevcut ilanlar silinmez ve görünürlüğü korunur; ancak yeni ilanlarda bu marka ve modelleri seçilemez.", bPg.Name), "Gaziden - Marka Pasifleştirme", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

            await ExecuteBrandMutationAsync(() => _adminCatalogService.SetBrandActiveAsync(_contextBrandId, false));
        }

        private async void MiBrandActivate_Click(object sender, EventArgs e)
        {
            if (_isMutating || _adminCatalogService == null) return;
            await ExecuteBrandMutationAsync(() => _adminCatalogService.SetBrandActiveAsync(_contextBrandId, true));
        }

        private async void MiBrandDelete_Click(object sender, EventArgs e)
        {
            if (_isMutating) return;

            AdminBrandStatisticsItem bPg = FindPgBrand(_contextBrandId);
            if (bPg == null || _adminCatalogService == null) return;
            if (MessageBox.Show(FindForm(), string.Format(TrCulture, "'{0}' (#{1}) markasını kalıcı olarak silmek istediğinizden emin misiniz?", bPg.Name, bPg.BrandId), "Gaziden - Marka Silme", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

            await ExecuteBrandMutationAsync(() => _adminCatalogService.DeleteBrandAsync(_contextBrandId));
        }

        private void MiModelEdit_Click(object sender, EventArgs e) { OpenModelEditor(_contextModelId, null); }

        private async void MiModelDeactivate_Click(object sender, EventArgs e)
        {
            if (_isMutating || _adminCatalogService == null) return;
            await ExecuteModelMutationAsync(() => _adminCatalogService.SetModelActiveAsync(_contextModelId, false));
        }

        private async void MiModelActivate_Click(object sender, EventArgs e)
        {
            if (_isMutating || _adminCatalogService == null) return;
            await ExecuteModelMutationAsync(() => _adminCatalogService.SetModelActiveAsync(_contextModelId, true));
        }

        private async void MiModelDelete_Click(object sender, EventArgs e)
        {
            if (_isMutating) return;

            AdminModelListItem mPg = FindPgModel(_contextModelId);
            if (mPg == null || _adminCatalogService == null) return;
            if (MessageBox.Show(FindForm(), string.Format(TrCulture, "'{0}' (#{1}) modelini kalıcı olarak silmek istediğinizden emin misiniz?", mPg.Name, mPg.ModelId), "Gaziden - Model Silme", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

            await ExecuteModelMutationAsync(() => _adminCatalogService.DeleteModelAsync(_contextModelId));
        }

        private async Task ExecuteBrandMutationAsync(Func<Task<AdminBrandMutationResult>> action)
        {
            _isMutating = true;
            UseWaitCursor = true;
            AdminBrandMutationResult result;
            try
            {
                result = await action();
            }
            finally
            {
                _isMutating = false;
                if (!IsDisposed) UseWaitCursor = false;
            }

            if (IsDisposed) return;

            if (result == null || result.SessionInvalidated)
            {
                RaiseSessionInvalidated(result != null ? result.ErrorMessage : null);
                return;
            }

            if (!result.IsSuccess)
            {
                MessageBox.Show(FindForm(), result.ErrorMessage ?? "Marka işlemi tamamlanamadı.", "Gaziden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (result.IsCommitOutcomeUncertain)
                {
                    await RefreshPostgresAsync();
                }
                return;
            }

            await RefreshPostgresAsync();
        }

        private async Task ExecuteModelMutationAsync(Func<Task<AdminModelMutationResult>> action)
        {
            _isMutating = true;
            UseWaitCursor = true;
            AdminModelMutationResult result;
            try
            {
                result = await action();
            }
            finally
            {
                _isMutating = false;
                if (!IsDisposed) UseWaitCursor = false;
            }

            if (IsDisposed) return;

            if (result == null || result.SessionInvalidated)
            {
                RaiseSessionInvalidated(result != null ? result.ErrorMessage : null);
                return;
            }

            if (!result.IsSuccess)
            {
                MessageBox.Show(FindForm(), result.ErrorMessage ?? "Model işlemi tamamlanamadı.", "Gaziden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (result.IsCommitOutcomeUncertain)
                {
                    await RefreshPostgresAsync();
                }
                return;
            }

            await RefreshPostgresAsync();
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
