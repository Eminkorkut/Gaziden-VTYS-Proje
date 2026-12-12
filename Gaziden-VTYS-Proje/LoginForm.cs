using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Gaziden_VTYS_Proje
{
    public partial class LoginForm : Form
    {
        private const int EM_SETCUEBANNER = 0x1501;

        private static readonly Color BrandYellow = Color.FromArgb(255, 214, 0);
        private static readonly Color DarkCharcoal = Color.FromArgb(31, 41, 55);
        private static readonly Color BorderDefault = Color.FromArgb(209, 213, 219);
        private static readonly Color BorderCard = Color.FromArgb(229, 231, 235);
        private static readonly Color ErrorColor = Color.FromArgb(220, 38, 38);
        private static readonly Color SuccessColor = Color.FromArgb(22, 163, 74);

        private static readonly Regex EmailPattern = new Regex(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private bool _emailFocused;
        private bool _passwordFocused;
        private bool _emailHasError;
        private bool _passwordHasError;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        public LoginForm()
        {
            InitializeComponent();

            EnableDoubleBuffering(pnlBrand);
            EnableDoubleBuffering(pnlIllustration);
            EnableDoubleBuffering(pnlCard);
            EnableDoubleBuffering(pnlEmailInput);
            EnableDoubleBuffering(pnlPasswordInput);

            Shown += LoginForm_Shown;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ApplyPlaceholder(txtEmail, "ornek@eposta.com");
            ApplyPlaceholder(txtPassword, "Şifrenizi girin");
        }

        private void LoginForm_Shown(object sender, EventArgs e)
        {
            txtEmail.Focus();
        }

        private static void EnableDoubleBuffering(Control control)
        {
            if (control == null)
            {
                return;
            }

            PropertyInfo property = typeof(Control).GetProperty(
                "DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic);

            if (property != null)
            {
                property.SetValue(control, true, null);
            }
        }

        private static void ApplyPlaceholder(TextBox textBox, string placeholder)
        {
            if (textBox != null && textBox.IsHandleCreated)
            {
                SendMessage(textBox.Handle, EM_SETCUEBANNER, IntPtr.Zero, placeholder);
            }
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
            OpenRegisterFormPlaceholder();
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
            lblValidation.ForeColor = isError ? ErrorColor : SuccessColor;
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

        private void OpenRegisterFormPlaceholder()
        {
            MessageBox.Show(
                "Kayıt ekranı (RegisterForm) sonraki geliştirme aşamasında eklenecektir.",
                "Gaziden",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void PnlCard_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle rect = new Rectangle(0, 0, pnlCard.Width - 1, pnlCard.Height - 1);

            using (Pen borderPen = new Pen(BorderCard, 1f))
            {
                g.DrawRectangle(borderPen, rect);
            }

            using (SolidBrush topAccentBrush = new SolidBrush(BrandYellow))
            {
                g.FillRectangle(topAccentBrush, 0, 0, pnlCard.Width, 4);
            }
        }

        private void PnlEmailInput_Paint(object sender, PaintEventArgs e)
        {
            DrawInputBorder(e.Graphics, pnlEmailInput.ClientRectangle, _emailFocused, _emailHasError);
        }

        private void PnlPasswordInput_Paint(object sender, PaintEventArgs e)
        {
            DrawInputBorder(e.Graphics, pnlPasswordInput.ClientRectangle, _passwordFocused, _passwordHasError);
        }

        private static void DrawInputBorder(Graphics g, Rectangle bounds, bool isFocused, bool hasError)
        {
            Color borderColor = hasError
                ? ErrorColor
                : (isFocused ? DarkCharcoal : BorderDefault);

            int thickness = (hasError || isFocused) ? 2 : 1;
            int offset = thickness / 2;

            Rectangle borderRect = new Rectangle(
                offset,
                offset,
                Math.Max(1, bounds.Width - thickness),
                Math.Max(1, bounds.Height - thickness));

            using (Pen pen = new Pen(borderColor, thickness))
            {
                g.DrawRectangle(pen, borderRect);
            }
        }

        private void PnlBrand_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = pnlBrand.Width;
            int h = pnlBrand.Height;

            // Subtle geometric background accents
            using (SolidBrush circleBrush = new SolidBrush(Color.FromArgb(24, 255, 214, 0)))
            {
                g.FillEllipse(circleBrush, w - 190, -80, 280, 280);
            }

            using (SolidBrush softDarkBrush = new SolidBrush(Color.FromArgb(40, 255, 255, 255)))
            {
                g.FillEllipse(softDarkBrush, -110, h - 180, 260, 260);
            }

            using (Pen ringPen = new Pen(Color.FromArgb(35, 255, 214, 0), 1.5f))
            {
                g.DrawEllipse(ringPen, w - 155, -45, 210, 210);
            }

            using (Pen diagonalPen = new Pen(Color.FromArgb(22, 255, 255, 255), 1f))
            {
                g.DrawLine(diagonalPen, 0, h - 120, w, h - 240);
                g.DrawLine(diagonalPen, 0, h - 90, w, h - 210);
            }
        }

        private void PnlIllustration_Resize(object sender, EventArgs e)
        {
            pnlIllustration.Invalidate();
        }

        private void PnlIllustration_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int width = pnlIllustration.ClientSize.Width;
            int height = pnlIllustration.ClientSize.Height;

            if (width < 120 || height < 80)
            {
                return;
            }

            // Virtual coordinate canvas: 360 x 190, scaled proportionally and centered
            const float canvasW = 360f;
            const float canvasH = 190f;

            float scale = Math.Min(width / canvasW, height / canvasH);
            float offsetX = (width - (canvasW * scale)) / 2f;
            float offsetY = (height - (canvasH * scale)) / 2f;

            GraphicsState state = g.Save();
            g.TranslateTransform(offsetX, offsetY);
            g.ScaleTransform(scale, scale);

            // Minimalist decorative backdrop circle behind vehicle
            using (SolidBrush glowBrush = new SolidBrush(Color.FromArgb(18, 255, 214, 0)))
            {
                g.FillEllipse(glowBrush, 68f, 14f, 224f, 142f);
            }

            // Road line & motion dashes
            using (Pen roadPen = new Pen(Color.FromArgb(90, 209, 213, 219), 2f))
            {
                g.DrawLine(roadPen, 16f, 152f, 344f, 152f);
            }

            using (Pen dashPen = new Pen(Color.FromArgb(150, 255, 214, 0), 2.5f))
            {
                dashPen.StartCap = LineCap.Round;
                dashPen.EndCap = LineCap.Round;
                g.DrawLine(dashPen, 28f, 164f, 78f, 164f);
                g.DrawLine(dashPen, 96f, 164f, 124f, 164f);
            }

            // Headlight beam accent
            using (GraphicsPath beamPath = new GraphicsPath())
            {
                beamPath.AddPolygon(new[]
                {
                    new PointF(314f, 108f),
                    new PointF(352f, 96f),
                    new PointF(352f, 128f),
                    new PointF(314f, 120f)
                });

                using (LinearGradientBrush beamBrush = new LinearGradientBrush(
                    new PointF(314f, 112f),
                    new PointF(354f, 112f),
                    Color.FromArgb(85, 255, 214, 0),
                    Color.FromArgb(0, 255, 214, 0)))
                {
                    g.FillPath(beamBrush, beamPath);
                }
            }

            // Car body silhouette
            using (GraphicsPath bodyPath = new GraphicsPath())
            {
                bodyPath.StartFigure();
                bodyPath.AddLine(44f, 132f, 44f, 114f);
                bodyPath.AddBezier(44f, 114f, 46f, 100f, 62f, 96f, 88f, 94f);
                bodyPath.AddBezier(106f, 72f, 138f, 54f, 198f, 54f, 236f, 72f);
                bodyPath.AddBezier(248f, 78f, 258f, 88f, 266f, 94f, 294f, 98f);
                bodyPath.AddBezier(312f, 101f, 320f, 108f, 320f, 120f, 316f, 132f);
                bodyPath.AddLine(316f, 132f, 288f, 132f);
                bodyPath.AddArc(236f, 108f, 52f, 48f, 0f, -180f);
                bodyPath.AddLine(236f, 132f, 126f, 132f);
                bodyPath.AddArc(74f, 108f, 52f, 48f, 0f, -180f);
                bodyPath.AddLine(74f, 132f, 44f, 132f);
                bodyPath.CloseFigure();

                using (SolidBrush bodyFill = new SolidBrush(Color.FromArgb(45, 55, 72)))
                {
                    g.FillPath(bodyFill, bodyPath);
                }

                using (Pen bodyPen = new Pen(Color.FromArgb(245, 247, 250), 2.8f))
                {
                    bodyPen.LineJoin = LineJoin.Round;
                    g.DrawPath(bodyPen, bodyPath);
                }
            }

            // Cabin windows
            using (GraphicsPath windowPath = new GraphicsPath())
            {
                windowPath.StartFigure();
                windowPath.AddLine(104f, 93f, 168f, 93f);
                windowPath.AddLine(168f, 66f, 168f, 66f);
                windowPath.AddBezier(168f, 66f, 140f, 66f, 118f, 76f, 104f, 93f);
                windowPath.CloseFigure();

                windowPath.StartFigure();
                windowPath.AddLine(178f, 93f, 244f, 93f);
                windowPath.AddBezier(234f, 78f, 214f, 67f, 194f, 66f, 178f, 66f);
                windowPath.AddLine(178f, 66f, 178f, 93f);
                windowPath.CloseFigure();

                using (SolidBrush windowFill = new SolidBrush(Color.FromArgb(42, 255, 214, 0)))
                {
                    g.FillPath(windowFill, windowPath);
                }

                using (Pen windowPen = new Pen(BrandYellow, 2f))
                {
                    windowPen.LineJoin = LineJoin.Round;
                    g.DrawPath(windowPen, windowPath);
                }
            }

            // Subtle body shoulder accent line
            using (Pen accentLinePen = new Pen(BrandYellow, 2.2f))
            {
                accentLinePen.StartCap = LineCap.Round;
                accentLinePen.EndCap = LineCap.Round;
                g.DrawLine(accentLinePen, 128f, 112f, 226f, 112f);
            }

            // Headlight & taillight accents
            using (SolidBrush headlightBrush = new SolidBrush(BrandYellow))
            {
                g.FillEllipse(headlightBrush, 302f, 107f, 12f, 8f);
            }

            using (SolidBrush taillightBrush = new SolidBrush(Color.FromArgb(220, 38, 38)))
            {
                g.FillRectangle(taillightBrush, 46f, 108f, 8f, 8f);
            }

            // Wheels
            DrawWheel(g, 100f, 132f);
            DrawWheel(g, 262f, 132f);

            g.Restore(state);
        }

        private static void DrawWheel(Graphics g, float centerX, float centerY)
        {
            const float outerRadius = 21f;
            const float rimRadius = 11f;
            const float hubRadius = 4f;

            using (SolidBrush tireBrush = new SolidBrush(DarkCharcoal))
            {
                g.FillEllipse(
                    tireBrush,
                    centerX - outerRadius,
                    centerY - outerRadius,
                    outerRadius * 2f,
                    outerRadius * 2f);
            }

            using (Pen tirePen = new Pen(Color.FromArgb(245, 247, 250), 2.8f))
            {
                g.DrawEllipse(
                    tirePen,
                    centerX - outerRadius,
                    centerY - outerRadius,
                    outerRadius * 2f,
                    outerRadius * 2f);
            }

            using (Pen rimPen = new Pen(BrandYellow, 2f))
            {
                g.DrawEllipse(
                    rimPen,
                    centerX - rimRadius,
                    centerY - rimRadius,
                    rimRadius * 2f,
                    rimRadius * 2f);
            }

            using (SolidBrush hubBrush = new SolidBrush(BrandYellow))
            {
                g.FillEllipse(
                    hubBrush,
                    centerX - hubRadius,
                    centerY - hubRadius,
                    hubRadius * 2f,
                    hubRadius * 2f);
            }
        }
    }
}
