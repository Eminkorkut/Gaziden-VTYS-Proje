using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.Helpers;
using Gaziden_VTYS_Proje.Models.Auth;
using Gaziden_VTYS_Proje.Services;
using Gaziden_VTYS_Proje.UI.Theme;

namespace Gaziden_VTYS_Proje
{
    public partial class RegisterForm : Form
    {
        private readonly IAuthService _authService;

        private bool _firstNameFocused;
        private bool _lastNameFocused;
        private bool _emailFocused;
        private bool _phoneFocused;
        private bool _passwordFocused;
        private bool _confirmPasswordFocused;

        private bool _firstNameHasError;
        private bool _lastNameHasError;
        private bool _emailHasError;
        private bool _phoneHasError;
        private bool _passwordHasError;
        private bool _confirmPasswordHasError;

        private bool _isSubmitting;

        public string RegisteredEmail { get; private set; }

        public RegisterForm()
            : this(null)
        {
        }

        public RegisterForm(IAuthService authService)
        {
            _authService = authService;

            InitializeComponent();
            ApplyTheme();

            BrandVisualHelper.EnableDoubleBuffering(pnlBrand);
            BrandVisualHelper.EnableDoubleBuffering(pnlIllustration);
            BrandVisualHelper.EnableDoubleBuffering(pnlCard);
            BrandVisualHelper.EnableDoubleBuffering(pnlFirstNameInput);
            BrandVisualHelper.EnableDoubleBuffering(pnlLastNameInput);
            BrandVisualHelper.EnableDoubleBuffering(pnlEmailInput);
            BrandVisualHelper.EnableDoubleBuffering(pnlPhoneInput);
            BrandVisualHelper.EnableDoubleBuffering(pnlPasswordInput);
            BrandVisualHelper.EnableDoubleBuffering(pnlConfirmPasswordInput);

            Shown += RegisterForm_Shown;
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

            pnlRegister.BackColor = AppTheme.Background;
            pnlCard.BackColor = AppTheme.Surface;
            lblTitle.ForeColor = AppTheme.TextPrimary;
            lblDescription.ForeColor = AppTheme.TextSecondary;

            lblFirstName.ForeColor = AppTheme.TextPrimary;
            lblLastName.ForeColor = AppTheme.TextPrimary;
            lblEmail.ForeColor = AppTheme.TextPrimary;
            lblPhone.ForeColor = AppTheme.TextPrimary;
            lblPassword.ForeColor = AppTheme.TextPrimary;
            lblPasswordHint.ForeColor = AppTheme.TextSecondary;
            lblConfirmPassword.ForeColor = AppTheme.TextPrimary;

            ApplyInputColors(pnlFirstNameInput, txtFirstName);
            ApplyInputColors(pnlLastNameInput, txtLastName);
            ApplyInputColors(pnlEmailInput, txtEmail);
            ApplyInputColors(pnlPhoneInput, txtPhone);
            ApplyInputColors(pnlPasswordInput, txtPassword);
            ApplyInputColors(pnlConfirmPasswordInput, txtConfirmPassword);

            chkShowPassword.ForeColor = AppTheme.TextSecondary;
            lblValidation.ForeColor = AppTheme.Error;
            pnlDivider.BackColor = AppTheme.Divider;
            lblLoginPrompt.ForeColor = AppTheme.TextSecondary;

            lnkLogin.LinkColor = AppTheme.Dark;
            lnkLogin.ActiveLinkColor = AppTheme.TextPrimary;
            lnkLogin.VisitedLinkColor = AppTheme.Dark;

            AppTheme.ApplyPrimaryButton(btnRegister);
        }

        private static void ApplyInputColors(Panel container, TextBox textBox)
        {
            container.BackColor = AppTheme.Surface;
            textBox.BackColor = AppTheme.Surface;
            textBox.ForeColor = AppTheme.TextPrimary;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            BrandVisualHelper.ApplyPlaceholder(txtFirstName, "Adınız");
            BrandVisualHelper.ApplyPlaceholder(txtLastName, "Soyadınız");
            BrandVisualHelper.ApplyPlaceholder(txtEmail, "ornek@eposta.com");
            BrandVisualHelper.ApplyPlaceholder(txtPhone, "05XX XXX XX XX");
            BrandVisualHelper.ApplyPlaceholder(txtPassword, "En az 8 karakter");
            BrandVisualHelper.ApplyPlaceholder(txtConfirmPassword, "Şifrenizi tekrar girin");
        }

