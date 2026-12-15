using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.Helpers;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.Models.Auth;
using Gaziden_VTYS_Proje.Services;
using Gaziden_VTYS_Proje.UI.Theme;

namespace Gaziden_VTYS_Proje
{
    public partial class LoginForm : Form
    {
        private readonly AppServiceContainer _serviceContainer;

        private bool _emailFocused;
        private bool _passwordFocused;
        private bool _emailHasError;
        private bool _passwordHasError;
        private bool _isRegisterOpen;
        private bool _isSubmitting;

        public LoginForm()
            : this(null)
        {
        }

        public LoginForm(AppServiceContainer serviceContainer)
        {
            _serviceContainer = serviceContainer;

            InitializeComponent();
            ApplyTheme();

            BrandVisualHelper.EnableDoubleBuffering(pnlBrand);
            BrandVisualHelper.EnableDoubleBuffering(pnlIllustration);
            BrandVisualHelper.EnableDoubleBuffering(pnlCard);
            BrandVisualHelper.EnableDoubleBuffering(pnlEmailInput);
            BrandVisualHelper.EnableDoubleBuffering(pnlPasswordInput);

            Shown += LoginForm_Shown;
        }

        private void ApplyTheme()
        {
            BackColor = AppTheme.Background;
            pnlBrand.BackColor = AppTheme.Dark;
            pnlBrandAccent.BackColor = AppTheme.Primary;
            lblBrand.ForeColor = AppTheme.Primary;
            lblBrandSubtitle.ForeColor = AppTheme.BrandSubtitle;
            lblSlogan.ForeColor = AppTheme.BrandSlogan;
            lblBrandFooter.ForeColor = AppTheme.BrandFooter;

            pnlLogin.BackColor = AppTheme.Background;
            pnlCard.BackColor = AppTheme.Surface;
            lblWelcome.ForeColor = AppTheme.TextPrimary;
            lblDescription.ForeColor = AppTheme.TextSecondary;
            lblEmail.ForeColor = AppTheme.TextPrimary;
            lblPassword.ForeColor = AppTheme.TextPrimary;

            pnlEmailInput.BackColor = AppTheme.Surface;
            txtEmail.BackColor = AppTheme.Surface;
            txtEmail.ForeColor = AppTheme.TextPrimary;

            pnlPasswordInput.BackColor = AppTheme.Surface;
            txtPassword.BackColor = AppTheme.Surface;
            txtPassword.ForeColor = AppTheme.TextPrimary;

            chkShowPassword.ForeColor = AppTheme.TextSecondary;
            lblValidation.ForeColor = AppTheme.Error;
            pnlDivider.BackColor = AppTheme.Divider;
            lblRegisterPrompt.ForeColor = AppTheme.TextSecondary;

            lnkRegister.LinkColor = AppTheme.Dark;
            lnkRegister.ActiveLinkColor = AppTheme.TextPrimary;
            lnkRegister.VisitedLinkColor = AppTheme.Dark;

            AppTheme.ApplyPrimaryButton(btnLogin);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            BrandVisualHelper.ApplyPlaceholder(txtEmail, "ornek@eposta.com");
            BrandVisualHelper.ApplyPlaceholder(txtPassword, "Şifrenizi girin");
        }

        private void LoginForm_Shown(object sender, EventArgs e)
        {
            txtEmail.Focus();
        }

        private void ChkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private async void BtnLogin_Click(object sender, EventArgs e)
        {
            await ValidateAndSubmitAsync();
        }

        private void LnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenRegisterForm();
        }

        private void PnlEmailInput_Click(object sender, EventArgs e)
        {
            txtEmail.Focus();
        }

        private void PnlPasswordInput_Click(object sender, EventArgs e)
        {
            txtPassword.Focus();
        }

        private void TxtEmail_Enter(object sender, EventArgs e)
        {
            _emailFocused = true;
            pnlEmailInput.Invalidate();
        }

        private void TxtEmail_Leave(object sender, EventArgs e)
        {
            _emailFocused = false;
            pnlEmailInput.Invalidate();
        }

        private void TxtPassword_Enter(object sender, EventArgs e)
        {
            _passwordFocused = true;
            pnlPasswordInput.Invalidate();
        }

        private void TxtPassword_Leave(object sender, EventArgs e)
        {
            _passwordFocused = false;
            pnlPasswordInput.Invalidate();
        }

        private void TxtEmail_TextChanged(object sender, EventArgs e)
        {
            if (_emailHasError || !string.IsNullOrEmpty(lblValidation.Text))
            {
                _emailHasError = false;
                pnlEmailInput.Invalidate();
                ClearValidationMessage();
            }
        }

        private void TxtPassword_TextChanged(object sender, EventArgs e)
        {
            if (_passwordHasError || !string.IsNullOrEmpty(lblValidation.Text))
            {
                _passwordHasError = false;
                pnlPasswordInput.Invalidate();
                ClearValidationMessage();
            }
        }

