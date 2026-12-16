using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.Data.Mock;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.Security;
using Gaziden_VTYS_Proje.Services;
using Gaziden_VTYS_Proje.UI.Theme;

namespace Gaziden_VTYS_Proje
{
    public partial class BrandEditorForm : Form
    {
        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        private readonly InMemoryVehicleCatalogStore _catalogStore;
        private readonly InMemoryUserStore _userStore;
        private readonly SessionContext _actingSession;
        private readonly AdminCatalogService _adminCatalogService;
        private readonly SessionManager _sessionManager;
        private readonly bool _isPostgresMode;
        private readonly int? _editingBrandId;
        private CancellationTokenSource _cts;
        private bool _isSubmitting;

        public VehicleBrandModel SavedBrand { get; private set; }
        public bool LoadedSuccessfully { get; private set; }
        public bool SessionInvalidated { get; private set; }

        public BrandEditorForm()
            : this((InMemoryVehicleCatalogStore)null, null, null, null)
        {
        }

        public BrandEditorForm(
            AdminCatalogService adminCatalogService,
            SessionManager sessionManager,
            int? editingBrandId = null)
        {
            if (adminCatalogService == null) throw new ArgumentNullException("adminCatalogService");
            if (sessionManager == null) throw new ArgumentNullException("sessionManager");

            _adminCatalogService = adminCatalogService;
            _sessionManager = sessionManager;
            _isPostgresMode = true;
            _editingBrandId = editingBrandId;
            LoadedSuccessfully = true;

            InitializeComponent();
            ApplyTheme();

            if (!_editingBrandId.HasValue)
            {
                Text = "Gaziden - Yeni Marka Ekle";
                lblTitle.Text = "Yeni Marka Ekle";
                lblBrandId.Text = "Marka No: Sistem tarafından otomatik atanır";
                chkIsActive.Checked = true;
                chkIsActive.Visible = true;
            }
            else
            {
                Text = string.Format(TrCulture, "Gaziden - Marka Düzenle (#{0})", _editingBrandId.Value);
                lblTitle.Text = "Marka Düzenle";
                lblBrandId.Text = string.Format(TrCulture, "Marka No: #{0}", _editingBrandId.Value);
                chkIsActive.Enabled = false;
                Shown += BrandEditorForm_Shown;
            }

            FormClosing += BrandEditorForm_FormClosing;
        }

        public BrandEditorForm(
            InMemoryVehicleCatalogStore catalogStore,
            InMemoryUserStore userStore,
            SessionContext actingSession,
            int? editingBrandId = null)
        {
            _catalogStore = catalogStore;
            _userStore = userStore;
            _actingSession = actingSession;
            _editingBrandId = editingBrandId;

            InitializeComponent();
            ApplyTheme();
            InitializeFormState();
        }

        private void ApplyTheme()
        {
            BackColor = AppTheme.Surface;
            pnlHeader.BackColor = AppTheme.Primary;
            lblTitle.ForeColor = AppTheme.Dark;
            lblBrandId.ForeColor = AppTheme.Dark;
            pnlFooter.BackColor = AppTheme.Background;
            lblValidation.ForeColor = AppTheme.Error;

            AppTheme.ApplyPrimaryButton(btnSave);
            btnCancel.BackColor = AppTheme.Surface;
            btnCancel.ForeColor = AppTheme.Dark;
            btnCancel.FlatAppearance.BorderColor = AppTheme.Border;
        }

        private void InitializeFormState()
        {
            if (!_editingBrandId.HasValue)
            {
                Text = "Gaziden - Yeni Marka Ekle";
                lblTitle.Text = "Yeni Marka Ekle";
                lblBrandId.Text = "Marka No: Sistem tarafından otomatik atanır";
                chkIsActive.Checked = true;
                chkIsActive.Visible = true;
                LoadedSuccessfully = true;
                return;
            }

            if (_catalogStore == null)
            {
                LoadedSuccessfully = false;
                return;
            }

            VehicleBrandModel existing = _catalogStore.GetBrandById(_editingBrandId.Value);
            if (existing == null)
            {
                LoadedSuccessfully = false;
                return;
            }

            Text = string.Format(TrCulture, "Gaziden - Marka Düzenle (#{0})", existing.Id);
            lblTitle.Text = "Marka Düzenle";
            lblBrandId.Text = string.Format(TrCulture, "Marka No: #{0}", existing.Id);
            txtBrandName.Text = existing.Name ?? string.Empty;
            chkIsActive.Checked = existing.IsActive;
            chkIsActive.Enabled = false;
            LoadedSuccessfully = true;
        }