        private void RegisterForm_Shown(object sender, EventArgs e)
        {
            UpdateScrollContainerMinimumHeight();
            txtFirstName.Focus();
        }

        private void PnlRegister_Resize(object sender, EventArgs e)
        {
            UpdateScrollContainerMinimumHeight();
        }

        private void UpdateScrollContainerMinimumHeight()
        {
            int targetHeight = Math.Max(0, pnlRegister.ClientSize.Height);
            if (tlpRegisterContainer.MinimumSize.Height != targetHeight)
            {
                tlpRegisterContainer.MinimumSize = new Size(0, targetHeight);
            }
        }

        private void ChkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            bool mask = !chkShowPassword.Checked;
            txtPassword.UseSystemPasswordChar = mask;
            txtConfirmPassword.UseSystemPasswordChar = mask;
        }

        private async void BtnRegister_Click(object sender, EventArgs e)
        {
            await ValidateAndSubmitAsync();
        }

        private void LnkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (_isSubmitting)
            {
                return;
            }

            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void PnlFirstNameInput_Click(object sender, EventArgs e) { txtFirstName.Focus(); }
        private void PnlLastNameInput_Click(object sender, EventArgs e) { txtLastName.Focus(); }
        private void PnlEmailInput_Click(object sender, EventArgs e) { txtEmail.Focus(); }
        private void PnlPhoneInput_Click(object sender, EventArgs e) { txtPhone.Focus(); }
        private void PnlPasswordInput_Click(object sender, EventArgs e) { txtPassword.Focus(); }
        private void PnlConfirmPasswordInput_Click(object sender, EventArgs e) { txtConfirmPassword.Focus(); }

        private void TxtFirstName_Enter(object sender, EventArgs e) { _firstNameFocused = true; pnlFirstNameInput.Invalidate(); }
        private void TxtFirstName_Leave(object sender, EventArgs e) { _firstNameFocused = false; pnlFirstNameInput.Invalidate(); }

        private void TxtLastName_Enter(object sender, EventArgs e) { _lastNameFocused = true; pnlLastNameInput.Invalidate(); }
        private void TxtLastName_Leave(object sender, EventArgs e) { _lastNameFocused = false; pnlLastNameInput.Invalidate(); }

        private void TxtEmail_Enter(object sender, EventArgs e) { _emailFocused = true; pnlEmailInput.Invalidate(); }
        private void TxtEmail_Leave(object sender, EventArgs e) { _emailFocused = false; pnlEmailInput.Invalidate(); }

        private void TxtPhone_Enter(object sender, EventArgs e) { _phoneFocused = true; pnlPhoneInput.Invalidate(); }
        private void TxtPhone_Leave(object sender, EventArgs e) { _phoneFocused = false; pnlPhoneInput.Invalidate(); }

        private void TxtPassword_Enter(object sender, EventArgs e) { _passwordFocused = true; pnlPasswordInput.Invalidate(); }
        private void TxtPassword_Leave(object sender, EventArgs e) { _passwordFocused = false; pnlPasswordInput.Invalidate(); }

        private void TxtConfirmPassword_Enter(object sender, EventArgs e) { _confirmPasswordFocused = true; pnlConfirmPasswordInput.Invalidate(); }
        private void TxtConfirmPassword_Leave(object sender, EventArgs e) { _confirmPasswordFocused = false; pnlConfirmPasswordInput.Invalidate(); }

        private void TxtFirstName_TextChanged(object sender, EventArgs e) { ClearFieldError(ref _firstNameHasError, pnlFirstNameInput); }
        private void TxtLastName_TextChanged(object sender, EventArgs e) { ClearFieldError(ref _lastNameHasError, pnlLastNameInput); }
        private void TxtEmail_TextChanged(object sender, EventArgs e) { ClearFieldError(ref _emailHasError, pnlEmailInput); }
        private void TxtPhone_TextChanged(object sender, EventArgs e) { ClearFieldError(ref _phoneHasError, pnlPhoneInput); }
        private void TxtPassword_TextChanged(object sender, EventArgs e) { ClearFieldError(ref _passwordHasError, pnlPasswordInput); }
        private void TxtConfirmPassword_TextChanged(object sender, EventArgs e) { ClearFieldError(ref _confirmPasswordHasError, pnlConfirmPasswordInput); }

