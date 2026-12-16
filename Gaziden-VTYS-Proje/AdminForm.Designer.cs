namespace Gaziden_VTYS_Proje
{
    partial class AdminForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                CleanupAdminResources();
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlHeaderLeft = new System.Windows.Forms.Panel();
            this.pnlAdminShieldIcon = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblAdminTitle = new System.Windows.Forms.Label();
            this.pnlHeaderRight = new System.Windows.Forms.Panel();
            this.pnlAdminAvatar = new System.Windows.Forms.Panel();
            this.lblAdminName = new System.Windows.Forms.Label();
            this.lblAdminRole = new System.Windows.Forms.Label();
            this.btnAccount = new System.Windows.Forms.Button();
            this.cmsAccount = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmiDashboard = new System.Windows.Forms.ToolStripMenuItem();
            this.tssAccountDivider = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlSidebarTop = new System.Windows.Forms.Panel();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnUserManagement = new System.Windows.Forms.Button();
            this.btnListingManagement = new System.Windows.Forms.Button();
            this.btnVehicleManagement = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.pnlSidebarBottom = new System.Windows.Forms.Panel();
            this.pnlSidebarDivider = new System.Windows.Forms.Panel();
            this.lblPreviewMode = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblVersion = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();

            this.pnlHeader.SuspendLayout();
            this.pnlHeaderLeft.SuspendLayout();
            this.pnlHeaderRight.SuspendLayout();
            this.cmsAccount.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlSidebarTop.SuspendLayout();
            this.pnlSidebarBottom.SuspendLayout();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(255, 214, 0);
            this.pnlHeader.Controls.Add(this.pnlHeaderLeft);
            this.pnlHeader.Controls.Add(this.pnlHeaderRight);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(20, 0, 20, 0);
            this.pnlHeader.Size = new System.Drawing.Size(1424, 68);
            this.pnlHeader.TabIndex = 0;

            // pnlHeaderLeft
            this.pnlHeaderLeft.Controls.Add(this.pnlAdminShieldIcon);
            this.pnlHeaderLeft.Controls.Add(this.lblBrand);
            this.pnlHeaderLeft.Controls.Add(this.lblAdminTitle);
            this.pnlHeaderLeft.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlHeaderLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlHeaderLeft.Location = new System.Drawing.Point(20, 0);
            this.pnlHeaderLeft.Name = "pnlHeaderLeft";
            this.pnlHeaderLeft.Size = new System.Drawing.Size(340, 68);
            this.pnlHeaderLeft.TabIndex = 0;
            this.pnlHeaderLeft.Click += new System.EventHandler(this.BtnDashboard_Click);

            // pnlAdminShieldIcon
            this.pnlAdminShieldIcon.Location = new System.Drawing.Point(0, 20);
            this.pnlAdminShieldIcon.Name = "pnlAdminShieldIcon";
            this.pnlAdminShieldIcon.Size = new System.Drawing.Size(28, 28);
            this.pnlAdminShieldIcon.TabIndex = 0;
            this.pnlAdminShieldIcon.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlAdminShieldIcon_Paint);
            this.pnlAdminShieldIcon.Click += new System.EventHandler(this.BtnDashboard_Click);

            // lblBrand
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblBrand.Location = new System.Drawing.Point(34, 17);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(108, 31);
            this.lblBrand.TabIndex = 1;
            this.lblBrand.Text = "Gaziden";
            this.lblBrand.Click += new System.EventHandler(this.BtnDashboard_Click);

            // lblAdminTitle
            this.lblAdminTitle.AutoSize = true;
            this.lblAdminTitle.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblAdminTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 8.75F, System.Drawing.FontStyle.Bold);
            this.lblAdminTitle.ForeColor = System.Drawing.Color.FromArgb(255, 214, 0);
            this.lblAdminTitle.Location = new System.Drawing.Point(150, 22);
            this.lblAdminTitle.Name = "lblAdminTitle";
            this.lblAdminTitle.Padding = new System.Windows.Forms.Padding(8, 3, 8, 3);
            this.lblAdminTitle.Size = new System.Drawing.Size(124, 21);
            this.lblAdminTitle.TabIndex = 2;
            this.lblAdminTitle.Text = "Yönetim Paneli";
            this.lblAdminTitle.Click += new System.EventHandler(this.BtnDashboard_Click);

            // pnlHeaderRight
            this.pnlHeaderRight.BackColor = System.Drawing.Color.FromArgb(242, 203, 0);
            this.pnlHeaderRight.Controls.Add(this.pnlAdminAvatar);
            this.pnlHeaderRight.Controls.Add(this.lblAdminName);
            this.pnlHeaderRight.Controls.Add(this.lblAdminRole);
            this.pnlHeaderRight.Controls.Add(this.btnAccount);
            this.pnlHeaderRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlHeaderRight.Location = new System.Drawing.Point(1084, 10);
            this.pnlHeaderRight.Name = "pnlHeaderRight";
            this.pnlHeaderRight.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.pnlHeaderRight.Size = new System.Drawing.Size(320, 68);
            this.pnlHeaderRight.TabIndex = 1;

            // pnlAdminAvatar
            this.pnlAdminAvatar.Location = new System.Drawing.Point(12, 16);
            this.pnlAdminAvatar.Name = "pnlAdminAvatar";
            this.pnlAdminAvatar.Size = new System.Drawing.Size(36, 36);
            this.pnlAdminAvatar.TabIndex = 0;
            this.pnlAdminAvatar.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlAdminAvatar_Paint);

            // lblAdminName
            this.lblAdminName.AutoEllipsis = true;
            this.lblAdminName.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAdminName.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblAdminName.Location = new System.Drawing.Point(56, 14);
            this.lblAdminName.Name = "lblAdminName";
            this.lblAdminName.Size = new System.Drawing.Size(196, 20);
            this.lblAdminName.TabIndex = 1;
            this.lblAdminName.Text = "Ahmet Yılmaz";

            // lblAdminRole
            this.lblAdminRole.AutoEllipsis = true;
            this.lblAdminRole.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular);
            this.lblAdminRole.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblAdminRole.Location = new System.Drawing.Point(56, 34);
            this.lblAdminRole.Name = "lblAdminRole";
            this.lblAdminRole.Size = new System.Drawing.Size(196, 18);
            this.lblAdminRole.TabIndex = 2;
            this.lblAdminRole.Text = "Yönetici (Önizleme)";

            // btnAccount
            this.btnAccount.BackColor = System.Drawing.Color.Transparent;
            this.btnAccount.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAccount.FlatAppearance.BorderSize = 0;
            this.btnAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAccount.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnAccount.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnAccount.Location = new System.Drawing.Point(258, 16);
            this.btnAccount.Name = "btnAccount";
            this.btnAccount.Size = new System.Drawing.Size(54, 36);
            this.btnAccount.TabIndex = 3;
            this.btnAccount.Text = "▾";
            this.btnAccount.UseVisualStyleBackColor = false;
            this.btnAccount.Click += new System.EventHandler(this.BtnAccount_Click);

            // cmsAccount
            this.cmsAccount.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tsmiDashboard,
                this.tssAccountDivider,
                this.tsmiLogout});
            this.cmsAccount.Name = "cmsAccount";
            this.cmsAccount.Size = new System.Drawing.Size(176, 54);

            this.tsmiDashboard.Name = "tsmiDashboard";
            this.tsmiDashboard.Size = new System.Drawing.Size(175, 22);
            this.tsmiDashboard.Text = "Yönetim Paneli";
            this.tsmiDashboard.Click += new System.EventHandler(this.BtnDashboard_Click);

            this.tssAccountDivider.Name = "tssAccountDivider";
            this.tssAccountDivider.Size = new System.Drawing.Size(172, 6);

            this.tsmiLogout.Name = "tsmiLogout";
            this.tsmiLogout.Size = new System.Drawing.Size(175, 22);
            this.tsmiLogout.Text = "Çıkış Yap";
            this.tsmiLogout.Click += new System.EventHandler(this.BtnLogout_Click);

            // pnlSidebar
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.pnlSidebar.Controls.Add(this.pnlSidebarTop);
            this.pnlSidebar.Controls.Add(this.pnlSidebarBottom);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 68);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Padding = new System.Windows.Forms.Padding(12, 18, 12, 14);
            this.pnlSidebar.Size = new System.Drawing.Size(244, 793);
            this.pnlSidebar.TabIndex = 1;

            // pnlSidebarTop
            this.pnlSidebarTop.Controls.Add(this.btnReports);
            this.pnlSidebarTop.Controls.Add(this.btnVehicleManagement);
            this.pnlSidebarTop.Controls.Add(this.btnListingManagement);
            this.pnlSidebarTop.Controls.Add(this.btnUserManagement);
            this.pnlSidebarTop.Controls.Add(this.btnDashboard);
            this.pnlSidebarTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSidebarTop.Location = new System.Drawing.Point(12, 18);
            this.pnlSidebarTop.Name = "pnlSidebarTop";
            this.pnlSidebarTop.Size = new System.Drawing.Size(220, 625);
            this.pnlSidebarTop.TabIndex = 0;

            ConfigureNavButton(this.btnDashboard, "btnDashboard", "Genel Bakış", "dashboard", 0);
            this.btnDashboard.Click += new System.EventHandler(this.BtnDashboard_Click);

            ConfigureNavButton(this.btnUserManagement, "btnUserManagement", "Kullanıcı Yönetimi", "users", 1);
            this.btnUserManagement.Click += new System.EventHandler(this.BtnUserManagement_Click);

            ConfigureNavButton(this.btnListingManagement, "btnListingManagement", "İlan Yönetimi", "listings", 2);
            this.btnListingManagement.Click += new System.EventHandler(this.BtnListingManagement_Click);

            ConfigureNavButton(this.btnVehicleManagement, "btnVehicleManagement", "Marka ve Model Yönetimi", "vehicles", 3);
            this.btnVehicleManagement.Click += new System.EventHandler(this.BtnVehicleManagement_Click);

            ConfigureNavButton(this.btnReports, "btnReports", "Raporlar ve İstatistikler", "reports", 4);
            this.btnReports.Click += new System.EventHandler(this.BtnReports_Click);

            // pnlSidebarBottom
            this.pnlSidebarBottom.Controls.Add(this.lblVersion);
            this.pnlSidebarBottom.Controls.Add(this.btnLogout);
            this.pnlSidebarBottom.Controls.Add(this.lblPreviewMode);
            this.pnlSidebarBottom.Controls.Add(this.pnlSidebarDivider);
            this.pnlSidebarBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlSidebarBottom.Location = new System.Drawing.Point(12, 643);
            this.pnlSidebarBottom.Name = "pnlSidebarBottom";
            this.pnlSidebarBottom.Size = new System.Drawing.Size(220, 136);
            this.pnlSidebarBottom.TabIndex = 1;

            // pnlSidebarDivider
            this.pnlSidebarDivider.BackColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.pnlSidebarDivider.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSidebarDivider.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebarDivider.Name = "pnlSidebarDivider";
            this.pnlSidebarDivider.Size = new System.Drawing.Size(220, 1);

            // lblPreviewMode
            this.lblPreviewMode.BackColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.lblPreviewMode.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPreviewMode.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblPreviewMode.ForeColor = System.Drawing.Color.FromArgb(255, 214, 0);
            this.lblPreviewMode.Height = 30;
            this.lblPreviewMode.Margin = new System.Windows.Forms.Padding(0, 10, 0, 8);
            this.lblPreviewMode.Name = "lblPreviewMode";
            this.lblPreviewMode.Text = "";
            this.lblPreviewMode.Visible = false;
            this.lblPreviewMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // btnLogout
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.btnLogout.Height = 44;
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Padding = new System.Windows.Forms.Padding(42, 0, 10, 0);
            this.btnLogout.TabIndex = 0;
            this.btnLogout.Tag = "logout";
            this.btnLogout.Text = "Çıkış Yap";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.BtnLogout_Click);
            this.btnLogout.Paint += new System.Windows.Forms.PaintEventHandler(this.SidebarNavButton_Paint);

            // lblVersion
            this.lblVersion.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblVersion.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular);
            this.lblVersion.ForeColor = System.Drawing.Color.FromArgb(156, 163, 175);
            this.lblVersion.Height = 24;
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Text = "Gaziden v0.1.0";
            this.lblVersion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // pnlContent
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(244, 68);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1180, 793);
            this.pnlContent.TabIndex = 2;

            // AdminForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(1424, 861);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "AdminForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gaziden - Yönetim Paneli";

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeaderLeft.ResumeLayout(false);
            this.pnlHeaderLeft.PerformLayout();
            this.pnlHeaderRight.ResumeLayout(false);
            this.cmsAccount.ResumeLayout(false);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebarTop.ResumeLayout(false);
            this.pnlSidebarBottom.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void ConfigureNavButton(
            System.Windows.Forms.Button button,
            string name,
            string text,
            string iconKey,
            int tabIndex)
        {
            button.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            button.Cursor = System.Windows.Forms.Cursors.Hand;
            button.Dock = System.Windows.Forms.DockStyle.Top;
            button.FlatAppearance.BorderSize = 0;
            button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            button.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            button.ForeColor = System.Drawing.Color.FromArgb(229, 231, 235);
            button.Height = 46;
            button.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            button.Name = name;
            button.Padding = new System.Windows.Forms.Padding(42, 0, 10, 0);
            button.TabIndex = tabIndex;
            button.Tag = iconKey;
            button.Text = text;
            button.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            button.UseVisualStyleBackColor = false;
            button.Paint += new System.Windows.Forms.PaintEventHandler(this.SidebarNavButton_Paint);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlHeaderLeft;
        private System.Windows.Forms.Panel pnlAdminShieldIcon;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblAdminTitle;
        private System.Windows.Forms.Panel pnlHeaderRight;
        private System.Windows.Forms.Panel pnlAdminAvatar;
        private System.Windows.Forms.Label lblAdminName;
        private System.Windows.Forms.Label lblAdminRole;
        private System.Windows.Forms.Button btnAccount;
        private System.Windows.Forms.ContextMenuStrip cmsAccount;
        private System.Windows.Forms.ToolStripMenuItem tsmiDashboard;
        private System.Windows.Forms.ToolStripSeparator tssAccountDivider;
        private System.Windows.Forms.ToolStripMenuItem tsmiLogout;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlSidebarTop;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnUserManagement;
        private System.Windows.Forms.Button btnListingManagement;
        private System.Windows.Forms.Button btnVehicleManagement;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Panel pnlSidebarBottom;
        private System.Windows.Forms.Panel pnlSidebarDivider;
        private System.Windows.Forms.Label lblPreviewMode;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Panel pnlContent;
    }
}
