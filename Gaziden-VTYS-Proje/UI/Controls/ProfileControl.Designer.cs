namespace Gaziden_VTYS_Proje.UI.Controls
{
    partial class ProfileControl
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
            if (disposing)
            {
                ClearPasswordFields();
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        #region Bileşen Tasarımcısı tarafından üretilen kod

        /// <summary> 
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        /// içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlScrollHost = new System.Windows.Forms.Panel();
            this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblHeaderBadge = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlStatistics = new System.Windows.Forms.Panel();
            this.tlpStats = new System.Windows.Forms.TableLayoutPanel();
            this.pnlStatTotal = new System.Windows.Forms.Panel();
            this.lblTotalListings = new System.Windows.Forms.Label();
            this.lblStatTotalCaption = new System.Windows.Forms.Label();
            this.pnlStatActive = new System.Windows.Forms.Panel();
            this.lblActiveListings = new System.Windows.Forms.Label();
            this.lblStatActiveCaption = new System.Windows.Forms.Label();
            this.pnlStatSold = new System.Windows.Forms.Panel();
            this.lblSoldListings = new System.Windows.Forms.Label();
            this.lblStatSoldCaption = new System.Windows.Forms.Label();
            this.pnlStatFavorites = new System.Windows.Forms.Panel();
            this.lblFavoriteCount = new System.Windows.Forms.Label();
            this.lblStatFavCaption = new System.Windows.Forms.Label();
            this.tlpBody = new System.Windows.Forms.TableLayoutPanel();
            this.pnlProfileSummary = new System.Windows.Forms.Panel();
            this.tlpSummaryStack = new System.Windows.Forms.TableLayoutPanel();
            this.picAvatar = new System.Windows.Forms.PictureBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblEmailSummary = new System.Windows.Forms.Label();
            this.pnlSummaryDivider = new System.Windows.Forms.Panel();
            this.lblRole = new System.Windows.Forms.Label();
            this.lblMembershipDate = new System.Windows.Forms.Label();
            this.lblAccountStatus = new System.Windows.Forms.Label();
            this.tlpRightPanels = new System.Windows.Forms.TableLayoutPanel();
            this.pnlPersonalInformation = new System.Windows.Forms.Panel();
            this.pnlPersonalHeader = new System.Windows.Forms.Panel();
            this.lblPersonalTitle = new System.Windows.Forms.Label();
            this.btnEditProfile = new System.Windows.Forms.Button();
            this.tlpPersonalFields = new System.Windows.Forms.TableLayoutPanel();
            this.txtUserId = new System.Windows.Forms.TextBox();
            this.txtRoleReadOnly = new System.Windows.Forms.TextBox();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtMembershipReadOnly = new System.Windows.Forms.TextBox();
            this.pnlPersonalFooter = new System.Windows.Forms.Panel();
            this.lblProfileValidation = new System.Windows.Forms.Label();
            this.flpProfileActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSaveProfile = new System.Windows.Forms.Button();
            this.btnCancelEdit = new System.Windows.Forms.Button();
            this.pnlSecurity = new System.Windows.Forms.Panel();
            this.lblSecurityTitle = new System.Windows.Forms.Label();
            this.lblSecuritySubtitle = new System.Windows.Forms.Label();
            this.tlpSecurityFields = new System.Windows.Forms.TableLayoutPanel();
            this.txtCurrentPassword = new System.Windows.Forms.TextBox();
            this.txtNewPassword = new System.Windows.Forms.TextBox();
            this.txtConfirmNewPassword = new System.Windows.Forms.TextBox();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.pnlSecurityFooter = new System.Windows.Forms.Panel();
            this.lblSecurityValidation = new System.Windows.Forms.Label();
            this.btnChangePassword = new System.Windows.Forms.Button();
            this.pnlScrollHost.SuspendLayout();
            this.tlpRoot.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlStatistics.SuspendLayout();
            this.tlpStats.SuspendLayout();
            this.pnlStatTotal.SuspendLayout();
            this.pnlStatActive.SuspendLayout();
            this.pnlStatSold.SuspendLayout();
            this.pnlStatFavorites.SuspendLayout();
            this.tlpBody.SuspendLayout();
            this.pnlProfileSummary.SuspendLayout();
            this.tlpSummaryStack.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAvatar)).BeginInit();
            this.tlpRightPanels.SuspendLayout();
            this.pnlPersonalInformation.SuspendLayout();
            this.pnlPersonalHeader.SuspendLayout();
            this.pnlPersonalFooter.SuspendLayout();
            this.flpProfileActions.SuspendLayout();
            this.pnlSecurity.SuspendLayout();
            this.pnlSecurityFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlScrollHost
            // 
            this.pnlScrollHost.AutoScroll = true;
            this.pnlScrollHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlScrollHost.Controls.Add(this.tlpRoot);
            this.pnlScrollHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlScrollHost.Location = new System.Drawing.Point(0, 0);
            this.pnlScrollHost.Name = "pnlScrollHost";
            this.pnlScrollHost.Padding = new System.Windows.Forms.Padding(20, 16, 20, 24);
            this.pnlScrollHost.Size = new System.Drawing.Size(1160, 780);
            this.pnlScrollHost.TabIndex = 0;
            // 
            // tlpRoot
            // 
            this.tlpRoot.AutoSize = true;
            this.tlpRoot.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Controls.Add(this.pnlHeader, 0, 0);
            this.tlpRoot.Controls.Add(this.pnlStatistics, 0, 1);
            this.tlpRoot.Controls.Add(this.tlpBody, 0, 2);
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpRoot.Location = new System.Drawing.Point(20, 16);
            this.tlpRoot.Margin = new System.Windows.Forms.Padding(0);
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.RowCount = 3;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpRoot.Size = new System.Drawing.Size(1120, 820);
            this.tlpRoot.TabIndex = 0;
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblHeaderBadge);
            this.pnlHeader.Controls.Add(this.lblDescription);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1120, 56);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(98, 31);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Profilim";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblDescription.Location = new System.Drawing.Point(2, 33);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(276, 17);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "Kişisel bilgilerinizi ve hesap ayarlarınızı yönetin.";
            // 
            // lblHeaderBadge
            // 
            this.lblHeaderBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHeaderBadge.AutoSize = true;
            this.lblHeaderBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblHeaderBadge.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblHeaderBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(0)))));
            this.lblHeaderBadge.Location = new System.Drawing.Point(940, 10);
            this.lblHeaderBadge.Name = "lblHeaderBadge";
            this.lblHeaderBadge.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            this.lblHeaderBadge.Size = new System.Drawing.Size(180, 23);
            this.lblHeaderBadge.TabIndex = 2;
            this.lblHeaderBadge.Text = "";
            this.lblHeaderBadge.Visible = false;
            // 
            // pnlStatistics
            // 
            this.pnlStatistics.Controls.Add(this.tlpStats);
            this.pnlStatistics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStatistics.Location = new System.Drawing.Point(0, 68);
            this.pnlStatistics.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.pnlStatistics.Name = "pnlStatistics";
            this.pnlStatistics.Size = new System.Drawing.Size(1120, 84);
            this.pnlStatistics.TabIndex = 1;
            // 
            // tlpStats
            // 
            this.tlpStats.ColumnCount = 4;
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStats.Controls.Add(this.pnlStatTotal, 0, 0);
            this.tlpStats.Controls.Add(this.pnlStatActive, 1, 0);
            this.tlpStats.Controls.Add(this.pnlStatSold, 2, 0);
            this.tlpStats.Controls.Add(this.pnlStatFavorites, 3, 0);
            this.tlpStats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpStats.Location = new System.Drawing.Point(0, 0);
            this.tlpStats.Margin = new System.Windows.Forms.Padding(0);
            this.tlpStats.Name = "tlpStats";
            this.tlpStats.RowCount = 1;
            this.tlpStats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpStats.Size = new System.Drawing.Size(1120, 84);
            this.tlpStats.TabIndex = 0;
            // 
            // pnlStatTotal
            // 
            this.pnlStatTotal.BackColor = System.Drawing.Color.White;
            this.pnlStatTotal.Controls.Add(this.lblTotalListings);
            this.pnlStatTotal.Controls.Add(this.lblStatTotalCaption);
            this.pnlStatTotal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlStatTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStatTotal.Location = new System.Drawing.Point(0, 0);
            this.pnlStatTotal.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlStatTotal.Name = "pnlStatTotal";
            this.pnlStatTotal.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.pnlStatTotal.Size = new System.Drawing.Size(268, 84);
            this.pnlStatTotal.TabIndex = 0;
            this.pnlStatTotal.Click += new System.EventHandler(this.StatTotal_Click);
            this.pnlStatTotal.Paint += new System.Windows.Forms.PaintEventHandler(this.CardBorder_Paint);
            // 
            // lblStatTotalCaption
            // 
            this.lblStatTotalCaption.AutoSize = true;
            this.lblStatTotalCaption.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblStatTotalCaption.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStatTotalCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 8.75F, System.Drawing.FontStyle.Bold);
            this.lblStatTotalCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblStatTotalCaption.Location = new System.Drawing.Point(16, 10);
            this.lblStatTotalCaption.Name = "lblStatTotalCaption";
            this.lblStatTotalCaption.Size = new System.Drawing.Size(70, 15);
            this.lblStatTotalCaption.TabIndex = 0;
            this.lblStatTotalCaption.Text = "Toplam İlan";
            this.lblStatTotalCaption.Click += new System.EventHandler(this.StatTotal_Click);
            // 
            // lblTotalListings
            // 
            this.lblTotalListings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblTotalListings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalListings.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblTotalListings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblTotalListings.Location = new System.Drawing.Point(16, 25);
            this.lblTotalListings.Name = "lblTotalListings";
            this.lblTotalListings.Size = new System.Drawing.Size(236, 49);
            this.lblTotalListings.TabIndex = 1;
            this.lblTotalListings.Text = "0";
            this.lblTotalListings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTotalListings.Click += new System.EventHandler(this.StatTotal_Click);
            // 
            // pnlStatActive
            // 
            this.pnlStatActive.BackColor = System.Drawing.Color.White;
            this.pnlStatActive.Controls.Add(this.lblActiveListings);
            this.pnlStatActive.Controls.Add(this.lblStatActiveCaption);
            this.pnlStatActive.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlStatActive.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStatActive.Location = new System.Drawing.Point(280, 0);
            this.pnlStatActive.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlStatActive.Name = "pnlStatActive";
            this.pnlStatActive.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.pnlStatActive.Size = new System.Drawing.Size(268, 84);
            this.pnlStatActive.TabIndex = 1;
            this.pnlStatActive.Click += new System.EventHandler(this.StatActive_Click);
            this.pnlStatActive.Paint += new System.Windows.Forms.PaintEventHandler(this.CardBorder_Paint);
            // 
            // lblStatActiveCaption
            // 
            this.lblStatActiveCaption.AutoSize = true;
            this.lblStatActiveCaption.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblStatActiveCaption.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStatActiveCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 8.75F, System.Drawing.FontStyle.Bold);
            this.lblStatActiveCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblStatActiveCaption.Location = new System.Drawing.Point(16, 10);
            this.lblStatActiveCaption.Name = "lblStatActiveCaption";
            this.lblStatActiveCaption.Size = new System.Drawing.Size(58, 15);
            this.lblStatActiveCaption.TabIndex = 0;
            this.lblStatActiveCaption.Text = "Aktif İlan";
            this.lblStatActiveCaption.Click += new System.EventHandler(this.StatActive_Click);
            // 
            // lblActiveListings
            // 
            this.lblActiveListings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblActiveListings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblActiveListings.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblActiveListings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.lblActiveListings.Location = new System.Drawing.Point(16, 25);
            this.lblActiveListings.Name = "lblActiveListings";
            this.lblActiveListings.Size = new System.Drawing.Size(236, 49);
            this.lblActiveListings.TabIndex = 1;
            this.lblActiveListings.Text = "0";
            this.lblActiveListings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblActiveListings.Click += new System.EventHandler(this.StatActive_Click);
            // 
            // pnlStatSold
            // 
            this.pnlStatSold.BackColor = System.Drawing.Color.White;
            this.pnlStatSold.Controls.Add(this.lblSoldListings);
            this.pnlStatSold.Controls.Add(this.lblStatSoldCaption);
            this.pnlStatSold.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlStatSold.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStatSold.Location = new System.Drawing.Point(560, 0);
            this.pnlStatSold.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlStatSold.Name = "pnlStatSold";
            this.pnlStatSold.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.pnlStatSold.Size = new System.Drawing.Size(268, 84);
            this.pnlStatSold.TabIndex = 2;
            this.pnlStatSold.Click += new System.EventHandler(this.StatSold_Click);
            this.pnlStatSold.Paint += new System.Windows.Forms.PaintEventHandler(this.CardBorder_Paint);
            // 
            // lblStatSoldCaption
            // 
            this.lblStatSoldCaption.AutoSize = true;
            this.lblStatSoldCaption.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblStatSoldCaption.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStatSoldCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 8.75F, System.Drawing.FontStyle.Bold);
            this.lblStatSoldCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblStatSoldCaption.Location = new System.Drawing.Point(16, 10);
            this.lblStatSoldCaption.Name = "lblStatSoldCaption";
            this.lblStatSoldCaption.Size = new System.Drawing.Size(74, 15);
            this.lblStatSoldCaption.TabIndex = 0;
            this.lblStatSoldCaption.Text = "Satılan Araç";
            this.lblStatSoldCaption.Click += new System.EventHandler(this.StatSold_Click);
            // 
            // lblSoldListings
            // 
            this.lblSoldListings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblSoldListings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSoldListings.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblSoldListings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblSoldListings.Location = new System.Drawing.Point(16, 25);
            this.lblSoldListings.Name = "lblSoldListings";
            this.lblSoldListings.Size = new System.Drawing.Size(236, 49);
            this.lblSoldListings.TabIndex = 1;
            this.lblSoldListings.Text = "0";
            this.lblSoldListings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSoldListings.Click += new System.EventHandler(this.StatSold_Click);
            // 
            // pnlStatFavorites
            // 
            this.pnlStatFavorites.BackColor = System.Drawing.Color.White;
            this.pnlStatFavorites.Controls.Add(this.lblFavoriteCount);
            this.pnlStatFavorites.Controls.Add(this.lblStatFavCaption);
            this.pnlStatFavorites.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlStatFavorites.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStatFavorites.Location = new System.Drawing.Point(840, 0);
            this.pnlStatFavorites.Margin = new System.Windows.Forms.Padding(0);
            this.pnlStatFavorites.Name = "pnlStatFavorites";
            this.pnlStatFavorites.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.pnlStatFavorites.Size = new System.Drawing.Size(280, 84);
            this.pnlStatFavorites.TabIndex = 3;
            this.pnlStatFavorites.Click += new System.EventHandler(this.StatFavorites_Click);
            this.pnlStatFavorites.Paint += new System.Windows.Forms.PaintEventHandler(this.CardBorder_Paint);
            // 
            // lblStatFavCaption
            // 
            this.lblStatFavCaption.AutoSize = true;
            this.lblStatFavCaption.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblStatFavCaption.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStatFavCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 8.75F, System.Drawing.FontStyle.Bold);
            this.lblStatFavCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblStatFavCaption.Location = new System.Drawing.Point(16, 10);
            this.lblStatFavCaption.Name = "lblStatFavCaption";
            this.lblStatFavCaption.Size = new System.Drawing.Size(64, 15);
            this.lblStatFavCaption.TabIndex = 0;
            this.lblStatFavCaption.Text = "Favori İlan";
            this.lblStatFavCaption.Click += new System.EventHandler(this.StatFavorites_Click);
            // 
            // lblFavoriteCount
            // 
            this.lblFavoriteCount.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblFavoriteCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFavoriteCount.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblFavoriteCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblFavoriteCount.Location = new System.Drawing.Point(16, 25);
            this.lblFavoriteCount.Name = "lblFavoriteCount";
            this.lblFavoriteCount.Size = new System.Drawing.Size(248, 49);
            this.lblFavoriteCount.TabIndex = 1;
            this.lblFavoriteCount.Text = "0";
            this.lblFavoriteCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFavoriteCount.Click += new System.EventHandler(this.StatFavorites_Click);
            // 
            // tlpBody
            // 
            this.tlpBody.AutoSize = true;
            this.tlpBody.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpBody.ColumnCount = 2;
            this.tlpBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 320F));
            this.tlpBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBody.Controls.Add(this.pnlProfileSummary, 0, 0);
            this.tlpBody.Controls.Add(this.tlpRightPanels, 1, 0);
            this.tlpBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBody.Location = new System.Drawing.Point(0, 168);
            this.tlpBody.Margin = new System.Windows.Forms.Padding(0);
            this.tlpBody.Name = "tlpBody";
            this.tlpBody.RowCount = 1;
            this.tlpBody.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpBody.Size = new System.Drawing.Size(1120, 640);
            this.tlpBody.TabIndex = 2;
            // 
            // pnlProfileSummary
            // 
            this.pnlProfileSummary.AutoSize = true;
            this.pnlProfileSummary.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlProfileSummary.BackColor = System.Drawing.Color.White;
            this.pnlProfileSummary.Controls.Add(this.tlpSummaryStack);
            this.pnlProfileSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlProfileSummary.Location = new System.Drawing.Point(0, 0);
            this.pnlProfileSummary.Margin = new System.Windows.Forms.Padding(0, 0, 16, 16);
            this.pnlProfileSummary.Name = "pnlProfileSummary";
            this.pnlProfileSummary.Padding = new System.Windows.Forms.Padding(20, 22, 20, 20);
            this.pnlProfileSummary.Size = new System.Drawing.Size(304, 340);
            this.pnlProfileSummary.TabIndex = 0;
            this.pnlProfileSummary.Paint += new System.Windows.Forms.PaintEventHandler(this.CardBorder_Paint);
            // 
            // tlpSummaryStack
            // 
            this.tlpSummaryStack.AutoSize = true;
            this.tlpSummaryStack.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpSummaryStack.ColumnCount = 1;
            this.tlpSummaryStack.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSummaryStack.Controls.Add(this.picAvatar, 0, 0);
            this.tlpSummaryStack.Controls.Add(this.lblFullName, 0, 1);
            this.tlpSummaryStack.Controls.Add(this.lblEmailSummary, 0, 2);
            this.tlpSummaryStack.Controls.Add(this.pnlSummaryDivider, 0, 3);
            this.tlpSummaryStack.Controls.Add(this.lblRole, 0, 4);
            this.tlpSummaryStack.Controls.Add(this.lblMembershipDate, 0, 5);
            this.tlpSummaryStack.Controls.Add(this.lblAccountStatus, 0, 6);
            this.tlpSummaryStack.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpSummaryStack.Location = new System.Drawing.Point(20, 22);
            this.tlpSummaryStack.Name = "tlpSummaryStack";
            this.tlpSummaryStack.RowCount = 7;
            this.tlpSummaryStack.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpSummaryStack.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpSummaryStack.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpSummaryStack.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpSummaryStack.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpSummaryStack.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpSummaryStack.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpSummaryStack.Size = new System.Drawing.Size(264, 290);
            this.tlpSummaryStack.TabIndex = 0;
            // 
            // picAvatar
            // 
            this.picAvatar.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.picAvatar.BackColor = System.Drawing.Color.White;
            this.picAvatar.Location = new System.Drawing.Point(88, 0);
            this.picAvatar.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.picAvatar.Name = "picAvatar";
            this.picAvatar.Size = new System.Drawing.Size(88, 88);
            this.picAvatar.TabIndex = 0;
            this.picAvatar.TabStop = false;
            this.picAvatar.Paint += new System.Windows.Forms.PaintEventHandler(this.PicAvatar_Paint);
            // 
            // lblFullName
            // 
            this.lblFullName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblFullName.Location = new System.Drawing.Point(0, 100);
            this.lblFullName.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(264, 26);
            this.lblFullName.TabIndex = 1;
            this.lblFullName.Text = "Örnek Kullanıcı";
            this.lblFullName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblEmailSummary
            // 
            this.lblEmailSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmailSummary.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.lblEmailSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblEmailSummary.Location = new System.Drawing.Point(0, 130);
            this.lblEmailSummary.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.lblEmailSummary.Name = "lblEmailSummary";
            this.lblEmailSummary.Size = new System.Drawing.Size(264, 20);
            this.lblEmailSummary.TabIndex = 2;
            this.lblEmailSummary.Text = "kullanici@example.com";
            this.lblEmailSummary.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlSummaryDivider
            // 
            this.pnlSummaryDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.pnlSummaryDivider.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSummaryDivider.Location = new System.Drawing.Point(0, 164);
            this.pnlSummaryDivider.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlSummaryDivider.Name = "pnlSummaryDivider";
            this.pnlSummaryDivider.Size = new System.Drawing.Size(264, 1);
            this.pnlSummaryDivider.TabIndex = 3;
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblRole.Location = new System.Drawing.Point(0, 177);
            this.lblRole.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(264, 20);
            this.lblRole.TabIndex = 4;
            this.lblRole.Text = "Kullanıcı Tipi: Standart Kullanıcı";
            // 
            // lblMembershipDate
            // 
            this.lblMembershipDate.AutoSize = true;
            this.lblMembershipDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMembershipDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMembershipDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblMembershipDate.Location = new System.Drawing.Point(0, 203);
            this.lblMembershipDate.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.lblMembershipDate.Name = "lblMembershipDate";
            this.lblMembershipDate.Size = new System.Drawing.Size(264, 20);
            this.lblMembershipDate.TabIndex = 5;
            this.lblMembershipDate.Text = "Üyelik Tarihi: 15.01.2023";
            // 
            // lblAccountStatus
            // 
            this.lblAccountStatus.AutoSize = true;
            this.lblAccountStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAccountStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblAccountStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblAccountStatus.Location = new System.Drawing.Point(0, 229);
            this.lblAccountStatus.Margin = new System.Windows.Forms.Padding(0);
            this.lblAccountStatus.Name = "lblAccountStatus";
            this.lblAccountStatus.Size = new System.Drawing.Size(264, 20);
            this.lblAccountStatus.TabIndex = 6;
            this.lblAccountStatus.Text = "Hesap Durumu: Aktif";
            // 
            // tlpRightPanels
            // 
            this.tlpRightPanels.AutoSize = true;
            this.tlpRightPanels.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpRightPanels.ColumnCount = 1;
            this.tlpRightPanels.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRightPanels.Controls.Add(this.pnlPersonalInformation, 0, 0);
            this.tlpRightPanels.Controls.Add(this.pnlSecurity, 0, 1);
            this.tlpRightPanels.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRightPanels.Location = new System.Drawing.Point(320, 0);
            this.tlpRightPanels.Margin = new System.Windows.Forms.Padding(0);
            this.tlpRightPanels.Name = "tlpRightPanels";
            this.tlpRightPanels.RowCount = 2;
            this.tlpRightPanels.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpRightPanels.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpRightPanels.Size = new System.Drawing.Size(800, 640);
            this.tlpRightPanels.TabIndex = 1;
            // 
            // pnlPersonalInformation
            // 
            this.pnlPersonalInformation.AutoSize = true;
            this.pnlPersonalInformation.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlPersonalInformation.BackColor = System.Drawing.Color.White;
            this.pnlPersonalInformation.Controls.Add(this.pnlPersonalFooter);
            this.pnlPersonalInformation.Controls.Add(this.tlpPersonalFields);
            this.pnlPersonalInformation.Controls.Add(this.pnlPersonalHeader);
            this.pnlPersonalInformation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPersonalInformation.Location = new System.Drawing.Point(0, 0);
            this.pnlPersonalInformation.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.pnlPersonalInformation.Name = "pnlPersonalInformation";
            this.pnlPersonalInformation.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            this.pnlPersonalInformation.Size = new System.Drawing.Size(800, 320);
            this.pnlPersonalInformation.TabIndex = 0;
            this.pnlPersonalInformation.Paint += new System.Windows.Forms.PaintEventHandler(this.CardBorder_Paint);
            // 
            // pnlPersonalHeader
            // 
            this.pnlPersonalHeader.Controls.Add(this.btnEditProfile);
            this.pnlPersonalHeader.Controls.Add(this.lblPersonalTitle);
            this.pnlPersonalHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPersonalHeader.Location = new System.Drawing.Point(20, 16);
            this.pnlPersonalHeader.Name = "pnlPersonalHeader";
            this.pnlPersonalHeader.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.pnlPersonalHeader.Size = new System.Drawing.Size(760, 44);
            this.pnlPersonalHeader.TabIndex = 0;
            // 
            // lblPersonalTitle
            // 
            this.lblPersonalTitle.AutoSize = true;
            this.lblPersonalTitle.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblPersonalTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPersonalTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblPersonalTitle.Location = new System.Drawing.Point(0, 0);
            this.lblPersonalTitle.Name = "lblPersonalTitle";
            this.lblPersonalTitle.Size = new System.Drawing.Size(124, 21);
            this.lblPersonalTitle.TabIndex = 0;
            this.lblPersonalTitle.Text = "Kişisel Bilgiler";
            // 
            // btnEditProfile
            // 
            this.btnEditProfile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnEditProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditProfile.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnEditProfile.FlatAppearance.BorderSize = 0;
            this.btnEditProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditProfile.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnEditProfile.ForeColor = System.Drawing.Color.White;
            this.btnEditProfile.Location = new System.Drawing.Point(650, 0);
            this.btnEditProfile.Name = "btnEditProfile";
            this.btnEditProfile.Size = new System.Drawing.Size(110, 34);
            this.btnEditProfile.TabIndex = 1;
            this.btnEditProfile.Text = "Düzenle";
            this.btnEditProfile.UseVisualStyleBackColor = false;
            this.btnEditProfile.Click += new System.EventHandler(this.BtnEditProfile_Click);
            // 
            // tlpPersonalFields
            // 
            this.tlpPersonalFields.AutoSize = true;
            this.tlpPersonalFields.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpPersonalFields.ColumnCount = 2;
            this.tlpPersonalFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpPersonalFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpPersonalFields.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpPersonalFields.Location = new System.Drawing.Point(20, 60);
            this.tlpPersonalFields.Name = "tlpPersonalFields";
            this.tlpPersonalFields.RowCount = 1;
            this.tlpPersonalFields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPersonalFields.Size = new System.Drawing.Size(760, 200);
            this.tlpPersonalFields.TabIndex = 1;
            // 
            // txtUserId
            // 
            this.txtUserId.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtUserId.Name = "txtUserId";
            this.txtUserId.ReadOnly = true;
            this.txtUserId.TabStop = false;
            // 
            // txtRoleReadOnly
            // 
            this.txtRoleReadOnly.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtRoleReadOnly.Name = "txtRoleReadOnly";
            this.txtRoleReadOnly.ReadOnly = true;
            this.txtRoleReadOnly.TabStop = false;
            // 
            // txtFirstName
            // 
            this.txtFirstName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtFirstName.MaxLength = 50;
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.ReadOnly = true;
            this.txtFirstName.TextChanged += new System.EventHandler(this.ProfileField_TextChanged);
            // 
            // txtLastName
            // 
            this.txtLastName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtLastName.MaxLength = 50;
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.ReadOnly = true;
            this.txtLastName.TextChanged += new System.EventHandler(this.ProfileField_TextChanged);
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtEmail.MaxLength = 254;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.ReadOnly = true;
            this.txtEmail.TextChanged += new System.EventHandler(this.ProfileField_TextChanged);
            // 
            // txtPhone
            // 
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPhone.MaxLength = 20;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.ReadOnly = true;
            this.txtPhone.TextChanged += new System.EventHandler(this.ProfileField_TextChanged);
            // 
            // txtMembershipReadOnly
            // 
            this.txtMembershipReadOnly.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMembershipReadOnly.Name = "txtMembershipReadOnly";
            this.txtMembershipReadOnly.ReadOnly = true;
            this.txtMembershipReadOnly.TabStop = false;
            // 
            // pnlPersonalFooter
            // 
            this.pnlPersonalFooter.Controls.Add(this.lblProfileValidation);
            this.pnlPersonalFooter.Controls.Add(this.flpProfileActions);
            this.pnlPersonalFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPersonalFooter.Location = new System.Drawing.Point(20, 260);
            this.pnlPersonalFooter.Name = "pnlPersonalFooter";
            this.pnlPersonalFooter.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.pnlPersonalFooter.Size = new System.Drawing.Size(760, 46);
            this.pnlPersonalFooter.TabIndex = 2;
            // 
            // lblProfileValidation
            // 
            this.lblProfileValidation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblProfileValidation.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblProfileValidation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblProfileValidation.Location = new System.Drawing.Point(0, 8);
            this.lblProfileValidation.Name = "lblProfileValidation";
            this.lblProfileValidation.Size = new System.Drawing.Size(460, 38);
            this.lblProfileValidation.TabIndex = 0;
            this.lblProfileValidation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flpProfileActions
            // 
            this.flpProfileActions.AutoSize = true;
            this.flpProfileActions.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpProfileActions.Controls.Add(this.btnSaveProfile);
            this.flpProfileActions.Controls.Add(this.btnCancelEdit);
            this.flpProfileActions.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpProfileActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpProfileActions.Location = new System.Drawing.Point(460, 8);
            this.flpProfileActions.Name = "flpProfileActions";
            this.flpProfileActions.Size = new System.Drawing.Size(300, 38);
            this.flpProfileActions.TabIndex = 1;
            this.flpProfileActions.WrapContents = false;
            // 
            // btnSaveProfile
            // 
            this.btnSaveProfile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(0)))));
            this.btnSaveProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveProfile.FlatAppearance.BorderSize = 0;
            this.btnSaveProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveProfile.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold);
            this.btnSaveProfile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnSaveProfile.Location = new System.Drawing.Point(124, 0);
            this.btnSaveProfile.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnSaveProfile.Name = "btnSaveProfile";
            this.btnSaveProfile.Size = new System.Drawing.Size(176, 36);
            this.btnSaveProfile.TabIndex = 0;
            this.btnSaveProfile.Text = "Değişiklikleri Kaydet";
            this.btnSaveProfile.UseVisualStyleBackColor = false;
            this.btnSaveProfile.Visible = false;
            this.btnSaveProfile.Click += new System.EventHandler(this.BtnSaveProfile_Click);
            // 
            // btnCancelEdit
            // 
            this.btnCancelEdit.BackColor = System.Drawing.Color.White;
            this.btnCancelEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelEdit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnCancelEdit.FlatAppearance.BorderSize = 1;
            this.btnCancelEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelEdit.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.btnCancelEdit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnCancelEdit.Location = new System.Drawing.Point(20, 0);
            this.btnCancelEdit.Margin = new System.Windows.Forms.Padding(0);
            this.btnCancelEdit.Name = "btnCancelEdit";
            this.btnCancelEdit.Size = new System.Drawing.Size(96, 36);
            this.btnCancelEdit.TabIndex = 1;
            this.btnCancelEdit.Text = "Vazgeç";
            this.btnCancelEdit.UseVisualStyleBackColor = false;
            this.btnCancelEdit.Visible = false;
            this.btnCancelEdit.Click += new System.EventHandler(this.BtnCancelEdit_Click);
            // 
            // pnlSecurity
            // 
            this.pnlSecurity.AutoSize = true;
            this.pnlSecurity.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlSecurity.BackColor = System.Drawing.Color.White;
            this.pnlSecurity.Controls.Add(this.pnlSecurityFooter);
            this.pnlSecurity.Controls.Add(this.chkShowPassword);
            this.pnlSecurity.Controls.Add(this.tlpSecurityFields);
            this.pnlSecurity.Controls.Add(this.lblSecuritySubtitle);
            this.pnlSecurity.Controls.Add(this.lblSecurityTitle);
            this.pnlSecurity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSecurity.Location = new System.Drawing.Point(0, 336);
            this.pnlSecurity.Margin = new System.Windows.Forms.Padding(0);
            this.pnlSecurity.Name = "pnlSecurity";
            this.pnlSecurity.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            this.pnlSecurity.Size = new System.Drawing.Size(800, 296);
            this.pnlSecurity.TabIndex = 1;
            this.pnlSecurity.Paint += new System.Windows.Forms.PaintEventHandler(this.CardBorder_Paint);
            // 
            // lblSecurityTitle
            // 
            this.lblSecurityTitle.AutoSize = true;
            this.lblSecurityTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSecurityTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSecurityTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblSecurityTitle.Location = new System.Drawing.Point(20, 16);
            this.lblSecurityTitle.Name = "lblSecurityTitle";
            this.lblSecurityTitle.Size = new System.Drawing.Size(124, 21);
            this.lblSecurityTitle.TabIndex = 0;
            this.lblSecurityTitle.Text = "Hesap Güvenliği";
            // 
            // lblSecuritySubtitle
            // 
            this.lblSecuritySubtitle.AutoSize = true;
            this.lblSecuritySubtitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSecuritySubtitle.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblSecuritySubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblSecuritySubtitle.Location = new System.Drawing.Point(20, 37);
            this.lblSecuritySubtitle.Name = "lblSecuritySubtitle";
            this.lblSecuritySubtitle.Padding = new System.Windows.Forms.Padding(0, 4, 0, 12);
            this.lblSecuritySubtitle.Size = new System.Drawing.Size(420, 31);
            this.lblSecuritySubtitle.TabIndex = 1;
            this.lblSecuritySubtitle.Text = "Yeni şifreniz en az 8 karakter olmalı; büyük harf, küçük harf ve rakam içermelidir.";
            // 
            // tlpSecurityFields
            // 
            this.tlpSecurityFields.AutoSize = true;
            this.tlpSecurityFields.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpSecurityFields.ColumnCount = 3;
            this.tlpSecurityFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpSecurityFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpSecurityFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tlpSecurityFields.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpSecurityFields.Location = new System.Drawing.Point(20, 68);
            this.tlpSecurityFields.Name = "tlpSecurityFields";
            this.tlpSecurityFields.RowCount = 1;
            this.tlpSecurityFields.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpSecurityFields.Size = new System.Drawing.Size(760, 64);
            this.tlpSecurityFields.TabIndex = 2;
            // 
            // txtCurrentPassword
            // 
            this.txtCurrentPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtCurrentPassword.MaxLength = 128;
            this.txtCurrentPassword.Name = "txtCurrentPassword";
            this.txtCurrentPassword.UseSystemPasswordChar = true;
            this.txtCurrentPassword.TextChanged += new System.EventHandler(this.SecurityField_TextChanged);
            // 
            // txtNewPassword
            // 
            this.txtNewPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtNewPassword.MaxLength = 128;
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.UseSystemPasswordChar = true;
            this.txtNewPassword.TextChanged += new System.EventHandler(this.SecurityField_TextChanged);
            // 
            // txtConfirmNewPassword
            // 
            this.txtConfirmNewPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtConfirmNewPassword.MaxLength = 128;
            this.txtConfirmNewPassword.Name = "txtConfirmNewPassword";
            this.txtConfirmNewPassword.UseSystemPasswordChar = true;
            this.txtConfirmNewPassword.TextChanged += new System.EventHandler(this.SecurityField_TextChanged);
            // 
            // chkShowPassword
            // 
            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkShowPassword.Dock = System.Windows.Forms.DockStyle.Top;
            this.chkShowPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkShowPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.chkShowPassword.Location = new System.Drawing.Point(20, 132);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.Padding = new System.Windows.Forms.Padding(0, 6, 0, 6);
            this.chkShowPassword.Size = new System.Drawing.Size(760, 31);
            this.chkShowPassword.TabIndex = 3;
            this.chkShowPassword.Text = "Şifreleri göster";
            this.chkShowPassword.UseVisualStyleBackColor = true;
            this.chkShowPassword.CheckedChanged += new System.EventHandler(this.ChkShowPassword_CheckedChanged);
            // 
            // pnlSecurityFooter
            // 
            this.pnlSecurityFooter.Controls.Add(this.lblSecurityValidation);
            this.pnlSecurityFooter.Controls.Add(this.btnChangePassword);
            this.pnlSecurityFooter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSecurityFooter.Location = new System.Drawing.Point(20, 163);
            this.pnlSecurityFooter.Name = "pnlSecurityFooter";
            this.pnlSecurityFooter.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.pnlSecurityFooter.Size = new System.Drawing.Size(760, 48);
            this.pnlSecurityFooter.TabIndex = 4;
            // 
            // lblSecurityValidation
            // 
            this.lblSecurityValidation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSecurityValidation.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblSecurityValidation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblSecurityValidation.Location = new System.Drawing.Point(0, 8);
            this.lblSecurityValidation.Name = "lblSecurityValidation";
            this.lblSecurityValidation.Size = new System.Drawing.Size(584, 40);
            this.lblSecurityValidation.TabIndex = 0;
            this.lblSecurityValidation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnChangePassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChangePassword.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnChangePassword.FlatAppearance.BorderSize = 0;
            this.btnChangePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangePassword.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold);
            this.btnChangePassword.ForeColor = System.Drawing.Color.White;
            this.btnChangePassword.Location = new System.Drawing.Point(584, 8);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(176, 36);
            this.btnChangePassword.TabIndex = 1;
            this.btnChangePassword.Text = "Şifreyi Değiştir";
            this.btnChangePassword.UseVisualStyleBackColor = false;
            this.btnChangePassword.Click += new System.EventHandler(this.BtnChangePassword_Click);
            // 
            // ProfileControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.Controls.Add(this.pnlScrollHost);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Name = "ProfileControl";
            this.Size = new System.Drawing.Size(1160, 780);
            this.pnlScrollHost.ResumeLayout(false);
            this.pnlScrollHost.PerformLayout();
            this.tlpRoot.ResumeLayout(false);
            this.tlpRoot.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlStatistics.ResumeLayout(false);
            this.tlpStats.ResumeLayout(false);
            this.pnlStatTotal.ResumeLayout(false);
            this.pnlStatTotal.PerformLayout();
            this.pnlStatActive.ResumeLayout(false);
            this.pnlStatActive.PerformLayout();
            this.pnlStatSold.ResumeLayout(false);
            this.pnlStatSold.PerformLayout();
            this.pnlStatFavorites.ResumeLayout(false);
            this.pnlStatFavorites.PerformLayout();
            this.tlpBody.ResumeLayout(false);
            this.tlpBody.PerformLayout();
            this.pnlProfileSummary.ResumeLayout(false);
            this.pnlProfileSummary.PerformLayout();
            this.tlpSummaryStack.ResumeLayout(false);
            this.tlpSummaryStack.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAvatar)).EndInit();
            this.tlpRightPanels.ResumeLayout(false);
            this.tlpRightPanels.PerformLayout();
            this.pnlPersonalInformation.ResumeLayout(false);
            this.pnlPersonalInformation.PerformLayout();
            this.pnlPersonalHeader.ResumeLayout(false);
            this.pnlPersonalHeader.PerformLayout();
            this.pnlPersonalFooter.ResumeLayout(false);
            this.pnlPersonalFooter.PerformLayout();
            this.flpProfileActions.ResumeLayout(false);
            this.pnlSecurity.ResumeLayout(false);
            this.pnlSecurity.PerformLayout();
            this.pnlSecurityFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlScrollHost;
        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblHeaderBadge;
        private System.Windows.Forms.Panel pnlStatistics;
        private System.Windows.Forms.TableLayoutPanel tlpStats;
        private System.Windows.Forms.Panel pnlStatTotal;
        private System.Windows.Forms.Label lblStatTotalCaption;
        private System.Windows.Forms.Label lblTotalListings;
        private System.Windows.Forms.Panel pnlStatActive;
        private System.Windows.Forms.Label lblStatActiveCaption;
        private System.Windows.Forms.Label lblActiveListings;
        private System.Windows.Forms.Panel pnlStatSold;
        private System.Windows.Forms.Label lblStatSoldCaption;
        private System.Windows.Forms.Label lblSoldListings;
        private System.Windows.Forms.Panel pnlStatFavorites;
        private System.Windows.Forms.Label lblStatFavCaption;
        private System.Windows.Forms.Label lblFavoriteCount;
        private System.Windows.Forms.TableLayoutPanel tlpBody;
        private System.Windows.Forms.Panel pnlProfileSummary;
        private System.Windows.Forms.TableLayoutPanel tlpSummaryStack;
        private System.Windows.Forms.PictureBox picAvatar;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblEmailSummary;
        private System.Windows.Forms.Panel pnlSummaryDivider;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Label lblMembershipDate;
        private System.Windows.Forms.Label lblAccountStatus;
        private System.Windows.Forms.TableLayoutPanel tlpRightPanels;
        private System.Windows.Forms.Panel pnlPersonalInformation;
        private System.Windows.Forms.Panel pnlPersonalHeader;
        private System.Windows.Forms.Label lblPersonalTitle;
        private System.Windows.Forms.Button btnEditProfile;
        private System.Windows.Forms.TableLayoutPanel tlpPersonalFields;
        private System.Windows.Forms.TextBox txtUserId;
        private System.Windows.Forms.TextBox txtRoleReadOnly;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtMembershipReadOnly;
        private System.Windows.Forms.Panel pnlPersonalFooter;
        private System.Windows.Forms.Label lblProfileValidation;
        private System.Windows.Forms.FlowLayoutPanel flpProfileActions;
        private System.Windows.Forms.Button btnSaveProfile;
        private System.Windows.Forms.Button btnCancelEdit;
        private System.Windows.Forms.Panel pnlSecurity;
        private System.Windows.Forms.Label lblSecurityTitle;
        private System.Windows.Forms.Label lblSecuritySubtitle;
        private System.Windows.Forms.TableLayoutPanel tlpSecurityFields;
        private System.Windows.Forms.TextBox txtCurrentPassword;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.TextBox txtConfirmNewPassword;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Panel pnlSecurityFooter;
        private System.Windows.Forms.Label lblSecurityValidation;
        private System.Windows.Forms.Button btnChangePassword;
    }
}