        private void ClearFieldError(ref bool hasError, Panel inputPanel)
        {
            if (hasError || !string.IsNullOrEmpty(lblValidation.Text))
            {
                hasError = false;
                inputPanel.Invalidate();
                ClearValidationMessage();
            }
        }

        private async Task ValidateAndSubmitAsync()
        {
            if (_isSubmitting)
            {
                return;
            }

            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phoneRaw = txtPhone.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            ResetErrorStates();

            if (string.IsNullOrWhiteSpace(firstName))
            {
                SetFieldError(ref _firstNameHasError, txtFirstName, "Lütfen adınızı girin.");
                return;
            }

            if (!IsValidPersonName(firstName))
            {
                SetFieldError(ref _firstNameHasError, txtFirstName, "Ad yalnızca harf, boşluk, tire veya kesme işareti içermelidir (en fazla 50 karakter).", selectAll: true);
                return;
            }

            if (string.IsNullOrWhiteSpace(lastName))
            {
                SetFieldError(ref _lastNameHasError, txtLastName, "Lütfen soyadınızı girin.");
                return;
            }

            if (!IsValidPersonName(lastName))
            {
                SetFieldError(ref _lastNameHasError, txtLastName, "Soyad yalnızca harf, boşluk, tire veya kesme işareti içermelidir (en fazla 50 karakter).", selectAll: true);
                return;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                SetFieldError(ref _emailHasError, txtEmail, "Lütfen e-posta adresinizi girin.");
                return;
            }

            if (!IsValidEmailFormat(email))
            {
                SetFieldError(ref _emailHasError, txtEmail, "Lütfen geçerli bir e-posta adresi girin (en fazla 254 karakter).", selectAll: true);
                return;
            }

            if (string.IsNullOrWhiteSpace(phoneRaw))
            {
                SetFieldError(ref _phoneHasError, txtPhone, "Lütfen telefon numaranızı girin.");
                return;
            }

            if (!IsValidTurkishPhone(phoneRaw))
            {
                SetFieldError(ref _phoneHasError, txtPhone, "Lütfen geçerli bir Türkiye telefon numarası girin (05XX..., 5XX... veya +905XX...).", selectAll: true);
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                SetFieldError(ref _passwordHasError, txtPassword, "Lütfen şifrenizi girin.");
                return;
            }

            string passwordError = ValidatePassword(password);
            if (passwordError != null)
            {
                SetFieldError(ref _passwordHasError, txtPassword, passwordError);
                return;
            }

            if (string.IsNullOrEmpty(confirmPassword))
            {
                SetFieldError(ref _confirmPasswordHasError, txtConfirmPassword, "Lütfen şifrenizi tekrar girin.");
                return;
            }

            if (!string.Equals(password, confirmPassword, StringComparison.Ordinal))
            {
                _passwordHasError = true;
                _confirmPasswordHasError = true;
                RefreshInputBorders();
                ShowValidationMessage("Şifreler birbiriyle eşleşmiyor. Lütfen kontrol edin.", isError: true);
                txtConfirmPassword.Focus();
                txtConfirmPassword.SelectAll();
                return;
            }

            if (_authService == null)
            {
                RefreshInputBorders();
                ShowValidationMessage("Kayıt servisi başlatılamadı. Uygulama yapılandırmasını kontrol edin.", isError: true);
                return;
            }

            RegisterRequest request = new RegisterRequest
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                Phone = phoneRaw,
                Password = password,
                ConfirmPassword = confirmPassword
            };

            _isSubmitting = true;
            SetBusyState(true);
            RefreshInputBorders();
            ShowStatusMessage("Hesabınız oluşturuluyor...");

