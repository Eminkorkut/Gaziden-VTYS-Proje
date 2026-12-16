using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.Security;
using Gaziden_VTYS_Proje.Services;
using Gaziden_VTYS_Proje.UI.Theme;

namespace Gaziden_VTYS_Proje
{
    public partial class VehicleModelEditorForm : Form
    {
        private sealed class BrandComboItem
        {
            public int Id;
            public string Name;
            public override string ToString() { return Name; }
        }

        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        private readonly AdminCatalogService _adminCatalogService;
        private readonly SessionManager _sessionManager;
        private readonly int? _editingModelId;
        private readonly int? _preselectedBrandId;
        private CancellationTokenSource _cts;
        private bool _isSubmitting;

        public VehicleModelEntry SavedModel { get; private set; }
        public bool LoadedSuccessfully { get; private set; }
        public bool SessionInvalidated { get; private set; }

        public VehicleModelEditorForm()
        {
            InitializeComponent();
            ApplyTheme();
        }

        public VehicleModelEditorForm(
            AdminCatalogService adminCatalogService,
            SessionManager sessionManager,
            int? editingModelId = null,
            int? preselectedBrandId = null)
            : this()
        {
            if (adminCatalogService == null) throw new ArgumentNullException("adminCatalogService");
            if (sessionManager == null) throw new ArgumentNullException("sessionManager");

            _adminCatalogService = adminCatalogService;
            _sessionManager = sessionManager;
            _editingModelId = editingModelId;
            _preselectedBrandId = preselectedBrandId;
            LoadedSuccessfully = true;

            if (!_editingModelId.HasValue)
            {
                Text = "Gaziden - Yeni Model Ekle";
                lblTitle.Text = "Yeni Model Ekle";
                lblModelId.Text = "Model No: Sistem tarafından otomatik atanır";
                chkIsActive.Checked = true;
            }
            else
            {
                Text = string.Format(TrCulture, "Gaziden - Model Düzenle (#{0})", _editingModelId.Value);
                lblTitle.Text = "Model Düzenle";
                lblModelId.Text = string.Format(TrCulture, "Model No: #{0}", _editingModelId.Value);
                chkIsActive.Enabled = false;
            }

            Shown += VehicleModelEditorForm_Shown;
            FormClosing += VehicleModelEditorForm_FormClosing;
        }

        private void ApplyTheme()
        {
            BackColor = AppTheme.Surface;
            pnlHeader.BackColor = AppTheme.Primary;
            lblTitle.ForeColor = AppTheme.Dark;
            lblModelId.ForeColor = AppTheme.Dark;
            pnlFooter.BackColor = AppTheme.Background;
            lblValidation.ForeColor = AppTheme.Error;

            AppTheme.ApplyPrimaryButton(btnSave);
            btnCancel.BackColor = AppTheme.Surface;
            btnCancel.ForeColor = AppTheme.Dark;
            btnCancel.FlatAppearance.BorderColor = AppTheme.Border;
        }

        private async void VehicleModelEditorForm_Shown(object sender, EventArgs e)
        {
            if (_adminCatalogService == null)
            {
                return;
            }

            await LoadModelContextPostgresAsync();
        }

