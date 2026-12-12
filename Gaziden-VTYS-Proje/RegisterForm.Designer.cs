namespace Gaziden_VTYS_Proje
{
    partial class RegisterForm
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
            this.pnlRegister = new System.Windows.Forms.Panel();
            this.tlpRegisterContainer = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.tlpForm = new System.Windows.Forms.TableLayoutPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.tlpNameRow = new System.Windows.Forms.TableLayoutPanel();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.lblLastName = new System.Windows.Forms.Label();
            this.pnlFirstNameInput = new System.Windows.Forms.Panel();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.pnlLastNameInput = new System.Windows.Forms.Panel();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.pnlEmailInput = new System.Windows.Forms.Panel();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.pnlPhoneInput = new System.Windows.Forms.Panel();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.pnlPasswordInput = new System.Windows.Forms.Panel();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblPasswordHint = new System.Windows.Forms.Label();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.pnlConfirmPasswordInput = new System.Windows.Forms.Panel();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.lblValidation = new System.Windows.Forms.Label();
            this.btnRegister = new System.Windows.Forms.Button();
            this.pnlDivider = new System.Windows.Forms.Panel();
            this.flpLogin = new System.Windows.Forms.FlowLayoutPanel();
            this.lblLoginPrompt = new System.Windows.Forms.Label();
            this.lnkLogin = new System.Windows.Forms.LinkLabel();
            this.tlpMain.SuspendLayout();
            this.pnlBrand.SuspendLayout();
            this.tlpBrandContent.SuspendLayout();
            this.pnlRegister.SuspendLayout();
            this.tlpRegisterContainer.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.tlpForm.SuspendLayout();
            this.tlpNameRow.SuspendLayout();
            this.pnlFirstNameInput.SuspendLayout();
            this.pnlLastNameInput.SuspendLayout();
            this.pnlEmailInput.SuspendLayout();
            this.pnlPhoneInput.SuspendLayout();
            this.pnlPasswordInput.SuspendLayout();
            this.pnlConfirmPasswordInput.SuspendLayout();
            this.flpLogin.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpMain
            // 
            this.tlpMain.ColumnCount = 2;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlpMain.Controls.Add(this.pnlBrand, 0, 0);
            this.tlpMain.Controls.Add(this.pnlRegister, 1, 0);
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
            this.lblSlogan.Size = new System.Drawing.Size(266, 20);
            this.lblSlogan.TabIndex = 3;
            this.lblSlogan.Text = "Yeni aracınıza bir adım daha yakınsınız.";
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
            // pnlRegister
            // 
            this.pnlRegister.AutoScroll = true;
            this.pnlRegister.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlRegister.Controls.Add(this.tlpRegisterContainer);
            this.pnlRegister.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRegister.Location = new System.Drawing.Point(495, 0);
            this.pnlRegister.Margin = new System.Windows.Forms.Padding(0);
            this.pnlRegister.Name = "pnlRegister";
            this.pnlRegister.Size = new System.Drawing.Size(605, 680);
            this.pnlRegister.TabIndex = 1;
            this.pnlRegister.Resize += new System.EventHandler(this.PnlRegister_Resize);
            // 
            // tlpRegisterContainer
            // 
            this.tlpRegisterContainer.AutoSize = true;
            this.tlpRegisterContainer.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpRegisterContainer.ColumnCount = 3;
            this.tlpRegisterContainer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRegisterContainer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 470F));
            this.tlpRegisterContainer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRegisterContainer.Controls.Add(this.pnlCard, 1, 1);
            this.tlpRegisterContainer.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpRegisterContainer.Location = new System.Drawing.Point(0, 0);
            this.tlpRegisterContainer.Margin = new System.Windows.Forms.Padding(0);
            this.tlpRegisterContainer.MinimumSize = new System.Drawing.Size(0, 680);
            this.tlpRegisterContainer.Name = "tlpRegisterContainer";
            this.tlpRegisterContainer.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.tlpRegisterContainer.RowCount = 3;
            this.tlpRegisterContainer.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRegisterContainer.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpRegisterContainer.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpRegisterContainer.Size = new System.Drawing.Size(605, 680);
            this.tlpRegisterContainer.TabIndex = 0;
            // 
            // pnlCard
            // 
            this.pnlCard.AutoSize = true;
            this.pnlCard.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.Controls.Add(this.tlpForm);
            this.pnlCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard.Location = new System.Drawing.Point(67, 35);
            this.pnlCard.Margin = new System.Windows.Forms.Padding(0);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Padding = new System.Windows.Forms.Padding(36, 22, 36, 18);
            this.pnlCard.Size = new System.Drawing.Size(470, 609);
            this.pnlCard.TabIndex = 0;
            this.pnlCard.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlCard_Paint);
            // 
            // tlpForm
            // 
            this.tlpForm.AutoSize = true;
            this.tlpForm.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpForm.ColumnCount = 1;
            this.tlpForm.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpForm.Controls.Add(this.lblTitle, 0, 0);
            this.tlpForm.Controls.Add(this.lblDescription, 0, 1);
            this.tlpForm.Controls.Add(this.tlpNameRow, 0, 2);
            this.tlpForm.Controls.Add(this.lblEmail, 0, 3);
            this.tlpForm.Controls.Add(this.pnlEmailInput, 0, 4);
            this.tlpForm.Controls.Add(this.lblPhone, 0, 5);
            this.tlpForm.Controls.Add(this.pnlPhoneInput, 0, 6);
            this.tlpForm.Controls.Add(this.lblPassword, 0, 7);
            this.tlpForm.Controls.Add(this.pnlPasswordInput, 0, 8);
            this.tlpForm.Controls.Add(this.lblPasswordHint, 0, 9);
            this.tlpForm.Controls.Add(this.lblConfirmPassword, 0, 10);
            this.tlpForm.Controls.Add(this.pnlConfirmPasswordInput, 0, 11);
            this.tlpForm.Controls.Add(this.chkShowPassword, 0, 12);
            this.tlpForm.Controls.Add(this.lblValidation, 0, 13);
            this.tlpForm.Controls.Add(this.btnRegister, 0, 14);
            this.tlpForm.Controls.Add(this.pnlDivider, 0, 15);
            this.tlpForm.Controls.Add(this.flpLogin, 0, 16);
            this.tlpForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpForm.Location = new System.Drawing.Point(36, 22);
            this.tlpForm.Margin = new System.Windows.Forms.Padding(0);
            this.tlpForm.Name = "tlpForm";
            this.tlpForm.RowCount = 17;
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
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpForm.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpForm.Size = new System.Drawing.Size(398, 569);
            this.tlpForm.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(198, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Hesap Oluştur";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblDescription.Location = new System.Drawing.Point(0, 39);
            this.lblDescription.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(319, 17);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "Gaziden\'e katılın, aracınızı keşfedin veya satışa çıkarın.";
            // 
            // tlpNameRow
            // 
            this.tlpNameRow.AutoSize = true;
            this.tlpNameRow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpNameRow.ColumnCount = 2;
            this.tlpNameRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpNameRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpNameRow.Controls.Add(this.lblFirstName, 0, 0);
            this.tlpNameRow.Controls.Add(this.lblLastName, 1, 0);
            this.tlpNameRow.Controls.Add(this.pnlFirstNameInput, 0, 1);
            this.tlpNameRow.Controls.Add(this.pnlLastNameInput, 1, 1);
            this.tlpNameRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpNameRow.Location = new System.Drawing.Point(0, 66);
            this.tlpNameRow.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.tlpNameRow.Name = "tlpNameRow";
            this.tlpNameRow.RowCount = 2;
            this.tlpNameRow.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpNameRow.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpNameRow.Size = new System.Drawing.Size(398, 61);
            this.tlpNameRow.TabIndex = 2;
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblFirstName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblFirstName.Location = new System.Drawing.Point(0, 0);
            this.lblFirstName.Margin = new System.Windows.Forms.Padding(0, 0, 6, 4);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(25, 17);
            this.lblFirstName.TabIndex = 0;
            this.lblFirstName.Text = "Ad";
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblLastName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblLastName.Location = new System.Drawing.Point(205, 0);
            this.lblLastName.Margin = new System.Windows.Forms.Padding(6, 0, 0, 4);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new System.Drawing.Size(45, 17);
            this.lblLastName.TabIndex = 2;
            this.lblLastName.Text = "Soyad";
            // 
            // pnlFirstNameInput
            // 
            this.pnlFirstNameInput.BackColor = System.Drawing.Color.White;
            this.pnlFirstNameInput.Controls.Add(this.txtFirstName);
            this.pnlFirstNameInput.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.pnlFirstNameInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFirstNameInput.Location = new System.Drawing.Point(0, 21);
            this.pnlFirstNameInput.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.pnlFirstNameInput.Name = "pnlFirstNameInput";
            this.pnlFirstNameInput.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.pnlFirstNameInput.Size = new System.Drawing.Size(193, 40);
            this.pnlFirstNameInput.TabIndex = 1;
            this.pnlFirstNameInput.Click += new System.EventHandler(this.PnlFirstNameInput_Click);
            this.pnlFirstNameInput.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlFirstNameInput_Paint);
            // 
            // txtFirstName
            // 
            this.txtFirstName.BackColor = System.Drawing.Color.White;
            this.txtFirstName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFirstName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtFirstName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtFirstName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.txtFirstName.Location = new System.Drawing.Point(12, 10);
            this.txtFirstName.MaxLength = 50;
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(169, 18);
            this.txtFirstName.TabIndex = 0;
            this.txtFirstName.TextChanged += new System.EventHandler(this.TxtFirstName_TextChanged);
            this.txtFirstName.Enter += new System.EventHandler(this.TxtFirstName_Enter);
            this.txtFirstName.Leave += new System.EventHandler(this.TxtFirstName_Leave);
            // 
            // pnlLastNameInput
            // 
            this.pnlLastNameInput.BackColor = System.Drawing.Color.White;
            this.pnlLastNameInput.Controls.Add(this.txtLastName);
            this.pnlLastNameInput.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.pnlLastNameInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLastNameInput.Location = new System.Drawing.Point(205, 21);
            this.pnlLastNameInput.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.pnlLastNameInput.Name = "pnlLastNameInput";
            this.pnlLastNameInput.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.pnlLastNameInput.Size = new System.Drawing.Size(193, 40);
            this.pnlLastNameInput.TabIndex = 3;
            this.pnlLastNameInput.Click += new System.EventHandler(this.PnlLastNameInput_Click);
            this.pnlLastNameInput.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlLastNameInput_Paint);
            // 
            // txtLastName
            // 
            this.txtLastName.BackColor = System.Drawing.Color.White;
            this.txtLastName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLastName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLastName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtLastName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.txtLastName.Location = new System.Drawing.Point(12, 10);
            this.txtLastName.MaxLength = 50;
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(169, 18);
            this.txtLastName.TabIndex = 0;
            this.txtLastName.TextChanged += new System.EventHandler(this.TxtLastName_TextChanged);
            this.txtLastName.Enter += new System.EventHandler(this.TxtLastName_Enter);
            this.txtLastName.Leave += new System.EventHandler(this.TxtLastName_Leave);
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblEmail.Location = new System.Drawing.Point(0, 135);
            this.lblEmail.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(96, 17);
            this.lblEmail.TabIndex = 3;
            this.lblEmail.Text = "E-posta Adresi";
            // 
            // pnlEmailInput
            // 
            this.pnlEmailInput.BackColor = System.Drawing.Color.White;
            this.pnlEmailInput.Controls.Add(this.txtEmail);
            this.pnlEmailInput.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.pnlEmailInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEmailInput.Location = new System.Drawing.Point(0, 156);
            this.pnlEmailInput.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.pnlEmailInput.Name = "pnlEmailInput";
            this.pnlEmailInput.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.pnlEmailInput.Size = new System.Drawing.Size(398, 40);
            this.pnlEmailInput.TabIndex = 4;
            this.pnlEmailInput.Click += new System.EventHandler(this.PnlEmailInput_Click);
            this.pnlEmailInput.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlEmailInput_Paint);
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.White;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.txtEmail.Location = new System.Drawing.Point(12, 10);
            this.txtEmail.MaxLength = 254;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(374, 18);
            this.txtEmail.TabIndex = 0;
            this.txtEmail.TextChanged += new System.EventHandler(this.TxtEmail_TextChanged);
            this.txtEmail.Enter += new System.EventHandler(this.TxtEmail_Enter);
            this.txtEmail.Leave += new System.EventHandler(this.TxtEmail_Leave);
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblPhone.Location = new System.Drawing.Point(0, 204);
            this.lblPhone.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(113, 17);
            this.lblPhone.TabIndex = 5;
            this.lblPhone.Text = "Telefon Numarası";
            // 
            // pnlPhoneInput
            // 
            this.pnlPhoneInput.BackColor = System.Drawing.Color.White;
            this.pnlPhoneInput.Controls.Add(this.txtPhone);
            this.pnlPhoneInput.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.pnlPhoneInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPhoneInput.Location = new System.Drawing.Point(0, 225);
            this.pnlPhoneInput.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.pnlPhoneInput.Name = "pnlPhoneInput";
            this.pnlPhoneInput.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.pnlPhoneInput.Size = new System.Drawing.Size(398, 40);
            this.pnlPhoneInput.TabIndex = 6;
            this.pnlPhoneInput.Click += new System.EventHandler(this.PnlPhoneInput_Click);
            this.pnlPhoneInput.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlPhoneInput_Paint);
            // 
            // txtPhone
            // 
            this.txtPhone.BackColor = System.Drawing.Color.White;
            this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPhone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.txtPhone.Location = new System.Drawing.Point(12, 10);
            this.txtPhone.MaxLength = 20;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(374, 18);
            this.txtPhone.TabIndex = 0;
            this.txtPhone.TextChanged += new System.EventHandler(this.TxtPhone_TextChanged);
            this.txtPhone.Enter += new System.EventHandler(this.TxtPhone_Enter);
            this.txtPhone.Leave += new System.EventHandler(this.TxtPhone_Leave);
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblPassword.Location = new System.Drawing.Point(0, 273);
            this.lblPassword.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(34, 17);
            this.lblPassword.TabIndex = 7;
            this.lblPassword.Text = "Şifre";
            // 
            // pnlPasswordInput
            // 
            this.pnlPasswordInput.BackColor = System.Drawing.Color.White;
            this.pnlPasswordInput.Controls.Add(this.txtPassword);
            this.pnlPasswordInput.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.pnlPasswordInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPasswordInput.Location = new System.Drawing.Point(0, 294);
            this.pnlPasswordInput.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.pnlPasswordInput.Name = "pnlPasswordInput";
            this.pnlPasswordInput.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.pnlPasswordInput.Size = new System.Drawing.Size(398, 40);
            this.pnlPasswordInput.TabIndex = 8;
            this.pnlPasswordInput.Click += new System.EventHandler(this.PnlPasswordInput_Click);
            this.pnlPasswordInput.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlPasswordInput_Paint);
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.White;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.txtPassword.Location = new System.Drawing.Point(12, 10);
            this.txtPassword.MaxLength = 128;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(374, 18);
            this.txtPassword.TabIndex = 0;
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.TextChanged += new System.EventHandler(this.TxtPassword_TextChanged);
            this.txtPassword.Enter += new System.EventHandler(this.TxtPassword_Enter);
            this.txtPassword.Leave += new System.EventHandler(this.TxtPassword_Leave);
            // 
            // lblPasswordHint
            // 
            this.lblPasswordHint.AutoSize = true;
            this.lblPasswordHint.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPasswordHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblPasswordHint.Location = new System.Drawing.Point(0, 338);
            this.lblPasswordHint.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.lblPasswordHint.Name = "lblPasswordHint";
            this.lblPasswordHint.Size = new System.Drawing.Size(318, 13);
            this.lblPasswordHint.TabIndex = 9;
            this.lblPasswordHint.Text = "En az 8 karakter; büyük harf, küçük harf ve rakam içermelidir.";
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblConfirmPassword.Location = new System.Drawing.Point(0, 357);
            this.lblConfirmPassword.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(75, 17);
            this.lblConfirmPassword.TabIndex = 10;
            this.lblConfirmPassword.Text = "Şifre Tekrar";
            // 
            // pnlConfirmPasswordInput
            // 
            this.pnlConfirmPasswordInput.BackColor = System.Drawing.Color.White;
            this.pnlConfirmPasswordInput.Controls.Add(this.txtConfirmPassword);
            this.pnlConfirmPasswordInput.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.pnlConfirmPasswordInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlConfirmPasswordInput.Location = new System.Drawing.Point(0, 378);
            this.pnlConfirmPasswordInput.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.pnlConfirmPasswordInput.Name = "pnlConfirmPasswordInput";
            this.pnlConfirmPasswordInput.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.pnlConfirmPasswordInput.Size = new System.Drawing.Size(398, 40);
            this.pnlConfirmPasswordInput.TabIndex = 11;
            this.pnlConfirmPasswordInput.Click += new System.EventHandler(this.PnlConfirmPasswordInput_Click);
            this.pnlConfirmPasswordInput.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlConfirmPasswordInput_Paint);
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.BackColor = System.Drawing.Color.White;
            this.txtConfirmPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtConfirmPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.txtConfirmPassword.Location = new System.Drawing.Point(12, 10);
            this.txtConfirmPassword.MaxLength = 128;
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.Size = new System.Drawing.Size(374, 18);
            this.txtConfirmPassword.TabIndex = 0;
            this.txtConfirmPassword.UseSystemPasswordChar = true;
            this.txtConfirmPassword.TextChanged += new System.EventHandler(this.TxtConfirmPassword_TextChanged);
            this.txtConfirmPassword.Enter += new System.EventHandler(this.TxtConfirmPassword_Enter);
            this.txtConfirmPassword.Leave += new System.EventHandler(this.TxtConfirmPassword_Leave);
            // 
            // chkShowPassword
            // 
            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkShowPassword.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.chkShowPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.chkShowPassword.Location = new System.Drawing.Point(0, 426);
            this.chkShowPassword.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.Size = new System.Drawing.Size(113, 21);
            this.chkShowPassword.TabIndex = 12;
            this.chkShowPassword.Text = "Şifreleri göster";
            this.chkShowPassword.UseVisualStyleBackColor = true;
            this.chkShowPassword.CheckedChanged += new System.EventHandler(this.ChkShowPassword_CheckedChanged);
            // 
            // lblValidation
            // 
            this.lblValidation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValidation.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblValidation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblValidation.Location = new System.Drawing.Point(0, 453);
            this.lblValidation.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.lblValidation.Name = "lblValidation";
            this.lblValidation.Size = new System.Drawing.Size(398, 30);
            this.lblValidation.TabIndex = 13;
            this.lblValidation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnRegister
            // 
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(0)))));
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(184)))), ((int)(((byte)(0)))));
            this.btnRegister.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(202)))), ((int)(((byte)(0)))));
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnRegister.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnRegister.Location = new System.Drawing.Point(0, 489);
            this.btnRegister.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(398, 42);
            this.btnRegister.TabIndex = 14;
            this.btnRegister.Text = "Kayıt Ol";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.BtnRegister_Click);
            // 
            // pnlDivider
            // 
            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.pnlDivider.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDivider.Location = new System.Drawing.Point(0, 541);
            this.pnlDivider.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(398, 1);
            this.pnlDivider.TabIndex = 15;
            // 
            // flpLogin
            // 
            this.flpLogin.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.flpLogin.AutoSize = true;
            this.flpLogin.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpLogin.Controls.Add(this.lblLoginPrompt);
            this.flpLogin.Controls.Add(this.lnkLogin);
            this.flpLogin.Location = new System.Drawing.Point(95, 552);
            this.flpLogin.Margin = new System.Windows.Forms.Padding(0);
            this.flpLogin.Name = "flpLogin";
            this.flpLogin.Size = new System.Drawing.Size(208, 17);
            this.flpLogin.TabIndex = 16;
            this.flpLogin.WrapContents = false;
            // 
            // lblLoginPrompt
            // 
            this.lblLoginPrompt.AutoSize = true;
            this.lblLoginPrompt.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblLoginPrompt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblLoginPrompt.Location = new System.Drawing.Point(0, 0);
            this.lblLoginPrompt.Margin = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.lblLoginPrompt.Name = "lblLoginPrompt";
            this.lblLoginPrompt.Size = new System.Drawing.Size(144, 17);
            this.lblLoginPrompt.TabIndex = 0;
            this.lblLoginPrompt.Text = "Zaten hesabınız var mı?";
            // 
            // lnkLogin
            // 
            this.lnkLogin.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lnkLogin.AutoSize = true;
            this.lnkLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lnkLogin.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lnkLogin.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lnkLogin.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lnkLogin.Location = new System.Drawing.Point(148, 0);
            this.lnkLogin.Margin = new System.Windows.Forms.Padding(0);
            this.lnkLogin.Name = "lnkLogin";
            this.lnkLogin.Size = new System.Drawing.Size(60, 17);
            this.lnkLogin.TabIndex = 1;
            this.lnkLogin.TabStop = true;
            this.lnkLogin.Text = "Giriş Yap";
            this.lnkLogin.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lnkLogin.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LnkLogin_LinkClicked);
            // 
            // RegisterForm
            // 
            this.AcceptButton = this.btnRegister;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1100, 680);
            this.Controls.Add(this.tlpMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.MinimumSize = new System.Drawing.Size(960, 620);
            this.Name = "RegisterForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gaziden - Hesap Oluştur";
            this.tlpMain.ResumeLayout(false);
            this.pnlBrand.ResumeLayout(false);
            this.tlpBrandContent.ResumeLayout(false);
            this.tlpBrandContent.PerformLayout();
            this.pnlRegister.ResumeLayout(false);
            this.pnlRegister.PerformLayout();
            this.tlpRegisterContainer.ResumeLayout(false);
            this.tlpRegisterContainer.PerformLayout();
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.tlpForm.ResumeLayout(false);
            this.tlpForm.PerformLayout();
            this.tlpNameRow.ResumeLayout(false);
            this.tlpNameRow.PerformLayout();
            this.pnlFirstNameInput.ResumeLayout(false);
            this.pnlFirstNameInput.PerformLayout();
            this.pnlLastNameInput.ResumeLayout(false);
            this.pnlLastNameInput.PerformLayout();
            this.pnlEmailInput.ResumeLayout(false);
            this.pnlEmailInput.PerformLayout();
            this.pnlPhoneInput.ResumeLayout(false);
            this.pnlPhoneInput.PerformLayout();
            this.pnlPasswordInput.ResumeLayout(false);
            this.pnlPasswordInput.PerformLayout();
            this.pnlConfirmPasswordInput.ResumeLayout(false);
            this.pnlConfirmPasswordInput.PerformLayout();
            this.flpLogin.ResumeLayout(false);
            this.flpLogin.PerformLayout();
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
        private System.Windows.Forms.Panel pnlRegister;
        private System.Windows.Forms.TableLayoutPanel tlpRegisterContainer;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.TableLayoutPanel tlpForm;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TableLayoutPanel tlpNameRow;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.Panel pnlFirstNameInput;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Panel pnlLastNameInput;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Panel pnlEmailInput;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Panel pnlPhoneInput;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Panel pnlPasswordInput;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblPasswordHint;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.Panel pnlConfirmPasswordInput;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Label lblValidation;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Panel pnlDivider;
        private System.Windows.Forms.FlowLayoutPanel flpLogin;
        private System.Windows.Forms.Label lblLoginPrompt;
        private System.Windows.Forms.LinkLabel lnkLogin;
    }
}