        public bool SubmitSave()
        {
            lblValidation.Text = string.Empty;

            if (_catalogStore == null || _actingSession == null)
            {
                lblValidation.Text = "Katalog veri sağlayıcısı başlatılmadı.";
                return false;
            }

            string err;
            if (!_editingBrandId.HasValue)
            {
                VehicleBrandModel created;
                if (!_catalogStore.CreateBrand(_actingSession, _userStore, txtBrandName.Text, chkIsActive.Checked, out created, out err))
                {
                    lblValidation.Text = err ?? "Marka oluşturulamadı.";
                    return false;
                }

                SavedBrand = created;
                DialogResult = DialogResult.OK;
                return true;
            }

            if (!_catalogStore.UpdateBrand(_actingSession, _userStore, _editingBrandId.Value, txtBrandName.Text, out err))
            {
                lblValidation.Text = err ?? "Marka güncellenemedi.";
                return false;
            }

            SavedBrand = _catalogStore.GetBrandById(_editingBrandId.Value);
            DialogResult = DialogResult.OK;
            return true;
        }

        private async void BrandEditorForm_Shown(object sender, EventArgs e)
        {
            if (!_isPostgresMode || !_editingBrandId.HasValue)
            {
                return;
            }

            await LoadBrandPostgresAsync();
        }

        private async Task LoadBrandPostgresAsync()
        {
            CancelAndResetCts();
            CancellationTokenSource cts = _cts;
            btnSave.Enabled = false;
            UseWaitCursor = true;

            AdminBrandReadResult result;
            try
            {
                result = await _adminCatalogService.GetBrandByIdAsync(_editingBrandId.Value, cts.Token);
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

            if (!result.IsSuccess || result.Brand == null)
            {
                LoadedSuccessfully = false;
                MessageBox.Show(this, result.ErrorMessage ?? "Marka kaydı bulunamadı.", "Gaziden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            txtBrandName.Text = result.Brand.Name ?? string.Empty;
            chkIsActive.Checked = result.Brand.IsActive;
            chkIsActive.Enabled = false;
            btnSave.Enabled = true;
        }

        private async Task<bool> SubmitSavePostgresAsync()
        {
            if (_isSubmitting) return false;
            lblValidation.Text = string.Empty;

            string nameError = AdminCatalogService.ValidateCatalogName(txtBrandName.Text, "Marka");
            if (nameError != null)
            {
                lblValidation.Text = nameError;
                txtBrandName.Focus();
                return false;
            }

            _isSubmitting = true;
            btnSave.Enabled = false;
            btnCancel.Enabled = false;
            UseWaitCursor = true;

            CancelAndResetCts();
            CancellationTokenSource cts = _cts;
            AdminBrandMutationResult result;
            try
            {
                result = _editingBrandId.HasValue
                    ? await _adminCatalogService.UpdateBrandNameAsync(_editingBrandId.Value, txtBrandName.Text, cts.Token)
                    : await _adminCatalogService.CreateBrandAsync(txtBrandName.Text, chkIsActive.Checked, cts.Token);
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
                lblValidation.Text = result.ErrorMessage ?? "Marka kaydedilemedi.";
                return false;
            }

            SavedBrand = result.Brand;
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

        private void BrandEditorForm_FormClosing(object sender, FormClosingEventArgs e)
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
            if (_isPostgresMode)
            {
                await SubmitSavePostgresAsync();
                return;
            }

            if (SubmitSave())
            {
                Close();
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