            RegisterResult result;
            try
            {
                result = await _authService.RegisterAsync(request);
            }
            catch (Exception)
            {
                result = RegisterResult.Failure("Kayıt işlemi sırasında beklenmeyen bir hata oluştu.");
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

            if (!result.IsSuccess)
            {
                string errorMessage = string.IsNullOrWhiteSpace(result.ErrorMessage)
                    ? "Kayıt işlemi tamamlanamadı."
                    : result.ErrorMessage;

                if (errorMessage.IndexOf("e-posta", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    SetFieldError(ref _emailHasError, txtEmail, errorMessage, selectAll: true);
                }
                else
                {
                    RefreshInputBorders();
                    ShowValidationMessage(errorMessage, isError: true);
                }

                return;
            }

            RegisteredEmail = email.Trim().ToLowerInvariant();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            RefreshInputBorders();
            ShowValidationMessage("Hesabınız başarıyla oluşturuldu.", isError: false);

            MessageBox.Show(
                this,
                "Hesabınız başarıyla oluşturuldu. Giriş ekranına yönlendiriliyorsunuz.",
                "Gaziden — Kayıt Başarılı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void SetBusyState(bool busy)
        {
            txtFirstName.Enabled = !busy;
            txtLastName.Enabled = !busy;
            txtEmail.Enabled = !busy;
            txtPhone.Enabled = !busy;
            txtPassword.Enabled = !busy;
            txtConfirmPassword.Enabled = !busy;
            chkShowPassword.Enabled = !busy;
            btnRegister.Enabled = !busy;
            lnkLogin.Enabled = !busy;
            UseWaitCursor = busy;
        }

        private void ShowStatusMessage(string message)
        {
            lblValidation.ForeColor = AppTheme.TextSecondary;
            lblValidation.Text = message;
        }

        private static bool IsValidPersonName(string value)
        {
            return UserValidationHelper.IsValidPersonName(value);
        }

        private static bool IsValidEmailFormat(string email)
        {
            return UserValidationHelper.IsValidEmail(email);
        }

        private static bool IsValidTurkishPhone(string rawPhone)
        {
            return UserValidationHelper.IsValidTurkishPhone(rawPhone);
        }

        private static string ValidatePassword(string password)
        {
            return UserValidationHelper.ValidatePassword(password);
        }

        private void ResetErrorStates()
        {
            _firstNameHasError = false;
            _lastNameHasError = false;
            _emailHasError = false;
            _phoneHasError = false;
            _passwordHasError = false;
            _confirmPasswordHasError = false;
        }

        private void SetFieldError(ref bool errorFlag, TextBox field, string message, bool selectAll = false)
        {
            errorFlag = true;
            RefreshInputBorders();
            ShowValidationMessage(message, isError: true);
            field.Focus();
            if (selectAll)
            {
                field.SelectAll();
            }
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
            pnlFirstNameInput.Invalidate();
            pnlLastNameInput.Invalidate();
            pnlEmailInput.Invalidate();
            pnlPhoneInput.Invalidate();
            pnlPasswordInput.Invalidate();
            pnlConfirmPasswordInput.Invalidate();
        }

        private void PnlCard_Paint(object sender, PaintEventArgs e)
        {
            BrandVisualHelper.DrawCardBorder(e.Graphics, pnlCard.Size);
        }

        private void PnlFirstNameInput_Paint(object sender, PaintEventArgs e)
        {
            BrandVisualHelper.DrawInputBorder(e.Graphics, pnlFirstNameInput.ClientRectangle, _firstNameFocused, _firstNameHasError);
        }

        private void PnlLastNameInput_Paint(object sender, PaintEventArgs e)
        {
            BrandVisualHelper.DrawInputBorder(e.Graphics, pnlLastNameInput.ClientRectangle, _lastNameFocused, _lastNameHasError);
        }

        private void PnlEmailInput_Paint(object sender, PaintEventArgs e)
        {
            BrandVisualHelper.DrawInputBorder(e.Graphics, pnlEmailInput.ClientRectangle, _emailFocused, _emailHasError);
        }

        private void PnlPhoneInput_Paint(object sender, PaintEventArgs e)
        {
            BrandVisualHelper.DrawInputBorder(e.Graphics, pnlPhoneInput.ClientRectangle, _phoneFocused, _phoneHasError);
        }

        private void PnlPasswordInput_Paint(object sender, PaintEventArgs e)
        {
            BrandVisualHelper.DrawInputBorder(e.Graphics, pnlPasswordInput.ClientRectangle, _passwordFocused, _passwordHasError);
        }

        private void PnlConfirmPasswordInput_Paint(object sender, PaintEventArgs e)
        {
            BrandVisualHelper.DrawInputBorder(e.Graphics, pnlConfirmPasswordInput.ClientRectangle, _confirmPasswordFocused, _confirmPasswordHasError);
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
