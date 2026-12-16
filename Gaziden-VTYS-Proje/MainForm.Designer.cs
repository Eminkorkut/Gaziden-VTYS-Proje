namespace Gaziden_VTYS_Proje
{
    partial class MainForm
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
                CleanupActiveControls();
                if (components != null)
                {
                    components.Dispose();
                }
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
            this.components = new System.ComponentModel.Container();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.tlpHeaderLayout = new System.Windows.Forms.TableLayoutPanel();
            this.pnlHeaderBrand = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.pnlBrandIcon = new System.Windows.Forms.Panel();
            this.pnlHeaderSearchHost = new System.Windows.Forms.Panel();
            this.pnlSearchBox = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.pnlSearchIcon = new System.Windows.Forms.Panel();
            this.btnSearch = new System.Windows.Forms.Button();
            this.flpHeaderRight = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCreateListing = new System.Windows.Forms.Button();
            this.pnlAccountHost = new System.Windows.Forms.Panel();
            this.btnAccount = new System.Windows.Forms.Button();
            this.lblUserName = new System.Windows.Forms.Label();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlSidebarNav = new System.Windows.Forms.Panel();
            this.btnProfile = new System.Windows.Forms.Button();
            this.btnFavorites = new System.Windows.Forms.Button();
            this.btnMyListings = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.pnlSidebarBottom = new System.Windows.Forms.Panel();
            this.lblPreviewBadge = new System.Windows.Forms.Label();
            this.pnlSidebarDivider = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblVersion = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.cmsAccount = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmiProfile = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiMyListings = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiFavorites = new System.Windows.Forms.ToolStripMenuItem();
            this.tssAccount = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlHeader.SuspendLayout();
            this.tlpHeaderLayout.SuspendLayout();
            this.pnlHeaderBrand.SuspendLayout();
            this.pnlHeaderSearchHost.SuspendLayout();
            this.pnlSearchBox.SuspendLayout();
            this.flpHeaderRight.SuspendLayout();
            this.pnlAccountHost.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlSidebarNav.SuspendLayout();
            this.pnlSidebarBottom.SuspendLayout();
            this.cmsAccount.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(0)))));
            this.pnlHeader.Controls.Add(this.tlpHeaderLayout);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1440, 68);
            this.pnlHeader.TabIndex = 0;
            // 
            // tlpHeaderLayout
            // 
            this.tlpHeaderLayout.ColumnCount = 3;
            this.tlpHeaderLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 220F));
            this.tlpHeaderLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeaderLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpHeaderLayout.Controls.Add(this.pnlHeaderBrand, 0, 0);
            this.tlpHeaderLayout.Controls.Add(this.pnlHeaderSearchHost, 1, 0);
            this.tlpHeaderLayout.Controls.Add(this.flpHeaderRight, 2, 0);
            this.tlpHeaderLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpHeaderLayout.Location = new System.Drawing.Point(0, 0);
            this.tlpHeaderLayout.Margin = new System.Windows.Forms.Padding(0);
            this.tlpHeaderLayout.Name = "tlpHeaderLayout";
            this.tlpHeaderLayout.RowCount = 1;
            this.tlpHeaderLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeaderLayout.Size = new System.Drawing.Size(1440, 68);
            this.tlpHeaderLayout.TabIndex = 0;
            // 
            // pnlHeaderBrand
            // 
            this.pnlHeaderBrand.Controls.Add(this.lblBrand);
            this.pnlHeaderBrand.Controls.Add(this.pnlBrandIcon);
            this.pnlHeaderBrand.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlHeaderBrand.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeaderBrand.Location = new System.Drawing.Point(0, 0);
            this.pnlHeaderBrand.Margin = new System.Windows.Forms.Padding(0);
            this.pnlHeaderBrand.Name = "pnlHeaderBrand";
            this.pnlHeaderBrand.Padding = new System.Windows.Forms.Padding(18, 0, 8, 0);
            this.pnlHeaderBrand.Size = new System.Drawing.Size(220, 68);
            this.pnlHeaderBrand.TabIndex = 0;
            this.pnlHeaderBrand.Click += new System.EventHandler(this.PnlHeaderBrand_Click);
            // 
            // lblBrand
            // 
            this.lblBrand.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblBrand.Location = new System.Drawing.Point(52, 0);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Padding = new System.Windows.Forms.Padding(4, 0, 0, 2);
            this.lblBrand.Size = new System.Drawing.Size(160, 68);
            this.lblBrand.TabIndex = 1;
            this.lblBrand.Text = "Gaziden";
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBrand.Click += new System.EventHandler(this.PnlHeaderBrand_Click);
            // 
            // pnlBrandIcon
            // 
            this.pnlBrandIcon.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlBrandIcon.Location = new System.Drawing.Point(18, 0);
            this.pnlBrandIcon.Name = "pnlBrandIcon";
            this.pnlBrandIcon.Size = new System.Drawing.Size(34, 68);
            this.pnlBrandIcon.TabIndex = 0;
            this.pnlBrandIcon.Click += new System.EventHandler(this.PnlHeaderBrand_Click);
            this.pnlBrandIcon.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlBrandIcon_Paint);
            // 
            // pnlHeaderSearchHost
            // 
            this.pnlHeaderSearchHost.Controls.Add(this.pnlSearchBox);
            this.pnlHeaderSearchHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeaderSearchHost.Location = new System.Drawing.Point(220, 0);
            this.pnlHeaderSearchHost.Margin = new System.Windows.Forms.Padding(0);
            this.pnlHeaderSearchHost.Name = "pnlHeaderSearchHost";
            this.pnlHeaderSearchHost.Padding = new System.Windows.Forms.Padding(16, 14, 16, 14);
            this.pnlHeaderSearchHost.Size = new System.Drawing.Size(867, 68);
            this.pnlHeaderSearchHost.TabIndex = 1;
            // 
            // pnlSearchBox
            // 
            this.pnlSearchBox.BackColor = System.Drawing.Color.White;
            this.pnlSearchBox.Controls.Add(this.txtSearch);
            this.pnlSearchBox.Controls.Add(this.pnlSearchIcon);
            this.pnlSearchBox.Controls.Add(this.btnSearch);
            this.pnlSearchBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSearchBox.Location = new System.Drawing.Point(16, 14);
            this.pnlSearchBox.MaximumSize = new System.Drawing.Size(640, 40);
            this.pnlSearchBox.Name = "pnlSearchBox";
            this.pnlSearchBox.Padding = new System.Windows.Forms.Padding(6, 4, 4, 4);
            this.pnlSearchBox.Size = new System.Drawing.Size(640, 40);
            this.pnlSearchBox.TabIndex = 0;
            this.pnlSearchBox.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlSearchBox_Paint);
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.BackColor = System.Drawing.Color.White;
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.txtSearch.Location = new System.Drawing.Point(38, 10);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(0);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(512, 18);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtSearch_KeyDown);
            // 
            // pnlSearchIcon
            // 
            this.pnlSearchIcon.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSearchIcon.Location = new System.Drawing.Point(6, 4);
            this.pnlSearchIcon.Name = "pnlSearchIcon";
            this.pnlSearchIcon.Size = new System.Drawing.Size(30, 32);
            this.pnlSearchIcon.TabIndex = 0;
            this.pnlSearchIcon.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlSearchIcon_Paint);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(69)))), ((int)(((byte)(90)))));
            this.btnSearch.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(56)))), ((int)(((byte)(74)))));
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(556, 4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(80, 32);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "Ara";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.BtnSearch_Click);
            // 
            // flpHeaderRight
            // 
            this.flpHeaderRight.AutoSize = true;
            this.flpHeaderRight.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpHeaderRight.Controls.Add(this.btnCreateListing);
            this.flpHeaderRight.Controls.Add(this.pnlAccountHost);
            this.flpHeaderRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpHeaderRight.Location = new System.Drawing.Point(1087, 0);
            this.flpHeaderRight.Margin = new System.Windows.Forms.Padding(0);
            this.flpHeaderRight.Name = "flpHeaderRight";
            this.flpHeaderRight.Padding = new System.Windows.Forms.Padding(0, 14, 18, 14);
            this.flpHeaderRight.Size = new System.Drawing.Size(353, 68);
            this.flpHeaderRight.TabIndex = 2;
            this.flpHeaderRight.WrapContents = false;
            // 
            // btnCreateListing
            // 
            this.btnCreateListing.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnCreateListing.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreateListing.FlatAppearance.BorderSize = 0;
            this.btnCreateListing.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(69)))), ((int)(((byte)(90)))));
            this.btnCreateListing.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(56)))), ((int)(((byte)(74)))));
            this.btnCreateListing.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateListing.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCreateListing.ForeColor = System.Drawing.Color.White;
            this.btnCreateListing.Location = new System.Drawing.Point(0, 14);
            this.btnCreateListing.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnCreateListing.Name = "btnCreateListing";
            this.btnCreateListing.Size = new System.Drawing.Size(116, 40);
            this.btnCreateListing.TabIndex = 0;
            this.btnCreateListing.Text = "+ İlan Ver";
            this.btnCreateListing.UseVisualStyleBackColor = false;
            this.btnCreateListing.Click += new System.EventHandler(this.BtnCreateListing_Click);
            // 
            // pnlAccountHost
            // 
            this.pnlAccountHost.AutoSize = true;
            this.pnlAccountHost.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlAccountHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(202)))), ((int)(((byte)(0)))));
            this.pnlAccountHost.Controls.Add(this.btnAccount);
            this.pnlAccountHost.Controls.Add(this.lblUserName);
            this.pnlAccountHost.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlAccountHost.Location = new System.Drawing.Point(128, 14);
            this.pnlAccountHost.Margin = new System.Windows.Forms.Padding(0);
            this.pnlAccountHost.MinimumSize = new System.Drawing.Size(0, 40);
            this.pnlAccountHost.Name = "pnlAccountHost";
            this.pnlAccountHost.Padding = new System.Windows.Forms.Padding(10, 0, 4, 0);
            this.pnlAccountHost.Size = new System.Drawing.Size(207, 40);
            this.pnlAccountHost.TabIndex = 1;
            this.pnlAccountHost.Click += new System.EventHandler(this.BtnAccount_Click);
            // 
            // btnAccount
            // 
            this.btnAccount.BackColor = System.Drawing.Color.Transparent;
            this.btnAccount.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAccount.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnAccount.FlatAppearance.BorderSize = 0;
            this.btnAccount.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(184)))), ((int)(((byte)(0)))));
            this.btnAccount.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(194)))), ((int)(((byte)(0)))));
            this.btnAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccount.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAccount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnAccount.Location = new System.Drawing.Point(169, 0);
            this.btnAccount.Name = "btnAccount";
            this.btnAccount.Size = new System.Drawing.Size(34, 40);
            this.btnAccount.TabIndex = 1;
            this.btnAccount.Text = "▾";
            this.btnAccount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAccount.UseVisualStyleBackColor = false;
            this.btnAccount.Click += new System.EventHandler(this.BtnAccount_Click);
            this.btnAccount.Paint += new System.Windows.Forms.PaintEventHandler(this.BtnAccount_Paint);
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblUserName.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblUserName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblUserName.Location = new System.Drawing.Point(10, 0);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Padding = new System.Windows.Forms.Padding(0, 12, 6, 10);
            this.lblUserName.Size = new System.Drawing.Size(159, 37);
            this.lblUserName.TabIndex = 0;
            this.lblUserName.Text = "Misafir Kullanıcı (Önizleme)";
            this.lblUserName.Click += new System.EventHandler(this.BtnAccount_Click);
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlSidebar.Controls.Add(this.pnlSidebarNav);
            this.pnlSidebar.Controls.Add(this.pnlSidebarBottom);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 68);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Padding = new System.Windows.Forms.Padding(12, 18, 12, 16);
            this.pnlSidebar.Size = new System.Drawing.Size(220, 832);
            this.pnlSidebar.TabIndex = 1;
            // 
            // pnlSidebarNav
            // 
            this.pnlSidebarNav.Controls.Add(this.btnProfile);
            this.pnlSidebarNav.Controls.Add(this.btnFavorites);
            this.pnlSidebarNav.Controls.Add(this.btnMyListings);
            this.pnlSidebarNav.Controls.Add(this.btnHome);
            this.pnlSidebarNav.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSidebarNav.Location = new System.Drawing.Point(12, 18);
            this.pnlSidebarNav.Name = "pnlSidebarNav";
            this.pnlSidebarNav.Size = new System.Drawing.Size(196, 224);
            this.pnlSidebarNav.TabIndex = 0;
            // 
            // btnProfile
            // 
            this.btnProfile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProfile.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnProfile.FlatAppearance.BorderSize = 0;
            this.btnProfile.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(56)))), ((int)(((byte)(74)))));
            this.btnProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProfile.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnProfile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnProfile.Location = new System.Drawing.Point(0, 138);
            this.btnProfile.Name = "btnProfile";
            this.btnProfile.Padding = new System.Windows.Forms.Padding(42, 0, 12, 0);
            this.btnProfile.Size = new System.Drawing.Size(196, 46);
            this.btnProfile.TabIndex = 3;
            this.btnProfile.Tag = "profile";
            this.btnProfile.Text = "Profilim";
            this.btnProfile.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProfile.UseVisualStyleBackColor = false;
            this.btnProfile.Click += new System.EventHandler(this.BtnProfile_Click);
            this.btnProfile.Paint += new System.Windows.Forms.PaintEventHandler(this.SidebarNavButton_Paint);
            // 
            // btnFavorites
            // 
            this.btnFavorites.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnFavorites.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFavorites.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnFavorites.FlatAppearance.BorderSize = 0;
            this.btnFavorites.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(56)))), ((int)(((byte)(74)))));
            this.btnFavorites.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFavorites.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnFavorites.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnFavorites.Location = new System.Drawing.Point(0, 92);
            this.btnFavorites.Name = "btnFavorites";
            this.btnFavorites.Padding = new System.Windows.Forms.Padding(42, 0, 12, 0);
            this.btnFavorites.Size = new System.Drawing.Size(196, 46);
            this.btnFavorites.TabIndex = 2;
            this.btnFavorites.Tag = "favorites";
            this.btnFavorites.Text = "Favorilerim";
            this.btnFavorites.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFavorites.UseVisualStyleBackColor = false;
            this.btnFavorites.Click += new System.EventHandler(this.BtnFavorites_Click);
            this.btnFavorites.Paint += new System.Windows.Forms.PaintEventHandler(this.SidebarNavButton_Paint);
            // 
            // btnMyListings
            // 
            this.btnMyListings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnMyListings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMyListings.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMyListings.FlatAppearance.BorderSize = 0;
            this.btnMyListings.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(56)))), ((int)(((byte)(74)))));
            this.btnMyListings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMyListings.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMyListings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnMyListings.Location = new System.Drawing.Point(0, 46);
            this.btnMyListings.Name = "btnMyListings";
            this.btnMyListings.Padding = new System.Windows.Forms.Padding(42, 0, 12, 0);
            this.btnMyListings.Size = new System.Drawing.Size(196, 46);
            this.btnMyListings.TabIndex = 1;
            this.btnMyListings.Tag = "listings";
            this.btnMyListings.Text = "İlanlarım";
            this.btnMyListings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMyListings.UseVisualStyleBackColor = false;
            this.btnMyListings.Click += new System.EventHandler(this.BtnMyListings_Click);
            this.btnMyListings.Paint += new System.Windows.Forms.PaintEventHandler(this.SidebarNavButton_Paint);
            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(0)))));
            this.btnHome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHome.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnHome.FlatAppearance.BorderSize = 0;
            this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnHome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnHome.Location = new System.Drawing.Point(0, 0);
            this.btnHome.Name = "btnHome";
            this.btnHome.Padding = new System.Windows.Forms.Padding(42, 0, 12, 0);
            this.btnHome.Size = new System.Drawing.Size(196, 46);
            this.btnHome.TabIndex = 0;
            this.btnHome.Tag = "home";
            this.btnHome.Text = "Ana Sayfa";
            this.btnHome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHome.UseVisualStyleBackColor = false;
            this.btnHome.Click += new System.EventHandler(this.BtnHome_Click);
            this.btnHome.Paint += new System.Windows.Forms.PaintEventHandler(this.SidebarNavButton_Paint);
            // 
            // pnlSidebarBottom
            // 
            this.pnlSidebarBottom.Controls.Add(this.lblPreviewBadge);
            this.pnlSidebarBottom.Controls.Add(this.pnlSidebarDivider);
            this.pnlSidebarBottom.Controls.Add(this.btnLogout);
            this.pnlSidebarBottom.Controls.Add(this.lblVersion);
            this.pnlSidebarBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlSidebarBottom.Location = new System.Drawing.Point(12, 712);
            this.pnlSidebarBottom.Name = "pnlSidebarBottom";
            this.pnlSidebarBottom.Size = new System.Drawing.Size(196, 104);
            this.pnlSidebarBottom.TabIndex = 1;
            // 
            // lblPreviewBadge
            // 
            this.lblPreviewBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(56)))), ((int)(((byte)(74)))));
            this.lblPreviewBadge.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPreviewBadge.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPreviewBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(0)))));
            this.lblPreviewBadge.Location = new System.Drawing.Point(0, 0);
            this.lblPreviewBadge.Name = "lblPreviewBadge";
            this.lblPreviewBadge.Size = new System.Drawing.Size(196, 24);
            this.lblPreviewBadge.TabIndex = 0;
            this.lblPreviewBadge.Text = "";
            this.lblPreviewBadge.Visible = false;
            this.lblPreviewBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlSidebarDivider
            // 
            this.pnlSidebarDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(69)))), ((int)(((byte)(90)))));
            this.pnlSidebarDivider.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlSidebarDivider.Location = new System.Drawing.Point(0, 35);
            this.pnlSidebarDivider.Name = "pnlSidebarDivider";
            this.pnlSidebarDivider.Size = new System.Drawing.Size(196, 1);
            this.pnlSidebarDivider.TabIndex = 1;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(56)))), ((int)(((byte)(74)))));
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnLogout.Location = new System.Drawing.Point(0, 36);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Padding = new System.Windows.Forms.Padding(42, 0, 12, 0);
            this.btnLogout.Size = new System.Drawing.Size(196, 44);
            this.btnLogout.TabIndex = 2;
            this.btnLogout.Tag = "logout";
            this.btnLogout.Text = "Çıkış Yap";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.BtnLogout_Click);
            this.btnLogout.Paint += new System.Windows.Forms.PaintEventHandler(this.SidebarNavButton_Paint);
            // 
            // lblVersion
            // 
            this.lblVersion.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblVersion.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblVersion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(163)))), ((int)(((byte)(175)))));
            this.lblVersion.Location = new System.Drawing.Point(0, 80);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Padding = new System.Windows.Forms.Padding(8, 6, 0, 0);
            this.lblVersion.Size = new System.Drawing.Size(196, 24);
            this.lblVersion.TabIndex = 3;
            this.lblVersion.Text = "Gaziden v0.1.0";
            this.lblVersion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(220, 68);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1220, 832);
            this.pnlContent.TabIndex = 2;
            // 
            // cmsAccount
            // 
            this.cmsAccount.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiProfile,
            this.tsmiMyListings,
            this.tsmiFavorites,
            this.tssAccount,
            this.tsmiLogout});
            this.cmsAccount.Name = "cmsAccount";
            this.cmsAccount.Size = new System.Drawing.Size(134, 98);
            // 
            // tsmiProfile
            // 
            this.tsmiProfile.Name = "tsmiProfile";
            this.tsmiProfile.Size = new System.Drawing.Size(133, 22);
            this.tsmiProfile.Text = "Profilim";
            this.tsmiProfile.Click += new System.EventHandler(this.BtnProfile_Click);
            // 
            // tsmiMyListings
            // 
            this.tsmiMyListings.Name = "tsmiMyListings";
            this.tsmiMyListings.Size = new System.Drawing.Size(133, 22);
            this.tsmiMyListings.Text = "İlanlarım";
            this.tsmiMyListings.Click += new System.EventHandler(this.BtnMyListings_Click);
            // 
            // tsmiFavorites
            // 
            this.tsmiFavorites.Name = "tsmiFavorites";
            this.tsmiFavorites.Size = new System.Drawing.Size(133, 22);
            this.tsmiFavorites.Text = "Favorilerim";
            this.tsmiFavorites.Click += new System.EventHandler(this.BtnFavorites_Click);
            // 
            // tssAccount
            // 
            this.tssAccount.Name = "tssAccount";
            this.tssAccount.Size = new System.Drawing.Size(130, 6);
            // 
            // tsmiLogout
            // 
            this.tsmiLogout.Name = "tsmiLogout";
            this.tsmiLogout.Size = new System.Drawing.Size(133, 22);
            this.tsmiLogout.Text = "Çıkış Yap";
            this.tsmiLogout.Click += new System.EventHandler(this.BtnLogout_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1440, 900);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gaziden - Taşıt Alım Satım Platformu";
            this.pnlHeader.ResumeLayout(false);
            this.tlpHeaderLayout.ResumeLayout(false);
            this.tlpHeaderLayout.PerformLayout();
            this.pnlHeaderBrand.ResumeLayout(false);
            this.pnlHeaderSearchHost.ResumeLayout(false);
            this.pnlSearchBox.ResumeLayout(false);
            this.pnlSearchBox.PerformLayout();
            this.flpHeaderRight.ResumeLayout(false);
            this.flpHeaderRight.PerformLayout();
            this.pnlAccountHost.ResumeLayout(false);
            this.pnlAccountHost.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebarNav.ResumeLayout(false);
            this.pnlSidebarBottom.ResumeLayout(false);
            this.cmsAccount.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.TableLayoutPanel tlpHeaderLayout;
        private System.Windows.Forms.Panel pnlHeaderBrand;
        private System.Windows.Forms.Panel pnlBrandIcon;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Panel pnlHeaderSearchHost;
        private System.Windows.Forms.Panel pnlSearchBox;
        private System.Windows.Forms.Panel pnlSearchIcon;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.FlowLayoutPanel flpHeaderRight;
        private System.Windows.Forms.Button btnCreateListing;
        private System.Windows.Forms.Panel pnlAccountHost;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Button btnAccount;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlSidebarNav;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnMyListings;
        private System.Windows.Forms.Button btnFavorites;
        private System.Windows.Forms.Button btnProfile;
        private System.Windows.Forms.Panel pnlSidebarBottom;
        private System.Windows.Forms.Label lblPreviewBadge;
        private System.Windows.Forms.Panel pnlSidebarDivider;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.ContextMenuStrip cmsAccount;
        private System.Windows.Forms.ToolStripMenuItem tsmiProfile;
        private System.Windows.Forms.ToolStripMenuItem tsmiMyListings;
        private System.Windows.Forms.ToolStripMenuItem tsmiFavorites;
        private System.Windows.Forms.ToolStripSeparator tssAccount;
        private System.Windows.Forms.ToolStripMenuItem tsmiLogout;
    }
}
