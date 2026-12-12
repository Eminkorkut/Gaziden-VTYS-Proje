namespace Gaziden_VTYS_Proje
{
    partial class LoginForm
    {
        /// <summary>
        /// Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        /// <param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        /// içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.pnlBrand = new System.Windows.Forms.Panel();
            this.tlpBrandContent = new System.Windows.Forms.TableLayoutPanel();
            this.pnlBrandAccent = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblBrandSubtitle = new System.Windows.Forms.Label();
            this.lblSlogan = new System.Windows.Forms.Label();
            this.pnlIllustration = new System.Windows.Forms.Panel();
            this.lblBrandFooter = new System.Windows.Forms.Label();
            this.pnlLogin = new System.Windows.Forms.Panel();
            this.tlpLoginContainer = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.tlpForm = new System.Windows.Forms.TableLayoutPanel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.pnlEmailInput = new System.Windows.Forms.Panel();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.pnlPasswordInput = new System.Windows.Forms.Panel();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.lblValidation = new System.Windows.Forms.Label();
            this.btnLogin = new System.Windows.Forms.Button();
            this.pnlDivider = new System.Windows.Forms.Panel();
            this.flpRegister = new System.Windows.Forms.FlowLayoutPanel();
            this.lblRegisterPrompt = new System.Windows.Forms.Label();
            this.lnkRegister = new System.Windows.Forms.LinkLabel();
            this.tlpMain.SuspendLayout();
            this.pnlBrand.SuspendLayout();
            this.tlpBrandContent.SuspendLayout();
            this.pnlLogin.SuspendLayout();
            this.tlpLoginContainer.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.tlpForm.SuspendLayout();
            this.pnlEmailInput.SuspendLayout();
            this.pnlPasswordInput.SuspendLayout();
            this.flpRegister.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpMain
            // 
            this.tlpMain.ColumnCount = 2;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlpMain.Controls.Add(this.pnlBrand, 0, 0);
            this.tlpMain.Controls.Add(this.pnlLogin, 1, 0);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(0, 0);
            this.tlpMain.Margin = new System.Windows.Forms.Padding(0);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.RowCount = 1;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Size = new System.Drawing.Size(1100, 680);
            this.tlpMain.TabIndex = 0;
            // 
            // pnlBrand
            // 
            this.pnlBrand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlBrand.Controls.Add(this.tlpBrandContent);
            this.pnlBrand.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBrand.Location = new System.Drawing.Point(0, 0);
            this.pnlBrand.Margin = new System.Windows.Forms.Padding(0);
            this.pnlBrand.Name = "pnlBrand";
            this.pnlBrand.Size = new System.Drawing.Size(495, 680);
            this.pnlBrand.TabIndex = 0;
            this.pnlBrand.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlBrand_Paint);
            // 
            // tlpBrandContent
            // 
            this.tlpBrandContent.BackColor = System.Drawing.Color.Transparent;
            this.tlpBrandContent.ColumnCount = 1;
            this.tlpBrandContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBrandContent.Controls.Add(this.pnlBrandAccent, 0, 0);
            this.tlpBrandContent.Controls.Add(this.lblBrand, 0, 1);
            this.tlpBrandContent.Controls.Add(this.lblBrandSubtitle, 0, 2);
            this.tlpBrandContent.Controls.Add(this.lblSlogan, 0, 3);
            this.tlpBrandContent.Controls.Add(this.pnlIllustration, 0, 4);
            this.tlpBrandContent.Controls.Add(this.lblBrandFooter, 0, 5);
            this.tlpBrandContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBrandContent.Location = new System.Drawing.Point(0, 0);
            this.tlpBrandContent.Margin = new System.Windows.Forms.Padding(0);
            this.tlpBrandContent.Name = "tlpBrandContent";
            this.tlpBrandContent.Padding = new System.Windows.Forms.Padding(44, 52, 44, 36);
            this.tlpBrandContent.RowCount = 6;
            this.tlpBrandContent.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpBrandContent.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpBrandContent.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpBrandContent.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpBrandContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBrandContent.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpBrandContent.Size = new System.Drawing.Size(495, 680);
            this.tlpBrandContent.TabIndex = 0;
            // 
            // pnlBrandAccent
            // 
            this.pnlBrandAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(0)))));
            this.pnlBrandAccent.Location = new System.Drawing.Point(44, 52);
            this.pnlBrandAccent.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.pnlBrandAccent.Name = "pnlBrandAccent";
            this.pnlBrandAccent.Size = new System.Drawing.Size(56, 6);
            this.pnlBrandAccent.TabIndex = 0;
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = true;
            this.lblBrand.BackColor = System.Drawing.Color.Transparent;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(0)))));
            this.lblBrand.Location = new System.Drawing.Point(44, 72);
            this.lblBrand.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(210, 65);
            this.lblBrand.TabIndex = 1;
            this.lblBrand.Text = "Gaziden";
            // 
            // lblBrandSubtitle
            // 
            this.lblBrandSubtitle.AutoSize = true;
            this.lblBrandSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblBrandSubtitle.Font = new System.Drawing.Font("Segoe UI Semibold", 13.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBrandSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.lblBrandSubtitle.Location = new System.Drawing.Point(44, 141);
            this.lblBrandSubtitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblBrandSubtitle.Name = "lblBrandSubtitle";
            this.lblBrandSubtitle.Size = new System.Drawing.Size(232, 25);
            this.lblBrandSubtitle.TabIndex = 2;
            this.lblBrandSubtitle.Text = "Taşıt Alım Satım Platformu";
            // 
            // lblSlogan
            // 
            this.lblSlogan.AutoSize = true;
            this.lblSlogan.BackColor = System.Drawing.Color.Transparent;
            this.lblSlogan.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSlogan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.lblSlogan.Location = new System.Drawing.Point(44, 176);
            this.lblSlogan.Margin = new System.Windows.Forms.Padding(0, 0, 0, 20);
            this.lblSlogan.Name = "lblSlogan";
            this.lblSlogan.Size = new System.Drawing.Size(193, 20);
            this.lblSlogan.TabIndex = 3;
            this.lblSlogan.Text = "Aradığınız araç, Gaziden\'de.";
            // 
            // pnlIllustration
            // 
            this.pnlIllustration.BackColor = System.Drawing.Color.Transparent;
            this.pnlIllustration.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIllustration.Location = new System.Drawing.Point(44, 216);
            this.pnlIllustration.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlIllustration.Name = "pnlIllustration";
            this.pnlIllustration.Size = new System.Drawing.Size(407, 401);
            this.pnlIllustration.TabIndex = 4;
            this.pnlIllustration.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlIllustration_Paint);
            this.pnlIllustration.Resize += new System.EventHandler(this.PnlIllustration_Resize);
            // 
            // lblBrandFooter
            // 
            this.lblBrandFooter.AutoSize = true;
            this.lblBrandFooter.BackColor = System.Drawing.Color.Transparent;
            this.lblBrandFooter.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBrandFooter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblBrandFooter.Location = new System.Drawing.Point(44, 629);
            this.lblBrandFooter.Margin = new System.Windows.Forms.Padding(0);
            this.lblBrandFooter.Name = "lblBrandFooter";
            this.lblBrandFooter.Size = new System.Drawing.Size(193, 15);
            this.lblBrandFooter.TabIndex = 5;
            this.lblBrandFooter.Text = "Güvenli ikinci el taşıt ilan platformu";
            // 
            // pnlLogin
            // 
            this.pnlLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlLogin.Controls.Add(this.tlpLoginContainer);
            this.pnlLogin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLogin.Location = new System.Drawing.Point(495, 0);
            this.pnlLogin.Margin = new System.Windows.Forms.Padding(0);
            this.pnlLogin.Name = "pnlLogin";
            this.pnlLogin.Size = new System.Drawing.Size(605, 680);
            this.pnlLogin.TabIndex = 1;
            // 
            // tlpLoginContainer
            // 
            this.tlpLoginContainer.ColumnCount = 3;
            this.tlpLoginContainer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpLoginContainer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 440F));
            this.tlpLoginContainer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpLoginContainer.Controls.Add(this.pnlCard, 1, 1);
            this.tlpLoginContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpLoginContainer.Location = new System.Drawing.Point(0, 0);
            this.tlpLoginContainer.Margin = new System.Windows.Forms.Padding(0);
            this.tlpLoginContainer.Name = "tlpLoginContainer";
            this.tlpLoginContainer.Padding = new System.Windows.Forms.Padding(20);
            this.tlpLoginContainer.RowCount = 3;
            this.tlpLoginContainer.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpLoginContainer.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpLoginContainer.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpLoginContainer.Size = new System.Drawing.Size(605, 680);
            this.tlpLoginContainer.TabIndex = 0;
            // 
            // pnlCard
            // 
            this.pnlCard.AutoSize = true;
            this.pnlCard.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.Controls.Add(this.tlpForm);
            this.pnlCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard.Location = new System.Drawing.Point(82, 87);
            this.pnlCard.Margin = new System.Windows.Forms.Padding(0);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Padding = new System.Windows.Forms.Padding(40, 38, 40, 34);
            this.pnlCard.Size = new System.Drawing.Size(440, 505);
            this.pnlCard.TabIndex = 0;
            this.pnlCard.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlCard_Paint);
            // 
            // tlpForm
            // 
            this.tlpForm.AutoSize = true;
            this.tlpForm.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpForm.ColumnCount = 1;
            this.tlpForm.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpForm.Controls.Add(this.lblWelcome, 0, 0);
            this.tlpForm.Controls.Add(this.lblDescription, 0, 1);
            this.tlpForm.Controls.Add(this.lblEmail, 0, 2);
            this.tlpForm.Controls.Add(this.pnlEmailInput, 0, 3);
            this.tlpForm.Controls.Add(this.lblPassword, 0, 4);
            this.tlpForm.Controls.Add(this.pnlPasswordInput, 0, 5);
            this.tlpForm.Controls.Add(this.chkShowPassword, 0, 6);
            this.tlpForm.Controls.Add(this.lblValidation, 0, 7);
            this.tlpForm.Controls.Add(this.btnLogin, 0, 8);
            this.tlpForm.Controls.Add(this.pnlDivider, 0, 9);
            this.tlpForm.Controls.Add(this.flpRegister, 0, 10);
            this.tlpForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpForm.Location = new System.Drawing.Point(40, 38);
            this.tlpForm.Margin = new System.Windows.Forms.Padding(0);
            this.tlpForm.Name = "tlpForm";
            this.tlpForm.RowCount = 11;
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpForm.Size = new System.Drawing.Size(360, 433);
            this.tlpForm.TabIndex = 0;
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblWelcome.Location = new System.Drawing.Point(0, 0);
            this.lblWelcome.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(195, 41);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Hoş Geldiniz";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblDescription.Location = new System.Drawing.Point(0, 45);
            this.lblDescription.Margin = new System.Windows.Forms.Padding(0, 0, 0, 24);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(233, 19);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "Hesabınıza giriş yaparak devam edin.";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblEmail.Location = new System.Drawing.Point(0, 88);
            this.lblEmail.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(96, 17);
            this.lblEmail.TabIndex = 2;
            this.lblEmail.Text = "E-posta Adresi";
            // 
            // pnlEmailInput
            // 
            this.pnlEmailInput.BackColor = System.Drawing.Color.White;
            this.pnlEmailInput.Controls.Add(this.txtEmail);
            this.pnlEmailInput.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.pnlEmailInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEmailInput.Location = new System.Drawing.Point(0, 111);
            this.pnlEmailInput.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.pnlEmailInput.Name = "pnlEmailInput";
            this.pnlEmailInput.Padding = new System.Windows.Forms.Padding(12, 11, 12, 11);
            this.pnlEmailInput.Size = new System.Drawing.Size(360, 44);
            this.pnlEmailInput.TabIndex = 3;
            this.pnlEmailInput.Click += new System.EventHandler(this.PnlEmailInput_Click);
            this.pnlEmailInput.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlEmailInput_Paint);
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.White;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.txtEmail.Location = new System.Drawing.Point(12, 11);
            this.txtEmail.MaxLength = 120;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(336, 19);
            this.txtEmail.TabIndex = 0;
            this.txtEmail.TextChanged += new System.EventHandler(this.TxtEmail_TextChanged);
            this.txtEmail.Enter += new System.EventHandler(this.TxtEmail_Enter);
            this.txtEmail.Leave += new System.EventHandler(this.TxtEmail_Leave);
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblPassword.Location = new System.Drawing.Point(0, 171);
            this.lblPassword.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(34, 17);
            this.lblPassword.TabIndex = 4;
            this.lblPassword.Text = "Şifre";
            // 
            // pnlPasswordInput
            // 
            this.pnlPasswordInput.BackColor = System.Drawing.Color.White;
            this.pnlPasswordInput.Controls.Add(this.txtPassword);
            this.pnlPasswordInput.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.pnlPasswordInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPasswordInput.Location = new System.Drawing.Point(0, 194);
            this.pnlPasswordInput.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.pnlPasswordInput.Name = "pnlPasswordInput";
            this.pnlPasswordInput.Padding = new System.Windows.Forms.Padding(12, 11, 12, 11);
            this.pnlPasswordInput.Size = new System.Drawing.Size(360, 44);
            this.pnlPasswordInput.TabIndex = 5;
            this.pnlPasswordInput.Click += new System.EventHandler(this.PnlPasswordInput_Click);
            this.pnlPasswordInput.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlPasswordInput_Paint);
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.White;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.txtPassword.Location = new System.Drawing.Point(12, 11);
            this.txtPassword.MaxLength = 128;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(336, 19);
            this.txtPassword.TabIndex = 1;
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.TextChanged += new System.EventHandler(this.TxtPassword_TextChanged);
            this.txtPassword.Enter += new System.EventHandler(this.TxtPassword_Enter);
            this.txtPassword.Leave += new System.EventHandler(this.TxtPassword_Leave);
            // 
            // chkShowPassword
            // 
            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkShowPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkShowPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.chkShowPassword.Location = new System.Drawing.Point(0, 248);
            this.chkShowPassword.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.Size = new System.Drawing.Size(104, 21);
            this.chkShowPassword.TabIndex = 6;
            this.chkShowPassword.Text = "Şifreyi göster";
            this.chkShowPassword.UseVisualStyleBackColor = true;
            this.chkShowPassword.CheckedChanged += new System.EventHandler(this.ChkShowPassword_CheckedChanged);
            // 
            // lblValidation
            // 
            this.lblValidation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValidation.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblValidation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblValidation.Location = new System.Drawing.Point(0, 281);
            this.lblValidation.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblValidation.Name = "lblValidation";
            this.lblValidation.Size = new System.Drawing.Size(360, 38);
            this.lblValidation.TabIndex = 7;
            this.lblValidation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(0)))));
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(184)))), ((int)(((byte)(0)))));
            this.btnLogin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(202)))), ((int)(((byte)(0)))));
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnLogin.Location = new System.Drawing.Point(0, 329);
            this.btnLogin.Margin = new System.Windows.Forms.Padding(0, 0, 0, 22);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(360, 46);
            this.btnLogin.TabIndex = 8;
            this.btnLogin.Text = "Giriş Yap";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.BtnLogin_Click);
            // 
            // pnlDivider
            // 
            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.pnlDivider.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDivider.Location = new System.Drawing.Point(0, 397);
            this.pnlDivider.Margin = new System.Windows.Forms.Padding(0, 0, 0, 18);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(360, 1);
            this.pnlDivider.TabIndex = 9;
            // 
            // flpRegister
            // 
            this.flpRegister.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.flpRegister.AutoSize = true;
            this.flpRegister.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpRegister.Controls.Add(this.lblRegisterPrompt);
            this.flpRegister.Controls.Add(this.lnkRegister);
            this.flpRegister.Location = new System.Drawing.Point(92, 416);
            this.flpRegister.Margin = new System.Windows.Forms.Padding(0);
            this.flpRegister.Name = "flpRegister";
            this.flpRegister.Size = new System.Drawing.Size(175, 17);
            this.flpRegister.TabIndex = 10;
            this.flpRegister.WrapContents = false;
            // 
            // lblRegisterPrompt
            // 
            this.lblRegisterPrompt.AutoSize = true;
            this.lblRegisterPrompt.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblRegisterPrompt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblRegisterPrompt.Location = new System.Drawing.Point(0, 0);
            this.lblRegisterPrompt.Margin = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.lblRegisterPrompt.Name = "lblRegisterPrompt";
            this.lblRegisterPrompt.Size = new System.Drawing.Size(116, 17);
            this.lblRegisterPrompt.TabIndex = 0;
            this.lblRegisterPrompt.Text = "Hesabınız yok mu?";
            // 
            // lnkRegister
            // 
            this.lnkRegister.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lnkRegister.AutoSize = true;
            this.lnkRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lnkRegister.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lnkRegister.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lnkRegister.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lnkRegister.Location = new System.Drawing.Point(120, 0);
            this.lnkRegister.Margin = new System.Windows.Forms.Padding(0);
            this.lnkRegister.Name = "lnkRegister";
            this.lnkRegister.Size = new System.Drawing.Size(55, 17);
            this.lnkRegister.TabIndex = 1;
            this.lnkRegister.TabStop = true;
            this.lnkRegister.Text = "Kayıt Ol";
            this.lnkRegister.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lnkRegister.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LnkRegister_LinkClicked);
            // 
            // LoginForm
            // 
            this.AcceptButton = this.btnLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1100, 680);
            this.Controls.Add(this.tlpMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.MinimumSize = new System.Drawing.Size(960, 620);
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gaziden - Giriş Yap";
            this.tlpMain.ResumeLayout(false);
            this.pnlBrand.ResumeLayout(false);
            this.tlpBrandContent.ResumeLayout(false);
            this.tlpBrandContent.PerformLayout();
            this.pnlLogin.ResumeLayout(false);
            this.tlpLoginContainer.ResumeLayout(false);
            this.tlpLoginContainer.PerformLayout();
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.tlpForm.ResumeLayout(false);
            this.tlpForm.PerformLayout();
            this.pnlEmailInput.ResumeLayout(false);
            this.pnlEmailInput.PerformLayout();
            this.pnlPasswordInput.ResumeLayout(false);
            this.pnlPasswordInput.PerformLayout();
            this.flpRegister.ResumeLayout(false);
            this.flpRegister.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.Panel pnlBrand;
        private System.Windows.Forms.TableLayoutPanel tlpBrandContent;
        private System.Windows.Forms.Panel pnlBrandAccent;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblBrandSubtitle;
        private System.Windows.Forms.Label lblSlogan;
        private System.Windows.Forms.Panel pnlIllustration;
        private System.Windows.Forms.Label lblBrandFooter;
        private System.Windows.Forms.Panel pnlLogin;
        private System.Windows.Forms.TableLayoutPanel tlpLoginContainer;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.TableLayoutPanel tlpForm;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Panel pnlEmailInput;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Panel pnlPasswordInput;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Label lblValidation;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Panel pnlDivider;
        private System.Windows.Forms.FlowLayoutPanel flpRegister;
        private System.Windows.Forms.Label lblRegisterPrompt;
        private System.Windows.Forms.LinkLabel lnkRegister;
    }
}
