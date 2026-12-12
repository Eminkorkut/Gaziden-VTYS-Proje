using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.UI.Theme;

namespace Gaziden_VTYS_Proje
{
    public partial class LoginForm : Form
    {
        private static readonly Regex EmailPattern = new Regex(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private bool _emailFocused;
        private bool _passwordFocused;
        private bool _emailHasError;
        private bool _passwordHasError;
        private bool _isRegisterOpen;
#if DEBUG
        private bool _isMainPreviewOpen;
        private LinkLabel _lnkPreviewMain;
#endif

        public LoginForm()
        {
            InitializeComponent();
            ApplyTheme();

            BrandVisualHelper.EnableDoubleBuffering(pnlBrand);
            BrandVisualHelper.EnableDoubleBuffering(pnlIllustration);
            BrandVisualHelper.EnableDoubleBuffering(pnlCard);
            BrandVisualHelper.EnableDoubleBuffering(pnlEmailInput);
            BrandVisualHelper.EnableDoubleBuffering(pnlPasswordInput);

#if DEBUG
            InitializeDebugPreviewLink();
#endif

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

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            ValidateAndSubmit();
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

        private void ValidateAndSubmit()
        {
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

            if (!IsValidEmailFormat(email))
            {
                _emailHasError = true;
                RefreshInputBorders();
                ShowValidationMessage("Lütfen geçerli bir e-posta adresi girin.", isError: true);
                txtEmail.Focus();
                txtEmail.SelectAll();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                _passwordHasError = true;
                RefreshInputBorders();
                ShowValidationMessage("Lütfen şifrenizi girin.", isError: true);
                txtPassword.Focus();
                return;
            }

            RefreshInputBorders();
            ShowValidationMessage(
                "Giriş bilgileri geçerli biçimde alındı. Kimlik doğrulama altyapısı sonraki aşamada entegre edilecektir.",
                isError: false);
        }

        private static bool IsValidEmailFormat(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            return EmailPattern.IsMatch(email);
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
            if (_isRegisterOpen)
            {
                return;
            }

            _isRegisterOpen = true;
            try
            {
                Hide();

                using (RegisterForm registerForm = new RegisterForm())
                {
                    registerForm.ShowDialog();
                }
            }
            finally
            {
                _isRegisterOpen = false;
                if (!IsDisposed)
                {
                    Show();
                    Activate();
                    txtEmail.Focus();
                }
            }
        }

#if DEBUG
        private void InitializeDebugPreviewLink()
        {
            _lnkPreviewMain = new LinkLabel();
            _lnkPreviewMain.Name = "lnkPreviewMain";
            _lnkPreviewMain.Text = "Ana Sayfayı Önizle (DEBUG)";
            _lnkPreviewMain.AutoSize = true;
            _lnkPreviewMain.Anchor = AnchorStyles.None;
            _lnkPreviewMain.Cursor = Cursors.Hand;
            _lnkPreviewMain.Font = new System.Drawing.Font(AppTheme.FontFamily, 8.75F, System.Drawing.FontStyle.Regular);
            _lnkPreviewMain.LinkBehavior = LinkBehavior.HoverUnderline;
            _lnkPreviewMain.LinkColor = AppTheme.TextSecondary;
            _lnkPreviewMain.ActiveLinkColor = AppTheme.Dark;
            _lnkPreviewMain.VisitedLinkColor = AppTheme.TextSecondary;
            _lnkPreviewMain.Margin = new Padding(0, 10, 0, 0);
            _lnkPreviewMain.LinkClicked += LnkPreviewMain_LinkClicked;

            int rowIndex = tlpForm.RowCount;
            tlpForm.RowCount = rowIndex + 1;
            tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpForm.Controls.Add(_lnkPreviewMain, 0, rowIndex);
        }

        private void LnkPreviewMain_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenMainFormPreview();
        }

        private void OpenMainFormPreview()
        {
            if (_isMainPreviewOpen || _isRegisterOpen)
            {
                return;
            }

            _isMainPreviewOpen = true;
            try
            {
                Hide();

                using (MainForm mainForm = new MainForm(isPreviewMode: true))
                {
                    mainForm.ShowDialog();
                }
            }
            finally
            {
                _isMainPreviewOpen = false;
                if (!IsDisposed)
                {
                    Show();
                    Activate();
                    txtEmail.Focus();
                }
            }
        }
#endif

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
