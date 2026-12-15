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
    public partial class EditUserForm : Form
    {
        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        private readonly InMemoryUserStore _userStore;
        private readonly SessionContext _actingSession;
        private readonly AdminUserService _adminUserService;
        private readonly SessionManager _sessionManager;
        private readonly bool _isPostgresMode;
        private readonly int _targetUserId;

        private CancellationTokenSource _cts;
        private bool _isSaving;

        public bool LoadedSuccessfully { get; private set; }
        public bool WasSaved { get; private set; }
        public bool SessionInvalidated { get; private set; }

        public EditUserForm()
            : this((InMemoryUserStore)null, null, 0)
        {
        }

        public EditUserForm(InMemoryUserStore userStore, SessionContext actingSession, int targetUserId)
        {
            _userStore = userStore;
            _actingSession = actingSession;
            _targetUserId = targetUserId;
            _isPostgresMode = false;

            InitializeComponent();
            ApplyTheme();
            LoadUserDraft();
        }

        public EditUserForm(AdminUserService adminUserService, SessionManager sessionManager, int targetUserId)
        {
            if (adminUserService == null) throw new ArgumentNullException("adminUserService");
            if (sessionManager == null) throw new ArgumentNullException("sessionManager");

            _adminUserService = adminUserService;
            _sessionManager = sessionManager;
            _targetUserId = targetUserId;
            _isPostgresMode = true;

            InitializeComponent();
            ApplyTheme();
            btnSave.Enabled = false;
            lblValidation.Text = string.Empty;
            Shown += EditUserForm_Shown;
            FormClosing += EditUserForm_FormClosing;
        }

        private async void EditUserForm_Shown(object sender, EventArgs e)
        {
            if (!_isPostgresMode)
            {
                return;
            }

            await LoadPostgresUserAsync();
        }

        private async Task LoadPostgresUserAsync()
        {
            SessionContext activeSession = _sessionManager != null ? _sessionManager.CurrentSession : null;
            _cts = new CancellationTokenSource();
            UseWaitCursor = true;

            AdminUserDetailReadResult result = null;
            try
            {
                result = await _adminUserService.GetUserDetailAsync(_targetUserId, _cts.Token);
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

            if (result == null || result.SessionInvalidated ||
                _sessionManager == null || !_sessionManager.IsSessionActive(activeSession))
            {
                SessionInvalidated = true;
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            if (!result.IsSuccess || result.Detail == null || result.Detail.User == null)
            {
                MessageBox.Show(
                    this,
                    string.IsNullOrWhiteSpace(result.ErrorMessage) ? "Kullanıcı bilgisi yüklenemedi." : result.ErrorMessage,
                    "Gaziden",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            AdminUserListItemModel u = result.Detail.User;
            txtUserId.Text = "#" + u.UserId.ToString(TrCulture);
            txtCreatedAt.Text = u.CreatedAt.ToLocalTime().ToString("dd.MM.yyyy", TrCulture);
            txtFirstName.Text = u.FirstName ?? string.Empty;
            txtLastName.Text = u.LastName ?? string.Empty;
            txtEmail.Text = u.Email ?? string.Empty;
            txtPhone.Text = u.Phone ?? string.Empty;
            LoadedSuccessfully = true;
            btnSave.Enabled = true;
        }

        private void ApplyTheme()
        {
            BackColor = AppTheme.Surface;
            pnlHeader.BackColor = AppTheme.Primary;
            lblTitle.ForeColor = AppTheme.Dark;
            lblDescription.ForeColor = AppTheme.Dark;
            pnlCard.BackColor = AppTheme.Surface;
            pnlFooter.BackColor = AppTheme.Background;

            txtUserId.BackColor = AppTheme.Background;
            txtCreatedAt.BackColor = AppTheme.Background;
            lblRoleNote.ForeColor = AppTheme.TextSecondary;
            lblValidation.ForeColor = AppTheme.Error;

            AppTheme.ApplyPrimaryButton(btnSave);
            btnCancel.BackColor = AppTheme.Surface;
            btnCancel.ForeColor = AppTheme.Dark;
            btnCancel.FlatAppearance.BorderColor = AppTheme.Border;
        }

        private void LoadUserDraft()
        {
            if (_userStore == null || _targetUserId <= 0)
            {
                LoadedSuccessfully = false;
                return;
            }

            UserPreviewModel user = _userStore.GetById(_targetUserId);
            if (user == null)
            {
                LoadedSuccessfully = false;
                return;
            }

            txtUserId.Text = "#" + user.Id.ToString(TrCulture);
            txtCreatedAt.Text = user.CreatedAt.ToString("dd.MM.yyyy", TrCulture);
            txtFirstName.Text = user.FirstName ?? string.Empty;
            txtLastName.Text = user.LastName ?? string.Empty;
            txtEmail.Text = user.Email ?? string.Empty;
            txtPhone.Text = user.Phone ?? string.Empty;
            LoadedSuccessfully = true;
        }

        public bool SubmitSave()
        {
            lblValidation.Text = string.Empty;

            if (_userStore == null || _actingSession == null || !LoadedSuccessfully)
            {
                lblValidation.Text = "Kullanıcı bilgisi yüklenemedi.";
                return false;
            }

            string errorMessage;
            bool ok = _userStore.UpdateUserByAdmin(
                _actingSession,
                _targetUserId,
                txtFirstName.Text,
                txtLastName.Text,
                txtEmail.Text,
                txtPhone.Text,
                out errorMessage);

            if (!ok)
            {
                lblValidation.Text = errorMessage ?? "Kullanıcı bilgileri güncellenemedi.";
                return false;
            }

            WasSaved = true;
            DialogResult = DialogResult.OK;
            return true;
        }

        private async Task SubmitPostgresSaveAsync()
        {
            if (_isSaving || !LoadedSuccessfully || _adminUserService == null)
            {
                return;
            }

            lblValidation.Text = string.Empty;

            AdminUpdateUserRequest req = new AdminUpdateUserRequest
            {
                TargetUserId = _targetUserId,
                FirstName = txtFirstName.Text,
                LastName = txtLastName.Text,
                Email = txtEmail.Text,
                Phone = txtPhone.Text
            };

            string f, l, em, ph;
            string clientError = req.ValidateAndNormalize(out f, out l, out em, out ph);
            if (clientError != null)
            {
                lblValidation.Text = clientError;
                return;
            }

            SessionContext activeSession = _sessionManager != null ? _sessionManager.CurrentSession : null;
            _isSaving = true;
            btnSave.Enabled = false;
            btnCancel.Enabled = false;
            UseWaitCursor = true;

            _cts = new CancellationTokenSource();
            AdminUserMutationResult result = null;
            try
            {
                result = await _adminUserService.UpdateUserAsync(req, _cts.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            finally
            {
                _isSaving = false;
                if (!IsDisposed)
                {
                    btnSave.Enabled = true;
                    btnCancel.Enabled = true;
                    UseWaitCursor = false;
                }
            }

            if (IsDisposed || !IsHandleCreated) return;

            if (result == null || result.SessionInvalidated ||
                _sessionManager == null || !_sessionManager.IsSessionActive(activeSession))
            {
                SessionInvalidated = true;
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            if (!result.IsSuccess)
            {
                lblValidation.Text = string.IsNullOrWhiteSpace(result.ErrorMessage)
                    ? "Kullanıcı bilgileri güncellenemedi."
                    : result.ErrorMessage;
                return;
            }

            WasSaved = true;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void EditUserForm_FormClosing(object sender, FormClosingEventArgs e)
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
                await SubmitPostgresSaveAsync();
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
