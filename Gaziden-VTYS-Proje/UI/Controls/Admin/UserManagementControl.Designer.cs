namespace Gaziden_VTYS_Proje.UI.Controls.Admin
{
    partial class UserManagementControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle avatarCellStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this.pnlRoot = new System.Windows.Forms.Panel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlHeaderLeft = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.pnlHeaderRight = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnCreateUser = new System.Windows.Forms.Button();
            this.pnlStatistics = new System.Windows.Forms.TableLayoutPanel();
            this.pnlStatTotal = new System.Windows.Forms.Panel();
            this.pnlStatTotalIcon = new System.Windows.Forms.Panel();
            this.lblStatTotalCaption = new System.Windows.Forms.Label();
            this.lblTotalUsers = new System.Windows.Forms.Label();
            this.pnlStatStandard = new System.Windows.Forms.Panel();
            this.pnlStatStandardIcon = new System.Windows.Forms.Panel();
            this.lblStatStandardCaption = new System.Windows.Forms.Label();
            this.lblStandardUsers = new System.Windows.Forms.Label();
            this.pnlStatAdmin = new System.Windows.Forms.Panel();
            this.pnlStatAdminIcon = new System.Windows.Forms.Panel();
            this.lblStatAdminCaption = new System.Windows.Forms.Label();
            this.lblAdminUsers = new System.Windows.Forms.Label();
            this.pnlStatInactive = new System.Windows.Forms.Panel();
            this.pnlStatInactiveIcon = new System.Windows.Forms.Panel();
            this.lblStatInactiveCaption = new System.Windows.Forms.Label();
            this.lblInactiveUsers = new System.Windows.Forms.Label();
            this.pnlFilterCard = new System.Windows.Forms.Panel();
            this.tlpFilters = new System.Windows.Forms.TableLayoutPanel();
            this.lblSearchCap = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblRoleCap = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.lblStatusCap = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblSortCap = new System.Windows.Forms.Label();
            this.cmbSort = new System.Windows.Forms.ComboBox();
            this.lblStartDateCap = new System.Windows.Forms.Label();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.lblEndDateCap = new System.Windows.Forms.Label();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.pnlFilterButtons = new System.Windows.Forms.Panel();
            this.btnFilter = new System.Windows.Forms.Button();
            this.btnClearFilters = new System.Windows.Forms.Button();
            this.pnlFilterStatusBar = new System.Windows.Forms.Panel();
            this.lblFilterError = new System.Windows.Forms.Label();
            this.lblResultCount = new System.Windows.Forms.Label();
            this.pnlTableHost = new System.Windows.Forms.Panel();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.colAvatar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUserId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRole = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colListingCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCreatedAt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActions = new System.Windows.Forms.DataGridViewButtonColumn();
            this.pnlEmptyState = new System.Windows.Forms.Panel();
            this.lblEmptyTitle = new System.Windows.Forms.Label();
            this.lblEmptyDescription = new System.Windows.Forms.Label();
            this.btnEmptyClear = new System.Windows.Forms.Button();
            this.cmsUserActions = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.miView = new System.Windows.Forms.ToolStripMenuItem();
            this.miEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.miChangeRole = new System.Windows.Forms.ToolStripMenuItem();
            this.tssActions1 = new System.Windows.Forms.ToolStripSeparator();
            this.miDeactivate = new System.Windows.Forms.ToolStripMenuItem();
            this.miActivate = new System.Windows.Forms.ToolStripMenuItem();
            this.tssActions2 = new System.Windows.Forms.ToolStripSeparator();
            this.miDelete = new System.Windows.Forms.ToolStripMenuItem();

            this.pnlRoot.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlHeaderLeft.SuspendLayout();
            this.pnlHeaderRight.SuspendLayout();
            this.pnlStatistics.SuspendLayout();
            this.pnlStatTotal.SuspendLayout();
            this.pnlStatStandard.SuspendLayout();
            this.pnlStatAdmin.SuspendLayout();
            this.pnlStatInactive.SuspendLayout();
            this.pnlFilterCard.SuspendLayout();
            this.tlpFilters.SuspendLayout();
            this.pnlFilterButtons.SuspendLayout();
            this.pnlFilterStatusBar.SuspendLayout();
            this.pnlTableHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.pnlEmptyState.SuspendLayout();
            this.cmsUserActions.SuspendLayout();
            this.SuspendLayout();

            // pnlRoot
            this.pnlRoot.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.pnlRoot.Controls.Add(this.pnlTableHost);
            this.pnlRoot.Controls.Add(this.pnlFilterCard);
            this.pnlRoot.Controls.Add(this.pnlStatistics);
            this.pnlRoot.Controls.Add(this.pnlHeader);
            this.pnlRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRoot.Padding = new System.Windows.Forms.Padding(24, 18, 24, 18);
            this.pnlRoot.Name = "pnlRoot";

            // pnlHeader
            this.pnlHeader.Controls.Add(this.pnlHeaderLeft);
            this.pnlHeader.Controls.Add(this.pnlHeaderRight);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height = 62;
            this.pnlHeader.Name = "pnlHeader";

            this.pnlHeaderRight.Controls.Add(this.btnRefresh);
            this.pnlHeaderRight.Controls.Add(this.btnCreateUser);
            this.pnlHeaderRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlHeaderRight.Width = 316;
            this.pnlHeaderRight.Name = "pnlHeaderRight";

            this.btnRefresh.BackColor = System.Drawing.Color.White;
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(209, 213, 219);
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnRefresh.Location = new System.Drawing.Point(8, 8);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(136, 38);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Verileri Yenile";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);

            this.btnCreateUser.BackColor = System.Drawing.Color.FromArgb(255, 214, 0);
            this.btnCreateUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreateUser.FlatAppearance.BorderSize = 0;
            this.btnCreateUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateUser.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold);
            this.btnCreateUser.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnCreateUser.Location = new System.Drawing.Point(154, 8);
            this.btnCreateUser.Name = "btnCreateUser";
            this.btnCreateUser.Size = new System.Drawing.Size(160, 38);
            this.btnCreateUser.TabIndex = 0;
            this.btnCreateUser.Text = "+ Yeni Kullanıcı";
            this.btnCreateUser.UseVisualStyleBackColor = false;
            this.btnCreateUser.Click += new System.EventHandler(this.BtnCreateUser_Click);

            this.pnlHeaderLeft.Controls.Add(this.lblDescription);
            this.pnlHeaderLeft.Controls.Add(this.lblTitle);
            this.pnlHeaderLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeaderLeft.Name = "pnlHeaderLeft";

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Kullanıcı Yönetimi";

            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblDescription.Location = new System.Drawing.Point(2, 34);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Text = "Platformdaki kullanıcı hesaplarını görüntüleyin ve yönetin.";

            // pnlStatistics (4 stat cards)
            this.pnlStatistics.ColumnCount = 4;
            this.pnlStatistics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlStatistics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlStatistics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlStatistics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlStatistics.Controls.Add(this.pnlStatTotal, 0, 0);
            this.pnlStatistics.Controls.Add(this.pnlStatStandard, 1, 0);
            this.pnlStatistics.Controls.Add(this.pnlStatAdmin, 2, 0);
            this.pnlStatistics.Controls.Add(this.pnlStatInactive, 3, 0);
            this.pnlStatistics.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStatistics.Height = 104;
            this.pnlStatistics.Padding = new System.Windows.Forms.Padding(0, 8, 0, 12);
            this.pnlStatistics.Name = "pnlStatistics";
            this.pnlStatistics.RowCount = 1;
            this.pnlStatistics.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            ConfigureStatCard(this.pnlStatTotal, this.pnlStatTotalIcon, this.lblStatTotalCaption, this.lblTotalUsers, "pnlStatTotal", "users", "Toplam Kullanıcı", new System.Windows.Forms.Padding(0, 0, 10, 0));
            ConfigureStatCard(this.pnlStatStandard, this.pnlStatStandardIcon, this.lblStatStandardCaption, this.lblStandardUsers, "pnlStatStandard", "profile", "Standart Kullanıcı", new System.Windows.Forms.Padding(0, 0, 10, 0));
            ConfigureStatCard(this.pnlStatAdmin, this.pnlStatAdminIcon, this.lblStatAdminCaption, this.lblAdminUsers, "pnlStatAdmin", "shield", "Yönetici", new System.Windows.Forms.Padding(0, 0, 10, 0));
            ConfigureStatCard(this.pnlStatInactive, this.pnlStatInactiveIcon, this.lblStatInactiveCaption, this.lblInactiveUsers, "pnlStatInactive", "dashboard", "Pasif Hesap", new System.Windows.Forms.Padding(0));

            this.lblTotalUsers.Name = "lblTotalUsers";
            this.lblStandardUsers.Name = "lblStandardUsers";
            this.lblAdminUsers.Name = "lblAdminUsers";
            this.lblInactiveUsers.Name = "lblInactiveUsers";

            // pnlFilterCard
            this.pnlFilterCard.BackColor = System.Drawing.Color.White;
            this.pnlFilterCard.Controls.Add(this.pnlFilterStatusBar);
            this.pnlFilterCard.Controls.Add(this.tlpFilters);
            this.pnlFilterCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilterCard.Height = 148;
            this.pnlFilterCard.Padding = new System.Windows.Forms.Padding(16, 10, 16, 8);
            this.pnlFilterCard.Name = "pnlFilterCard";
            this.pnlFilterCard.Paint += new System.Windows.Forms.PaintEventHandler(this.CardBorder_Paint);

            // tlpFilters (4 columns x 4 rows: label/input x 2)
            this.tlpFilters.ColumnCount = 4;
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22F));
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22F));
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 24F));
            this.tlpFilters.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpFilters.Height = 104;
            this.tlpFilters.Name = "tlpFilters";
            this.tlpFilters.RowCount = 4;
            this.tlpFilters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 18F));
            this.tlpFilters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpFilters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 18F));
            this.tlpFilters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));

            this.lblSearchCap.Text = "Genel Arama"; this.lblSearchCap.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold); this.lblSearchCap.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128); this.lblSearchCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRoleCap.Text = "Kullanıcı Rolü"; this.lblRoleCap.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold); this.lblRoleCap.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128); this.lblRoleCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatusCap.Text = "Hesap Durumu"; this.lblStatusCap.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold); this.lblStatusCap.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128); this.lblStatusCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSortCap.Text = "Sıralama"; this.lblSortCap.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold); this.lblSortCap.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128); this.lblSortCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStartDateCap.Text = "Üyelik Başlangıç Tarihi"; this.lblStartDateCap.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold); this.lblStartDateCap.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128); this.lblStartDateCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEndDateCap.Text = "Üyelik Bitiş Tarihi"; this.lblEndDateCap.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold); this.lblEndDateCap.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128); this.lblEndDateCap.Dock = System.Windows.Forms.DockStyle.Fill;

            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(0, 2, 10, 4);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtSearch_KeyDown);

            this.cmbRole.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.cmbRole.Margin = new System.Windows.Forms.Padding(0, 2, 10, 4);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.SelectedIndexChanged += new System.EventHandler(this.FilterControl_Changed);

            this.cmbStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.cmbStatus.Margin = new System.Windows.Forms.Padding(0, 2, 10, 4);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.FilterControl_Changed);

            this.cmbSort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbSort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSort.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.cmbSort.Margin = new System.Windows.Forms.Padding(0, 2, 0, 4);
            this.cmbSort.Name = "cmbSort";
            this.cmbSort.SelectedIndexChanged += new System.EventHandler(this.FilterControl_Changed);

            this.dtpStartDate.Checked = false;
            this.dtpStartDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartDate.Margin = new System.Windows.Forms.Padding(0, 2, 10, 4);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.ShowCheckBox = true;

            this.dtpEndDate.Checked = false;
            this.dtpEndDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEndDate.Margin = new System.Windows.Forms.Padding(0, 2, 10, 4);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.ShowCheckBox = true;

            this.pnlFilterButtons.Controls.Add(this.btnClearFilters);
            this.pnlFilterButtons.Controls.Add(this.btnFilter);
            this.pnlFilterButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFilterButtons.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);

            this.btnFilter.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFilter.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnFilter.FlatAppearance.BorderSize = 0;
            this.btnFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFilter.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnFilter.ForeColor = System.Drawing.Color.White;
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Width = 104;
            this.btnFilter.Text = "Filtrele";
            this.btnFilter.UseVisualStyleBackColor = false;
            this.btnFilter.Click += new System.EventHandler(this.BtnFilter_Click);

            this.btnClearFilters.BackColor = System.Drawing.Color.White;
            this.btnClearFilters.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearFilters.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnClearFilters.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(209, 213, 219);
            this.btnClearFilters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearFilters.Font = new System.Drawing.Font("Segoe UI Semibold", 8.75F, System.Drawing.FontStyle.Bold);
            this.btnClearFilters.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnClearFilters.Name = "btnClearFilters";
            this.btnClearFilters.Width = 132;
            this.btnClearFilters.Text = "Filtreleri Temizle";
            this.btnClearFilters.UseVisualStyleBackColor = false;
            this.btnClearFilters.Click += new System.EventHandler(this.BtnClearFilters_Click);

            this.tlpFilters.Controls.Add(this.lblSearchCap, 0, 0);
            this.tlpFilters.Controls.Add(this.lblRoleCap, 1, 0);
            this.tlpFilters.Controls.Add(this.lblStatusCap, 2, 0);
            this.tlpFilters.Controls.Add(this.lblSortCap, 3, 0);
            this.tlpFilters.Controls.Add(this.txtSearch, 0, 1);
            this.tlpFilters.Controls.Add(this.cmbRole, 1, 1);
            this.tlpFilters.Controls.Add(this.cmbStatus, 2, 1);
            this.tlpFilters.Controls.Add(this.cmbSort, 3, 1);
            this.tlpFilters.Controls.Add(this.lblStartDateCap, 0, 2);
            this.tlpFilters.Controls.Add(this.lblEndDateCap, 1, 2);
            this.tlpFilters.Controls.Add(this.dtpStartDate, 0, 3);
            this.tlpFilters.Controls.Add(this.dtpEndDate, 1, 3);
            this.tlpFilters.Controls.Add(this.pnlFilterButtons, 2, 3);
            this.tlpFilters.SetColumnSpan(this.pnlFilterButtons, 2);

            // pnlFilterStatusBar
            this.pnlFilterStatusBar.Controls.Add(this.lblFilterError);
            this.pnlFilterStatusBar.Controls.Add(this.lblResultCount);
            this.pnlFilterStatusBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFilterStatusBar.Height = 24;

            this.lblFilterError.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFilterError.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFilterError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblFilterError.Name = "lblFilterError";
            this.lblFilterError.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblResultCount.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblResultCount.Font = new System.Drawing.Font("Segoe UI Semibold", 8.75F, System.Drawing.FontStyle.Bold);
            this.lblResultCount.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblResultCount.Name = "lblResultCount";
            this.lblResultCount.Width = 220;
            this.lblResultCount.Text = "0 kullanıcı bulundu";
            this.lblResultCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // pnlTableHost
            this.pnlTableHost.BackColor = System.Drawing.Color.White;
            this.pnlTableHost.Controls.Add(this.pnlEmptyState);
            this.pnlTableHost.Controls.Add(this.dgvUsers);
            this.pnlTableHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTableHost.Padding = new System.Windows.Forms.Padding(1, 14, 1, 1);
            this.pnlTableHost.Name = "pnlTableHost";

            // dgvUsers
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AllowUserToDeleteRows = false;
            this.dgvUsers.AllowUserToResizeRows = false;
            this.dgvUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsers.BackgroundColor = System.Drawing.Color.White;
            this.dgvUsers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvUsers.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvUsers.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            headerStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 8.75F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.dgvUsers.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvUsers.ColumnHeadersHeight = 38;
            this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvUsers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colAvatar,
                this.colUserId,
                this.colFullName,
                this.colEmail,
                this.colPhone,
                this.colRole,
                this.colStatus,
                this.colListingCount,
                this.colCreatedAt,
                this.colActions});
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(255, 247, 204);
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.dgvUsers.DefaultCellStyle = cellStyle;
            altCellStyle.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.dgvUsers.AlternatingRowsDefaultCellStyle = altCellStyle;
            this.dgvUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUsers.EnableHeadersVisualStyles = false;
            this.dgvUsers.GridColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.dgvUsers.MultiSelect = false;
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RowHeadersVisible = false;
            this.dgvUsers.RowTemplate.Height = 42;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvUsers_CellClick);
            this.dgvUsers.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvUsers_CellDoubleClick);
            this.dgvUsers.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvUsers_CellFormatting);
            this.dgvUsers.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.DgvUsers_CellMouseDown);

            avatarCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            avatarCellStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 8.75F, System.Drawing.FontStyle.Bold);
            this.colAvatar.DefaultCellStyle = avatarCellStyle;
            this.colAvatar.FillWeight = 6F; this.colAvatar.HeaderText = "Avatar"; this.colAvatar.Name = "colAvatar";
            this.colUserId.FillWeight = 8F; this.colUserId.HeaderText = "Kullanıcı No"; this.colUserId.Name = "colUserId";
            this.colFullName.FillWeight = 15F; this.colFullName.HeaderText = "Ad Soyad"; this.colFullName.Name = "colFullName";
            this.colEmail.FillWeight = 18F; this.colEmail.HeaderText = "E-posta"; this.colEmail.Name = "colEmail";
            this.colPhone.FillWeight = 12F; this.colPhone.HeaderText = "Telefon"; this.colPhone.Name = "colPhone";
            this.colRole.FillWeight = 12F; this.colRole.HeaderText = "Rol"; this.colRole.Name = "colRole";
            this.colStatus.FillWeight = 7F; this.colStatus.HeaderText = "Durum"; this.colStatus.Name = "colStatus";
            this.colListingCount.FillWeight = 7F; this.colListingCount.HeaderText = "İlanlar"; this.colListingCount.Name = "colListingCount";
            this.colCreatedAt.FillWeight = 9F; this.colCreatedAt.HeaderText = "Üyelik Tarihi"; this.colCreatedAt.Name = "colCreatedAt";
            this.colActions.FillWeight = 9F; this.colActions.HeaderText = "İşlemler"; this.colActions.Name = "colActions";
            this.colActions.Text = "İşlemler ▾";
            this.colActions.UseColumnTextForButtonValue = true;

            // pnlEmptyState
            this.pnlEmptyState.BackColor = System.Drawing.Color.White;
            this.pnlEmptyState.Controls.Add(this.btnEmptyClear);
            this.pnlEmptyState.Controls.Add(this.lblEmptyDescription);
            this.pnlEmptyState.Controls.Add(this.lblEmptyTitle);
            this.pnlEmptyState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEmptyState.Name = "pnlEmptyState";
            this.pnlEmptyState.Visible = false;

            this.lblEmptyTitle.AutoSize = false;
            this.lblEmptyTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEmptyTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.lblEmptyTitle.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblEmptyTitle.Height = 64;
            this.lblEmptyTitle.Padding = new System.Windows.Forms.Padding(0, 28, 0, 0);
            this.lblEmptyTitle.Text = "Kriterlere uygun kullanıcı bulunamadı";
            this.lblEmptyTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblEmptyDescription.AutoSize = false;
            this.lblEmptyDescription.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEmptyDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblEmptyDescription.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblEmptyDescription.Height = 34;
            this.lblEmptyDescription.Text = "Arama veya filtre kriterlerinizi değiştirerek tekrar deneyebilirsiniz.";
            this.lblEmptyDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.btnEmptyClear.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnEmptyClear.BackColor = System.Drawing.Color.FromArgb(255, 214, 0);
            this.btnEmptyClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEmptyClear.FlatAppearance.BorderSize = 0;
            this.btnEmptyClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEmptyClear.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold);
            this.btnEmptyClear.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnEmptyClear.Location = new System.Drawing.Point(490, 114);
            this.btnEmptyClear.Name = "btnEmptyClear";
            this.btnEmptyClear.Size = new System.Drawing.Size(156, 38);
            this.btnEmptyClear.Text = "Filtreleri Temizle";
            this.btnEmptyClear.UseVisualStyleBackColor = false;
            this.btnEmptyClear.Click += new System.EventHandler(this.BtnClearFilters_Click);

            // cmsUserActions
            this.cmsUserActions.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.miView,
                this.miEdit,
                this.miChangeRole,
                this.tssActions1,
                this.miDeactivate,
                this.miActivate,
                this.tssActions2,
                this.miDelete});
            this.cmsUserActions.Name = "cmsUserActions";

            this.miView.Name = "miView"; this.miView.Text = "Görüntüle"; this.miView.Click += new System.EventHandler(this.MiView_Click);
            this.miEdit.Name = "miEdit"; this.miEdit.Text = "Düzenle"; this.miEdit.Click += new System.EventHandler(this.MiEdit_Click);
            this.miChangeRole.Name = "miChangeRole"; this.miChangeRole.Text = "Rolü Değiştir"; this.miChangeRole.Click += new System.EventHandler(this.MiChangeRole_Click);
            this.miDeactivate.Name = "miDeactivate"; this.miDeactivate.Text = "Hesabı Pasifleştir"; this.miDeactivate.Click += new System.EventHandler(this.MiDeactivate_Click);
            this.miActivate.Name = "miActivate"; this.miActivate.Text = "Hesabı Etkinleştir"; this.miActivate.Click += new System.EventHandler(this.MiActivate_Click);
            this.miDelete.Name = "miDelete"; this.miDelete.Text = "Sil"; this.miDelete.Click += new System.EventHandler(this.MiDelete_Click);

            // UserManagementControl
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.Controls.Add(this.pnlRoot);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "UserManagementControl";
            this.Size = new System.Drawing.Size(1160, 820);

            this.pnlRoot.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeaderLeft.ResumeLayout(false);
            this.pnlHeaderLeft.PerformLayout();
            this.pnlHeaderRight.ResumeLayout(false);
            this.pnlStatistics.ResumeLayout(false);
            this.pnlStatTotal.ResumeLayout(false);
            this.pnlStatStandard.ResumeLayout(false);
            this.pnlStatAdmin.ResumeLayout(false);
            this.pnlStatInactive.ResumeLayout(false);
            this.pnlFilterCard.ResumeLayout(false);
            this.tlpFilters.ResumeLayout(false);
            this.tlpFilters.PerformLayout();
            this.pnlFilterButtons.ResumeLayout(false);
            this.pnlFilterStatusBar.ResumeLayout(false);
            this.pnlTableHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.pnlEmptyState.ResumeLayout(false);
            this.cmsUserActions.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void ConfigureStatCard(
            System.Windows.Forms.Panel card,
            System.Windows.Forms.Panel iconPanel,
            System.Windows.Forms.Label captionLabel,
            System.Windows.Forms.Label valueLabel,
            string cardName,
            string iconKey,
            string caption,
            System.Windows.Forms.Padding margin)
        {
            card.BackColor = System.Drawing.Color.White;
            card.Dock = System.Windows.Forms.DockStyle.Fill;
            card.Margin = margin;
            card.Name = cardName;
            card.Paint += new System.Windows.Forms.PaintEventHandler(this.CardBorder_Paint);

            iconPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            iconPanel.Location = new System.Drawing.Point(card.Width - 36, 12);
            iconPanel.Size = new System.Drawing.Size(24, 24);
            iconPanel.Tag = iconKey;
            iconPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.StatIcon_Paint);

            captionLabel.AutoSize = true;
            captionLabel.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            captionLabel.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            captionLabel.Location = new System.Drawing.Point(14, 12);
            captionLabel.Text = caption;

            valueLabel.AutoSize = true;
            valueLabel.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            valueLabel.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            valueLabel.Location = new System.Drawing.Point(12, 36);
            valueLabel.Text = "0";

            card.Controls.Add(iconPanel);
            card.Controls.Add(captionLabel);
            card.Controls.Add(valueLabel);
        }

        #endregion

        private System.Windows.Forms.Panel pnlRoot;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlHeaderLeft;
        private System.Windows.Forms.Panel pnlHeaderRight;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Button btnCreateUser;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.TableLayoutPanel pnlStatistics;
        private System.Windows.Forms.Panel pnlStatTotal;
        private System.Windows.Forms.Panel pnlStatTotalIcon;
        private System.Windows.Forms.Label lblStatTotalCaption;
        private System.Windows.Forms.Label lblTotalUsers;
        private System.Windows.Forms.Panel pnlStatStandard;
        private System.Windows.Forms.Panel pnlStatStandardIcon;
        private System.Windows.Forms.Label lblStatStandardCaption;
        private System.Windows.Forms.Label lblStandardUsers;
        private System.Windows.Forms.Panel pnlStatAdmin;
        private System.Windows.Forms.Panel pnlStatAdminIcon;
        private System.Windows.Forms.Label lblStatAdminCaption;
        private System.Windows.Forms.Label lblAdminUsers;
        private System.Windows.Forms.Panel pnlStatInactive;
        private System.Windows.Forms.Panel pnlStatInactiveIcon;
        private System.Windows.Forms.Label lblStatInactiveCaption;
        private System.Windows.Forms.Label lblInactiveUsers;
        private System.Windows.Forms.Panel pnlFilterCard;
        private System.Windows.Forms.TableLayoutPanel tlpFilters;
        private System.Windows.Forms.Label lblSearchCap;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblRoleCap;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Label lblStatusCap;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblSortCap;
        private System.Windows.Forms.ComboBox cmbSort;
        private System.Windows.Forms.Label lblStartDateCap;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.Label lblEndDateCap;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.Panel pnlFilterButtons;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Button btnClearFilters;
        private System.Windows.Forms.Panel pnlFilterStatusBar;
        private System.Windows.Forms.Label lblFilterError;
        private System.Windows.Forms.Label lblResultCount;
        private System.Windows.Forms.Panel pnlTableHost;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAvatar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUserId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFullName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRole;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colListingCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCreatedAt;
        private System.Windows.Forms.DataGridViewButtonColumn colActions;
        private System.Windows.Forms.Panel pnlEmptyState;
        private System.Windows.Forms.Label lblEmptyTitle;
        private System.Windows.Forms.Label lblEmptyDescription;
        private System.Windows.Forms.Button btnEmptyClear;
        private System.Windows.Forms.ContextMenuStrip cmsUserActions;
        private System.Windows.Forms.ToolStripMenuItem miView;
        private System.Windows.Forms.ToolStripMenuItem miEdit;
        private System.Windows.Forms.ToolStripMenuItem miChangeRole;
        private System.Windows.Forms.ToolStripSeparator tssActions1;
        private System.Windows.Forms.ToolStripMenuItem miDeactivate;
        private System.Windows.Forms.ToolStripMenuItem miActivate;
        private System.Windows.Forms.ToolStripSeparator tssActions2;
        private System.Windows.Forms.ToolStripMenuItem miDelete;
    }
}
