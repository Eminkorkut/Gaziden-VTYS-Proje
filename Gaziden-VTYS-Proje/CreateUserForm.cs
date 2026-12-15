using System;
using System.Drawing;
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
    public partial class CreateUserForm : Form
    {
        private readonly InMemoryUserStore _userStore;
        private readonly SessionContext _actingSession;
        private readonly AdminUserService _adminUserService;
        private readonly SessionManager _sessionManager;
        private readonly bool _isPostgresMode;

        private TextBox _txtPassword;
        private TextBox _txtConfirmPassword;
        private CheckBox _chkShowPassword;
        private CancellationTokenSource _submitCts;
        private bool _isSubmitting;

        public UserPreviewModel CreatedUser { get; private set; }
        public int CreatedUserId { get; private set; }
        public bool SessionInvalidated { get; private set; }

        public CreateUserForm()
            : this((InMemoryUserStore)null, null)
        {
        }

        public CreateUserForm(InMemoryUserStore userStore, SessionContext actingSession)
        {
            _userStore = userStore;
            _actingSession = actingSession;
            _isPostgresMode = false;

            InitializeComponent();
            ApplyTheme();
            PopulateSelectors();
        }

        public CreateUserForm(AdminUserService adminUserService, SessionManager sessionManager)
        {
            if (adminUserService == null) throw new ArgumentNullException("adminUserService");
            if (sessionManager == null) throw new ArgumentNullException("sessionManager");

            _adminUserService = adminUserService;
            _sessionManager = sessionManager;
            _isPostgresMode = true;

            InitializeComponent();
            ApplyTheme();
            PopulateSelectors();
            ConfigurePostgresPasswordFields();
            FormClosing += CreateUserForm_FormClosing;
        }

        private void ConfigurePostgresPasswordFields()
        {
            lblDescription.Text = "Veri tabanına yeni bir kullanıcı hesabı ve başlangıç parolası ekleyin.";
            lblPreviewNotice.Visible = false;

            Label lblPwd = new Label();
            lblPwd.AutoSize = true;
            lblPwd.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblPwd.ForeColor = AppTheme.TextPrimary;
            lblPwd.Location = new Point(24, 274);
            lblPwd.Text = "Başlangıç Şifresi *";

            _txtPassword = new TextBox();
            _txtPassword.BorderStyle = BorderStyle.FixedSingle;
            _txtPassword.Font = new Font("Segoe UI", 10F);
            _txtPassword.Location = new Point(24, 296);
            _txtPassword.MaxLength = 128;
            _txtPassword.Size = new Size(228, 25);
            _txtPassword.UseSystemPasswordChar = true;
            _txtPassword.TabIndex = 6;

            Label lblConfirm = new Label();
            lblConfirm.AutoSize = true;
            lblConfirm.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblConfirm.ForeColor = AppTheme.TextPrimary;
            lblConfirm.Location = new Point(268, 274);
            lblConfirm.Text = "Şifre Tekrar *";

            _txtConfirmPassword = new TextBox();
            _txtConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
            _txtConfirmPassword.Font = new Font("Segoe UI", 10F);
            _txtConfirmPassword.Location = new Point(268, 296);
            _txtConfirmPassword.MaxLength = 128;
            _txtConfirmPassword.Size = new Size(230, 25);
            _txtConfirmPassword.UseSystemPasswordChar = true;
            _txtConfirmPassword.TabIndex = 7;

            _chkShowPassword = new CheckBox();
            _chkShowPassword.AutoSize = true;
            _chkShowPassword.Font = new Font("Segoe UI", 8.75F);
            _chkShowPassword.ForeColor = AppTheme.TextSecondary;
            _chkShowPassword.Location = new Point(24, 328);
            _chkShowPassword.Text = "Şifreleri göster";
            _chkShowPassword.TabIndex = 8;
            _chkShowPassword.CheckedChanged += (s, e) =>
            {
                bool mask = !_chkShowPassword.Checked;
                _txtPassword.UseSystemPasswordChar = mask;
                _txtConfirmPassword.UseSystemPasswordChar = mask;
            };

            pnlCard.Controls.Add(lblPwd);
            pnlCard.Controls.Add(_txtPassword);
            pnlCard.Controls.Add(lblConfirm);
            pnlCard.Controls.Add(_txtConfirmPassword);
            pnlCard.Controls.Add(_chkShowPassword);

            lblValidation.Location = new Point(24, 356);
            ClientSize = new Size(ClientSize.Width, ClientSize.Height + 82);
        }

        private void ApplyTheme()
        {
            BackColor = AppTheme.Surface;
            pnlHeader.BackColor = AppTheme.Primary;
            lblTitle.ForeColor = AppTheme.Dark;
            lblDescription.ForeColor = AppTheme.Dark;
            pnlCard.BackColor = AppTheme.Surface;
            pnlFooter.BackColor = AppTheme.Background;

            lblValidation.ForeColor = AppTheme.Error;
            lblPreviewNotice.ForeColor = AppTheme.TextSecondary;
            AppTheme.ApplyPrimaryButton(btnSave);
            btnCancel.BackColor = AppTheme.Surface;
            btnCancel.ForeColor = AppTheme.Dark;
            btnCancel.FlatAppearance.BorderColor = AppTheme.Border;
        }

        private void PopulateSelectors()
        {
            cmbRole.Items.Clear();
            cmbRole.Items.Add("Standart Kullanıcı");
            cmbRole.Items.Add("Yönetici");
            cmbRole.SelectedIndex = 0;

            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Aktif");
            cmbStatus.Items.Add("Pasif");
            cmbStatus.SelectedIndex = 0;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            BrandVisualHelper.ApplyPlaceholder(txtFirstName, "Örn. Ahmet");
            BrandVisualHelper.ApplyPlaceholder(txtLastName, "Örn. Yılmaz");
            BrandVisualHelper.ApplyPlaceholder(txtEmail, "ornek@example.com");
            BrandVisualHelper.ApplyPlaceholder(txtPhone, "05XX XXX XX XX");
        }

        public bool SubmitCreate(bool skipAdminConfirmation = false)
        {
            lblValidation.Text = string.Empty;

            if (_userStore == null || _actingSession == null)
            {
                lblValidation.Text = "Kullanıcı veri sağlayıcısı başlatılmadı.";
                return false;
            }

            UserRole selectedRole = cmbRole.SelectedIndex == 1 ? UserRole.Admin : UserRole.User;
            UserStatus selectedStatus = cmbStatus.SelectedIndex == 1 ? UserStatus.Inactive : UserStatus.Active;

            if (selectedRole == UserRole.Admin && !skipAdminConfirmation)
            {
                DialogResult confirm = MessageBox.Show(
                    "Yeni kullanıcıyı Yönetici (Admin) rolüyle oluşturmak üzeresiniz. Devam etmek istiyor musunuz?",
                    "Gaziden - Yönetici Rolü Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (confirm != DialogResult.Yes)
                {
                    return false;
                }
            }

            UserPreviewModel created;
            string errorMessage;
            bool ok = _userStore.CreateUser(
                _actingSession,
                txtFirstName.Text,
                txtLastName.Text,
                txtEmail.Text,
                txtPhone.Text,
                selectedRole,
                selectedStatus,
                out created,
                out errorMessage);

            if (!ok)
            {
                lblValidation.Text = errorMessage ?? "Kullanıcı oluşturulamadı.";
                return false;
            }

            CreatedUser = created;
            DialogResult = DialogResult.OK;
            return true;
        }

        private async Task SubmitPostgresCreateAsync()
        {
            if (_isSubmitting || _adminUserService == null)
            {
                return;
            }

            lblValidation.Text = string.Empty;

            UserRole selectedRole = cmbRole.SelectedIndex == 1 ? UserRole.Admin : UserRole.User;
            UserStatus selectedStatus = cmbStatus.SelectedIndex == 1 ? UserStatus.Inactive : UserStatus.Active;

            AdminCreateUserRequest req = new AdminCreateUserRequest
            {
                FirstName = txtFirstName.Text,
                LastName = txtLastName.Text,
                Email = txtEmail.Text,
                Phone = txtPhone.Text,
                Role = selectedRole,
                Status = selectedStatus,
                Password = _txtPassword != null ? _txtPassword.Text : string.Empty,
                ConfirmPassword = _txtConfirmPassword != null ? _txtConfirmPassword.Text : string.Empty
            };

            string f, l, em, ph;
            string clientError = req.ValidateAndNormalize(out f, out l, out em, out ph);
            if (clientError != null)
            {
                lblValidation.Text = clientError;
                return;
            }

            if (selectedRole == UserRole.Admin)
            {
                DialogResult confirm = MessageBox.Show(
                    this,
                    "Yeni kullanıcıyı Yönetici (Admin) rolüyle oluşturmak üzeresiniz. Devam etmek istiyor musunuz?",
                    "Gaziden - Yönetici Rolü Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (confirm != DialogResult.Yes)
                {
                    return;
                }
            }

            SessionContext activeSession = _sessionManager != null ? _sessionManager.CurrentSession : null;
            _isSubmitting = true;
            btnSave.Enabled = false;
            btnCancel.Enabled = false;
            UseWaitCursor = true;

            _submitCts = new CancellationTokenSource();
            AdminUserMutationResult result = null;
            try
            {
                result = await _adminUserService.CreateUserAsync(req, _submitCts.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            finally
            {
                _isSubmitting = false;
                if (!IsDisposed)
                {
                    btnSave.Enabled = true;
                    btnCancel.Enabled = true;
                    UseWaitCursor = false;
                    if (_txtPassword != null) _txtPassword.Clear();
                    if (_txtConfirmPassword != null) _txtConfirmPassword.Clear();
                }
            }

            if (IsDisposed || !IsHandleCreated)
            {
                return;
            }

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
                    ? "Kullanıcı oluşturulamadı."
                    : result.ErrorMessage;
                return;
            }

            CreatedUserId = result.AffectedUserId;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void CreateUserForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_submitCts != null)
            {
                try { _submitCts.Cancel(); } catch (ObjectDisposedException) { }
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            if (_submitCts != null)
            {
                _submitCts.Dispose();
                _submitCts = null;
            }
        }

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            if (_isPostgresMode)
            {
                await SubmitPostgresCreateAsync();
                return;
            }

            if (SubmitCreate(false))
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