        private async Task ValidateAndSubmitAsync()
        {
            if (_isSubmitting)
            {
                return;
            }

            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            _emailHasError = false;
            _passwordHasError = false;

            if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(password))
            {
                _emailHasError = true;
                _passwordHasError = true;
                RefreshInputBorders();
                ShowValidationMessage("Lütfen e-posta adresinizi ve şifrenizi girin.", isError: true);
                txtEmail.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                _emailHasError = true;
                RefreshInputBorders();
                ShowValidationMessage("Lütfen e-posta adresinizi girin.", isError: true);
                txtEmail.Focus();
                return;
            }

            if (!UserValidationHelper.IsValidEmail(email))
            {
                _emailHasError = true;
                RefreshInputBorders();
                ShowValidationMessage("Lütfen geçerli bir e-posta adresi girin.", isError: true);
                txtEmail.Focus();
                txtEmail.SelectAll();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                _passwordHasError = true;
                RefreshInputBorders();
                ShowValidationMessage("Lütfen şifrenizi girin.", isError: true);
                txtPassword.Focus();
                return;
            }

            if (_serviceContainer == null || _serviceContainer.AuthService == null)
            {
                RefreshInputBorders();
                ShowValidationMessage("Kimlik doğrulama servisi başlatılamadı. Uygulama yapılandırmasını kontrol edin.", isError: true);
                return;
            }

            _isSubmitting = true;
            SetBusyState(true);
            RefreshInputBorders();
            ShowStatusMessage("Giriş doğrulanıyor...");

            LoginResult result;
            try
            {
                result = await _serviceContainer.AuthService.LoginAsync(email, password);
            }
            catch (Exception)
            {
                result = LoginResult.Failure("Giriş işlemi sırasında beklenmeyen bir hata oluştu.");
            }
            finally
            {
                _isSubmitting = false;
                if (!IsDisposed)
                {
                    SetBusyState(false);
                }
            }

            if (IsDisposed)
            {
                return;
            }

            txtPassword.Clear();

            if (!result.IsSuccess || result.Session == null)
            {
                _passwordHasError = true;
                RefreshInputBorders();
                ShowValidationMessage(
                    string.IsNullOrWhiteSpace(result.ErrorMessage)
                        ? "E-posta adresi veya şifre hatalı."
                        : result.ErrorMessage,
                    isError: true);
                txtPassword.Focus();
                return;
            }

            RefreshInputBorders();
            ShowValidationMessage("Kimlik doğrulama başarılı.", isError: false);

            if (result.TargetRoute == AuthTargetRoute.UserWorkspace)
            {
                OpenAuthenticatedMainForm();
                return;
            }

            if (result.TargetRoute == AuthTargetRoute.AdminWorkspace)
            {
                OpenAuthenticatedAdminForm();
                return;
            }

            if (_serviceContainer != null && _serviceContainer.AuthService != null)
            {
                _serviceContainer.AuthService.Logout();
            }