        private async Task LoadModelContextPostgresAsync()
        {
            CancelAndResetCts();
            CancellationTokenSource cts = _cts;
            btnSave.Enabled = false;
            UseWaitCursor = true;

            AdminModelEditContextReadResult result;
            try
            {
                result = await _adminCatalogService.GetModelEditContextAsync(_editingModelId, cts.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            finally
            {
                if (!IsDisposed) UseWaitCursor = false;
            }

            if (IsDisposed || !IsHandleCreated) return;

            if (result == null || result.SessionInvalidated)
            {
                SessionInvalidated = true;
                MessageBox.Show(this, result != null && !string.IsNullOrWhiteSpace(result.ErrorMessage) ? result.ErrorMessage : "Yönetici oturumunuz geçersiz hale geldi.", "Gaziden — Oturum", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            if (!result.IsSuccess)
            {
                LoadedSuccessfully = false;
                MessageBox.Show(this, result.ErrorMessage ?? "Model bilgileri yüklenemedi.", "Gaziden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            cmbBrand.Items.Clear();
            if (result.AvailableBrands != null)
            {
                for (int i = 0; i < result.AvailableBrands.Count; i++)
                {
                    VehicleBrandModel b = result.AvailableBrands[i];
                    string label = b.IsActive ? b.Name : (b.Name + " (Pasif)");
                    cmbBrand.Items.Add(new BrandComboItem { Id = b.Id, Name = label });
                }
            }

            VehicleModelEntry existing = result.Model;
            int targetBrandId = existing != null
                ? existing.BrandId
                : (_preselectedBrandId.HasValue ? _preselectedBrandId.Value : 0);

            if (targetBrandId > 0)
            {
                for (int i = 0; i < cmbBrand.Items.Count; i++)
                {
                    if (((BrandComboItem)cmbBrand.Items[i]).Id == targetBrandId)
                    {
                        cmbBrand.SelectedIndex = i;
                        break;
                    }
                }
            }
            else if (cmbBrand.Items.Count > 0)
            {
                cmbBrand.SelectedIndex = 0;
            }

            if (existing != null)
            {
                txtModelName.Text = existing.Name ?? string.Empty;
                chkIsActive.Checked = existing.IsActive;
                chkIsActive.Enabled = false;
                // Mevcut taşıt/ilan kayıtlarında kullanılan modelin markası değiştirilemez
                cmbBrand.Enabled = result.VehicleUsageCount == 0;
            }

            btnSave.Enabled = cmbBrand.Items.Count > 0;
            if (cmbBrand.Items.Count == 0)
            {
                lblValidation.Text = "Model eklemek için en az bir aktif marka bulunmalıdır.";
            }
        }

        private async Task<bool> SubmitSavePostgresAsync()
        {
            if (_isSubmitting) return false;
            lblValidation.Text = string.Empty;

            BrandComboItem selectedBrand = cmbBrand.SelectedItem as BrandComboItem;
            if (selectedBrand == null)
            {
                lblValidation.Text = "Lütfen geçerli bir marka seçin.";
                return false;
            }

            string nameError = AdminCatalogService.ValidateCatalogName(txtModelName.Text, "Model");
            if (nameError != null)
            {
                lblValidation.Text = nameError;
                txtModelName.Focus();
                return false;
            }

            _isSubmitting = true;
            btnSave.Enabled = false;
            btnCancel.Enabled = false;
            UseWaitCursor = true;

            CancelAndResetCts();
            CancellationTokenSource cts = _cts;
            AdminModelMutationResult result;
            try
            {
                result = _editingModelId.HasValue
                    ? await _adminCatalogService.UpdateModelAsync(_editingModelId.Value, selectedBrand.Id, txtModelName.Text, cts.Token)
                    : await _adminCatalogService.CreateModelAsync(selectedBrand.Id, txtModelName.Text, chkIsActive.Checked, cts.Token);
            }
            catch (OperationCanceledException)
            {
                return false;
            }
            finally
            {
                _isSubmitting = false;
                if (!IsDisposed)
                {
                    UseWaitCursor = false;
                    btnSave.Enabled = true;
                    btnCancel.Enabled = true;
                }
            }

            if (IsDisposed) return false;

            if (result == null || result.SessionInvalidated)
            {
                SessionInvalidated = true;
                MessageBox.Show(this, result != null && !string.IsNullOrWhiteSpace(result.ErrorMessage) ? result.ErrorMessage : "Yönetici oturumunuz geçersiz hale geldi.", "Gaziden — Oturum", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                Close();
                return false;
            }

            if (!result.IsSuccess)
            {
                lblValidation.Text = result.ErrorMessage ?? "Model kaydedilemedi.";
                return false;
            }

            SavedModel = result.Model;
            DialogResult = DialogResult.OK;
            Close();
            return true;
        }

        private void CancelAndResetCts()
        {
            if (_cts != null)
            {
                try { _cts.Cancel(); } catch (ObjectDisposedException) { }
                _cts.Dispose();
            }
            _cts = new CancellationTokenSource();
        }

        private void VehicleModelEditorForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_cts != null)
            {
                try { _cts.Cancel(); } catch (ObjectDisposedException) { }
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            if (_cts != null)
            {
                _cts.Dispose();
                _cts = null;
            }
        }

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            await SubmitSavePostgresAsync();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