            ShowValidationMessage("Desteklenmeyen hedef ekran yönlendirmesi.", isError: true);
        }

        private void OpenAuthenticatedMainForm()
        {
            bool reopenLogin = false;
            bool invalidated = false;

            try
            {
                Hide();

                using (MainForm mainForm = new MainForm(_serviceContainer))
                {
                    mainForm.ShowDialog();
                    reopenLogin = mainForm.ClosedByLogout || mainForm.ClosedBySessionInvalidation;
                    invalidated = mainForm.ClosedBySessionInvalidation;
                }
            }
            catch (Exception ex)
            {
                reopenLogin = true;
                if (_serviceContainer != null && _serviceContainer.AuthService != null)
                {
                    _serviceContainer.AuthService.Logout();
                }

                if (!IsDisposed)
                {
                    Show();
                    Activate();
                    MessageBox.Show(
                        this,
                        "Ana ekran açılırken bir hata oluştu.\n\n" + ex.Message,
                        "Gaziden — Hata",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            finally
            {
                if (_serviceContainer != null && _serviceContainer.AuthService != null)
                {
                    _serviceContainer.AuthService.Logout();
                }
            }

            if (IsDisposed)
            {
                return;
            }

            if (reopenLogin)
            {
                txtPassword.Clear();
                Show();
                Activate();
                ShowValidationMessage(
                    invalidated
                        ? "Oturumunuz geçersiz hale geldi. Lütfen tekrar giriş yapın."
                        : "Oturumunuz güvenli şekilde sonlandırıldı.",
                    isError: invalidated);
                txtPassword.Focus();
            }
            else
            {
                Close();
            }
        }

        private void OpenAuthenticatedAdminForm()
        {
            bool reopenLogin = false;
            bool invalidated = false;

            try
            {
                Hide();

                using (AdminForm adminForm = new AdminForm(_serviceContainer))
                {
                    adminForm.ShowDialog();
                    reopenLogin = adminForm.ClosedByLogout || adminForm.ClosedBySessionInvalidation;
                    invalidated = adminForm.ClosedBySessionInvalidation;
                }
            }
            catch (Exception ex)
            {
                reopenLogin = true;
                if (_serviceContainer != null && _serviceContainer.AuthService != null)
                {
                    _serviceContainer.AuthService.Logout();
                }

                if (!IsDisposed)
                {
                    Show();
                    Activate();
                    MessageBox.Show(
                        this,
                        "Yönetim paneli açılırken bir hata oluştu.\n\n" + ex.Message,
                        "Gaziden — Hata",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            finally
            {
                if (_serviceContainer != null && _serviceContainer.AuthService != null)
                {
                    _serviceContainer.AuthService.Logout();
                }
            }

            if (IsDisposed)
            {
                return;
            }

            if (reopenLogin)
            {
                txtPassword.Clear();
                Show();
                Activate();
                ShowValidationMessage(
                    invalidated
                        ? "Yönetici oturumunuz geçersiz hale geldi. Lütfen tekrar giriş yapın."
                        : "Yönetici oturumunuz güvenli şekilde sonlandırıldı.",
                    isError: invalidated);
                txtPassword.Focus();
            }
            else
            {
                Close();
            }
        }

        private void SetBusyState(bool busy)
        {
            txtEmail.Enabled = !busy;
            txtPassword.Enabled = !busy;
            chkShowPassword.Enabled = !busy;
            btnLogin.Enabled = !busy;
            lnkRegister.Enabled = !busy;
            UseWaitCursor = busy;
        }

        private void ShowStatusMessage(string message)
        {
            lblValidation.ForeColor = AppTheme.TextSecondary;
            lblValidation.Text = message;
        }

        private void ShowValidationMessage(string message, bool isError)
        {
            lblValidation.ForeColor = isError ? AppTheme.Error : AppTheme.Success;
            lblValidation.Text = message;
        }

        private void ClearValidationMessage()
        {
            lblValidation.Text = string.Empty;
        }

        private void RefreshInputBorders()
        {
            pnlEmailInput.Invalidate();
            pnlPasswordInput.Invalidate();
        }

        private void OpenRegisterForm()
        {
            if (_isRegisterOpen || _isSubmitting)
            {
                return;
            }

            _isRegisterOpen = true;
            string newlyRegisteredEmail = null;
            DialogResult dialogResult = DialogResult.Cancel;

            try
            {
                Hide();

                IAuthService authService = _serviceContainer != null ? _serviceContainer.AuthService : null;
                using (RegisterForm registerForm = new RegisterForm(authService))
                {
                    dialogResult = registerForm.ShowDialog();
                    if (dialogResult == DialogResult.OK)
                    {
                        newlyRegisteredEmail = registerForm.RegisteredEmail;
                    }
                }
            }
            finally
            {
                _isRegisterOpen = false;
                if (!IsDisposed)
                {
                    Show();
                    Activate();

                    if (dialogResult == DialogResult.OK && !string.IsNullOrWhiteSpace(newlyRegisteredEmail))
                    {
                        txtEmail.Text = newlyRegisteredEmail;
                        txtPassword.Clear();
                        _emailHasError = false;
                        _passwordHasError = false;
                        RefreshInputBorders();
                        ShowValidationMessage("Hesabınız oluşturuldu. Yeni bilgilerinizle giriş yapabilirsiniz.", isError: false);
                        txtPassword.Focus();
                    }
                    else
                    {
                        txtEmail.Focus();
                    }
                }
            }
        }

        private void PnlCard_Paint(object sender, PaintEventArgs e)
        {
            BrandVisualHelper.DrawCardBorder(e.Graphics, pnlCard.Size);
        }

        private void PnlEmailInput_Paint(object sender, PaintEventArgs e)
        {
            BrandVisualHelper.DrawInputBorder(e.Graphics, pnlEmailInput.ClientRectangle, _emailFocused, _emailHasError);
        }

        private void PnlPasswordInput_Paint(object sender, PaintEventArgs e)
        {
            BrandVisualHelper.DrawInputBorder(e.Graphics, pnlPasswordInput.ClientRectangle, _passwordFocused, _passwordHasError);
        }

        private void PnlBrand_Paint(object sender, PaintEventArgs e)
        {
            BrandVisualHelper.DrawBrandBackground(e.Graphics, pnlBrand.Size);
        }

        private void PnlIllustration_Resize(object sender, EventArgs e)
        {
            pnlIllustration.Invalidate();
        }

        private void PnlIllustration_Paint(object sender, PaintEventArgs e)
        {
            BrandVisualHelper.DrawVehicleIllustration(e.Graphics, pnlIllustration.ClientSize);
        }
    }
}
