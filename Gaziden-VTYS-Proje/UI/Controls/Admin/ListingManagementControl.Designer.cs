namespace Gaziden_VTYS_Proje.UI.Controls.Admin
{
    partial class ListingManagementControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                DisposeRowThumbnails();
                if (components != null)
                {
                    components.Dispose();
                }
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

            this.pnlRoot = new System.Windows.Forms.Panel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlHeaderLeft = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblVisibleActiveHint = new System.Windows.Forms.Label();
            this.pnlHeaderRight = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.pnlStatistics = new System.Windows.Forms.TableLayoutPanel();
            this.pnlStatTotal = new System.Windows.Forms.Panel();
            this.pnlStatTotalIcon = new System.Windows.Forms.Panel();
            this.lblStatTotalCap = new System.Windows.Forms.Label();
            this.lblTotalListings = new System.Windows.Forms.Label();
            this.pnlStatActive = new System.Windows.Forms.Panel();
            this.pnlStatActiveIcon = new System.Windows.Forms.Panel();
            this.lblStatActiveCap = new System.Windows.Forms.Label();
            this.lblActiveListings = new System.Windows.Forms.Label();
            this.pnlStatInactive = new System.Windows.Forms.Panel();
            this.pnlStatInactiveIcon = new System.Windows.Forms.Panel();
            this.lblStatInactiveCap = new System.Windows.Forms.Label();
            this.lblInactiveListings = new System.Windows.Forms.Label();
            this.pnlStatSold = new System.Windows.Forms.Panel();
            this.pnlStatSoldIcon = new System.Windows.Forms.Panel();
            this.lblStatSoldCap = new System.Windows.Forms.Label();
            this.lblSoldListings = new System.Windows.Forms.Label();
            this.pnlStatRestricted = new System.Windows.Forms.Panel();
            this.pnlStatRestrictedIcon = new System.Windows.Forms.Panel();
            this.lblStatRestrictedCap = new System.Windows.Forms.Label();
            this.lblRestrictedListings = new System.Windows.Forms.Label();
            this.pnlStatusTabs = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAll = new System.Windows.Forms.Button();
            this.btnActive = new System.Windows.Forms.Button();
            this.btnInactive = new System.Windows.Forms.Button();
            this.btnSold = new System.Windows.Forms.Button();
            this.btnRestricted = new System.Windows.Forms.Button();
            this.pnlFilterCard = new System.Windows.Forms.Panel();
            this.tlpFilters = new System.Windows.Forms.TableLayoutPanel();
            this.lblSearchCap = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblBrandCap = new System.Windows.Forms.Label();
            this.cmbBrand = new System.Windows.Forms.ComboBox();
            this.lblModelCap = new System.Windows.Forms.Label();
            this.cmbModel = new System.Windows.Forms.ComboBox();
            this.lblSellerStatusCap = new System.Windows.Forms.Label();
            this.cmbSellerStatus = new System.Windows.Forms.ComboBox();
            this.lblCityCap = new System.Windows.Forms.Label();
            this.cmbCity = new System.Windows.Forms.ComboBox();
            this.lblMinPriceCap = new System.Windows.Forms.Label();
            this.nudMinPrice = new System.Windows.Forms.NumericUpDown();
            this.lblMaxPriceCap = new System.Windows.Forms.Label();
            this.nudMaxPrice = new System.Windows.Forms.NumericUpDown();
            this.lblStartDateCap = new System.Windows.Forms.Label();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.lblEndDateCap = new System.Windows.Forms.Label();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.lblSortCap = new System.Windows.Forms.Label();
            this.cmbSort = new System.Windows.Forms.ComboBox();
            this.pnlFilterStatusBar = new System.Windows.Forms.Panel();
            this.lblFilterError = new System.Windows.Forms.Label();
            this.lblResultCount = new System.Windows.Forms.Label();
            this.btnClearFilters = new System.Windows.Forms.Button();
            this.btnFilter = new System.Windows.Forms.Button();
            this.pnlTableHost = new System.Windows.Forms.Panel();
            this.dgvListings = new System.Windows.Forms.DataGridView();
            this.colThumbnail = new System.Windows.Forms.DataGridViewImageColumn();
            this.colListingId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colInfo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSeller = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colModeration = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActions = new System.Windows.Forms.DataGridViewButtonColumn();
            this.pnlEmptyState = new System.Windows.Forms.Panel();
            this.lblEmptyTitle = new System.Windows.Forms.Label();
            this.lblEmptyDescription = new System.Windows.Forms.Label();
            this.btnEmptyClear = new System.Windows.Forms.Button();
            this.cmsListingActions = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.miView = new System.Windows.Forms.ToolStripMenuItem();
            this.miEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.miViewSeller = new System.Windows.Forms.ToolStripMenuItem();
            this.tss1 = new System.Windows.Forms.ToolStripSeparator();
            this.miRestrict = new System.Windows.Forms.ToolStripMenuItem();
            this.miRemoveRestriction = new System.Windows.Forms.ToolStripMenuItem();
            this.tss2 = new System.Windows.Forms.ToolStripSeparator();
            this.miDelete = new System.Windows.Forms.ToolStripMenuItem();

            this.pnlRoot.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlHeaderLeft.SuspendLayout();
            this.pnlHeaderRight.SuspendLayout();
            this.pnlStatistics.SuspendLayout();
            this.pnlStatTotal.SuspendLayout();
            this.pnlStatActive.SuspendLayout();
            this.pnlStatInactive.SuspendLayout();
            this.pnlStatSold.SuspendLayout();
            this.pnlStatRestricted.SuspendLayout();
            this.pnlStatusTabs.SuspendLayout();
            this.pnlFilterCard.SuspendLayout();
            this.tlpFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaxPrice)).BeginInit();
            this.pnlFilterStatusBar.SuspendLayout();
            this.pnlTableHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListings)).BeginInit();
            this.pnlEmptyState.SuspendLayout();
            this.cmsListingActions.SuspendLayout();
            this.SuspendLayout();

            // pnlRoot
            this.pnlRoot.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.pnlRoot.Controls.Add(this.pnlTableHost);
            this.pnlRoot.Controls.Add(this.pnlFilterCard);
            this.pnlRoot.Controls.Add(this.pnlStatusTabs);
            this.pnlRoot.Controls.Add(this.pnlStatistics);
            this.pnlRoot.Controls.Add(this.pnlHeader);
            this.pnlRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRoot.Padding = new System.Windows.Forms.Padding(24, 16, 24, 16);
            this.pnlRoot.Name = "pnlRoot";

            // pnlHeader
            this.pnlHeader.Controls.Add(this.pnlHeaderLeft);
            this.pnlHeader.Controls.Add(this.pnlHeaderRight);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height = 64;
            this.pnlHeader.Name = "pnlHeader";

            this.pnlHeaderRight.Controls.Add(this.btnRefresh);
            this.pnlHeaderRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlHeaderRight.Width = 156;

            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(255, 214, 0);
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnRefresh.Location = new System.Drawing.Point(8, 10);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(146, 38);
            this.btnRefresh.Text = "Verileri Yenile";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);

            this.pnlHeaderLeft.Controls.Add(this.lblVisibleActiveHint);
            this.pnlHeaderLeft.Controls.Add(this.lblDescription);
            this.pnlHeaderLeft.Controls.Add(this.lblTitle);
            this.pnlHeaderLeft.Dock = System.Windows.Forms.DockStyle.Fill;

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "İlan Yönetimi";

            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblDescription.Location = new System.Drawing.Point(2, 32);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Text = "Platformdaki bütün taşıt ilanlarını görüntüleyin ve yönetin.";

            this.lblVisibleActiveHint.AutoSize = true;
            this.lblVisibleActiveHint.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Italic);
            this.lblVisibleActiveHint.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblVisibleActiveHint.Location = new System.Drawing.Point(2, 48);
            this.lblVisibleActiveHint.Name = "lblVisibleActiveHint";
            this.lblVisibleActiveHint.Text = "Normal kullanıcılara görünür aktif ilan: 0";

            // pnlStatistics (5 stat cards)
            this.pnlStatistics.ColumnCount = 5;
            this.pnlStatistics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.pnlStatistics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.pnlStatistics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.pnlStatistics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.pnlStatistics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.pnlStatistics.Controls.Add(this.pnlStatTotal, 0, 0);
            this.pnlStatistics.Controls.Add(this.pnlStatActive, 1, 0);
            this.pnlStatistics.Controls.Add(this.pnlStatInactive, 2, 0);
            this.pnlStatistics.Controls.Add(this.pnlStatSold, 3, 0);
            this.pnlStatistics.Controls.Add(this.pnlStatRestricted, 4, 0);
            this.pnlStatistics.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStatistics.Height = 94;
            this.pnlStatistics.Padding = new System.Windows.Forms.Padding(0, 8, 0, 8);
            this.pnlStatistics.Name = "pnlStatistics";
            this.pnlStatistics.RowCount = 1;
            this.pnlStatistics.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            ConfigureStatCard(this.pnlStatTotal, this.pnlStatTotalIcon, this.lblStatTotalCap, this.lblTotalListings, "pnlStatTotal", "listings", "Toplam İlan", new System.Windows.Forms.Padding(0, 0, 8, 0));
            ConfigureStatCard(this.pnlStatActive, this.pnlStatActiveIcon, this.lblStatActiveCap, this.lblActiveListings, "pnlStatActive", "vehicles", "Aktif İlan", new System.Windows.Forms.Padding(0, 0, 8, 0));
            ConfigureStatCard(this.pnlStatInactive, this.pnlStatInactiveIcon, this.lblStatInactiveCap, this.lblInactiveListings, "pnlStatInactive", "dashboard", "Pasif İlan", new System.Windows.Forms.Padding(0, 0, 8, 0));
            ConfigureStatCard(this.pnlStatSold, this.pnlStatSoldIcon, this.lblStatSoldCap, this.lblSoldListings, "pnlStatSold", "reports", "Satılan Araç", new System.Windows.Forms.Padding(0, 0, 8, 0));
            ConfigureStatCard(this.pnlStatRestricted, this.pnlStatRestrictedIcon, this.lblStatRestrictedCap, this.lblRestrictedListings, "pnlStatRestricted", "shield", "Yönetici Kısıtlaması", new System.Windows.Forms.Padding(0));

            this.lblTotalListings.Name = "lblTotalListings";
            this.lblActiveListings.Name = "lblActiveListings";
            this.lblInactiveListings.Name = "lblInactiveListings";
            this.lblSoldListings.Name = "lblSoldListings";
            this.lblRestrictedListings.Name = "lblRestrictedListings";

            // pnlStatusTabs
            this.pnlStatusTabs.Controls.Add(this.btnAll);
            this.pnlStatusTabs.Controls.Add(this.btnActive);
            this.pnlStatusTabs.Controls.Add(this.btnInactive);
            this.pnlStatusTabs.Controls.Add(this.btnSold);
            this.pnlStatusTabs.Controls.Add(this.btnRestricted);
            this.pnlStatusTabs.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStatusTabs.Height = 42;
            this.pnlStatusTabs.Padding = new System.Windows.Forms.Padding(0, 2, 0, 6);
            this.pnlStatusTabs.WrapContents = false;
            this.pnlStatusTabs.Name = "pnlStatusTabs";

            ConfigureTabButton(this.btnAll, "btnAll", "Tüm İlanlar (0)");
            ConfigureTabButton(this.btnActive, "btnActive", "Aktif (0)");
            ConfigureTabButton(this.btnInactive, "btnInactive", "Pasif (0)");
            ConfigureTabButton(this.btnSold, "btnSold", "Satıldı (0)");
            ConfigureTabButton(this.btnRestricted, "btnRestricted", "Yönetici Kısıtlamalı (0)");

            // pnlFilterCard
            this.pnlFilterCard.BackColor = System.Drawing.Color.White;
            this.pnlFilterCard.Controls.Add(this.pnlFilterStatusBar);
            this.pnlFilterCard.Controls.Add(this.tlpFilters);
            this.pnlFilterCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilterCard.Height = 148;
            this.pnlFilterCard.Padding = new System.Windows.Forms.Padding(14, 8, 14, 6);
            this.pnlFilterCard.Name = "pnlFilterCard";
            this.pnlFilterCard.Paint += new System.Windows.Forms.PaintEventHandler(this.CardBorder_Paint);

            // tlpFilters (5 columns x 4 rows)
            this.tlpFilters.ColumnCount = 5;
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 26F));
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18F));
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18F));
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 19F));
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 19F));
            this.tlpFilters.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpFilters.Height = 98;
            this.tlpFilters.RowCount = 4;
            this.tlpFilters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            this.tlpFilters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpFilters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            this.tlpFilters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));

            InitFilterCaption(this.lblSearchCap, "Genel Arama");
            InitFilterCaption(this.lblBrandCap, "Marka");
            InitFilterCaption(this.lblModelCap, "Model");
            InitFilterCaption(this.lblSellerStatusCap, "Satıcı Hesap Durumu");
            InitFilterCaption(this.lblCityCap, "Şehir");
            InitFilterCaption(this.lblMinPriceCap, "Min. Fiyat (TL)");
            InitFilterCaption(this.lblMaxPriceCap, "Maks. Fiyat (TL)");
            InitFilterCaption(this.lblStartDateCap, "Başlangıç Tarihi");
            InitFilterCaption(this.lblEndDateCap, "Bitiş Tarihi");
            InitFilterCaption(this.lblSortCap, "Sıralama");

            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSearch.Margin = new System.Windows.Forms.Padding(0, 2, 8, 4);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtSearch_KeyDown);

            InitCombo(this.cmbBrand, "cmbBrand", new System.Windows.Forms.Padding(0, 2, 8, 4));
            this.cmbBrand.SelectedIndexChanged += new System.EventHandler(this.CmbBrand_SelectedIndexChanged);

            InitCombo(this.cmbModel, "cmbModel", new System.Windows.Forms.Padding(0, 2, 8, 4));
            this.cmbModel.SelectedIndexChanged += new System.EventHandler(this.FilterControl_Changed);

            InitCombo(this.cmbSellerStatus, "cmbSellerStatus", new System.Windows.Forms.Padding(0, 2, 8, 4));
            this.cmbSellerStatus.SelectedIndexChanged += new System.EventHandler(this.FilterControl_Changed);

            InitCombo(this.cmbCity, "cmbCity", new System.Windows.Forms.Padding(0, 2, 0, 4));
            this.cmbCity.SelectedIndexChanged += new System.EventHandler(this.FilterControl_Changed);

            this.nudMinPrice.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudMinPrice.Increment = 50000M;
            this.nudMinPrice.Margin = new System.Windows.Forms.Padding(0, 2, 8, 4);
            this.nudMinPrice.Maximum = 100000000M;
            this.nudMinPrice.Name = "nudMinPrice";
            this.nudMinPrice.ThousandsSeparator = true;

            this.nudMaxPrice.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudMaxPrice.Increment = 50000M;
            this.nudMaxPrice.Margin = new System.Windows.Forms.Padding(0, 2, 8, 4);
            this.nudMaxPrice.Maximum = 100000000M;
            this.nudMaxPrice.Name = "nudMaxPrice";
            this.nudMaxPrice.ThousandsSeparator = true;

            this.dtpStartDate.Checked = false;
            this.dtpStartDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartDate.Margin = new System.Windows.Forms.Padding(0, 2, 8, 4);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.ShowCheckBox = true;

            this.dtpEndDate.Checked = false;
            this.dtpEndDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEndDate.Margin = new System.Windows.Forms.Padding(0, 2, 8, 4);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.ShowCheckBox = true;

            InitCombo(this.cmbSort, "cmbSort", new System.Windows.Forms.Padding(0, 2, 0, 4));
            this.cmbSort.SelectedIndexChanged += new System.EventHandler(this.FilterControl_Changed);

            this.tlpFilters.Controls.Add(this.lblSearchCap, 0, 0);
            this.tlpFilters.Controls.Add(this.lblBrandCap, 1, 0);
            this.tlpFilters.Controls.Add(this.lblModelCap, 2, 0);
            this.tlpFilters.Controls.Add(this.lblSellerStatusCap, 3, 0);
            this.tlpFilters.Controls.Add(this.lblCityCap, 4, 0);
            this.tlpFilters.Controls.Add(this.txtSearch, 0, 1);
            this.tlpFilters.Controls.Add(this.cmbBrand, 1, 1);
            this.tlpFilters.Controls.Add(this.cmbModel, 2, 1);
            this.tlpFilters.Controls.Add(this.cmbSellerStatus, 3, 1);
            this.tlpFilters.Controls.Add(this.cmbCity, 4, 1);
            this.tlpFilters.Controls.Add(this.lblMinPriceCap, 0, 2);
            this.tlpFilters.Controls.Add(this.lblMaxPriceCap, 1, 2);
            this.tlpFilters.Controls.Add(this.lblStartDateCap, 2, 2);
            this.tlpFilters.Controls.Add(this.lblEndDateCap, 3, 2);
            this.tlpFilters.Controls.Add(this.lblSortCap, 4, 2);
            this.tlpFilters.Controls.Add(this.nudMinPrice, 0, 3);
            this.tlpFilters.Controls.Add(this.nudMaxPrice, 1, 3);
            this.tlpFilters.Controls.Add(this.dtpStartDate, 2, 3);
            this.tlpFilters.Controls.Add(this.dtpEndDate, 3, 3);
            this.tlpFilters.Controls.Add(this.cmbSort, 4, 3);

            // pnlFilterStatusBar
            this.pnlFilterStatusBar.Controls.Add(this.lblFilterError);
            this.pnlFilterStatusBar.Controls.Add(this.lblResultCount);
            this.pnlFilterStatusBar.Controls.Add(this.btnClearFilters);
            this.pnlFilterStatusBar.Controls.Add(this.btnFilter);
            this.pnlFilterStatusBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFilterStatusBar.Height = 32;

            this.lblFilterError.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFilterError.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFilterError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblFilterError.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblResultCount.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblResultCount.Font = new System.Drawing.Font("Segoe UI Semibold", 8.75F, System.Drawing.FontStyle.Bold);
            this.lblResultCount.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblResultCount.Name = "lblResultCount";
            this.lblResultCount.Width = 170;
            this.lblResultCount.Text = "0 ilan bulundu";
            this.lblResultCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.btnClearFilters.BackColor = System.Drawing.Color.White;
            this.btnClearFilters.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearFilters.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnClearFilters.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(209, 213, 219);
            this.btnClearFilters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearFilters.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnClearFilters.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnClearFilters.Name = "btnClearFilters";
            this.btnClearFilters.Width = 124;
            this.btnClearFilters.Text = "Filtreleri Temizle";
            this.btnClearFilters.UseVisualStyleBackColor = false;
            this.btnClearFilters.Click += new System.EventHandler(this.BtnClearFilters_Click);

            this.btnFilter.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFilter.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnFilter.FlatAppearance.BorderSize = 0;
            this.btnFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFilter.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnFilter.ForeColor = System.Drawing.Color.White;
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Width = 94;
            this.btnFilter.Text = "Filtrele";
            this.btnFilter.UseVisualStyleBackColor = false;
            this.btnFilter.Click += new System.EventHandler(this.BtnFilter_Click);

            // pnlTableHost
            this.pnlTableHost.BackColor = System.Drawing.Color.White;
            this.pnlTableHost.Controls.Add(this.pnlEmptyState);
            this.pnlTableHost.Controls.Add(this.dgvListings);
            this.pnlTableHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTableHost.Padding = new System.Windows.Forms.Padding(1, 10, 1, 1);

            // dgvListings
            this.dgvListings.AllowUserToAddRows = false;
            this.dgvListings.AllowUserToDeleteRows = false;
            this.dgvListings.AllowUserToResizeRows = false;
            this.dgvListings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvListings.BackgroundColor = System.Drawing.Color.White;
            this.dgvListings.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvListings.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvListings.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            headerStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            this.dgvListings.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvListings.ColumnHeadersHeight = 36;
            this.dgvListings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvListings.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colThumbnail,
                this.colListingId,
                this.colInfo,
                this.colSeller,
                this.colPrice,
                this.colDate,
                this.colStatus,
                this.colModeration,
                this.colActions});
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(255, 247, 204);
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.dgvListings.DefaultCellStyle = cellStyle;
            altCellStyle.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.dgvListings.AlternatingRowsDefaultCellStyle = altCellStyle;
            this.dgvListings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvListings.EnableHeadersVisualStyles = false;
            this.dgvListings.GridColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.dgvListings.MultiSelect = false;
            this.dgvListings.Name = "dgvListings";
            this.dgvListings.ReadOnly = true;
            this.dgvListings.RowHeadersVisible = false;
            this.dgvListings.RowTemplate.Height = 52;
            this.dgvListings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvListings.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvListings_CellClick);
            this.dgvListings.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvListings_CellDoubleClick);
            this.dgvListings.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvListings_CellFormatting);
            this.dgvListings.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.DgvListings_CellMouseDown);

            this.colThumbnail.FillWeight = 8F; this.colThumbnail.HeaderText = "Görsel"; this.colThumbnail.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom; this.colThumbnail.Name = "colThumbnail";
            this.colListingId.FillWeight = 8F; this.colListingId.HeaderText = "İlan No"; this.colListingId.Name = "colListingId";
            this.colInfo.FillWeight = 24F; this.colInfo.HeaderText = "İlan Bilgileri"; this.colInfo.Name = "colInfo";
            this.colSeller.FillWeight = 14F; this.colSeller.HeaderText = "Satıcı"; this.colSeller.Name = "colSeller";
            this.colPrice.FillWeight = 11F; this.colPrice.HeaderText = "Fiyat"; this.colPrice.Name = "colPrice";
            this.colDate.FillWeight = 9F; this.colDate.HeaderText = "İlan Tarihi"; this.colDate.Name = "colDate";
            this.colStatus.FillWeight = 8F; this.colStatus.HeaderText = "Durum"; this.colStatus.Name = "colStatus";
            this.colModeration.FillWeight = 10F; this.colModeration.HeaderText = "Moderasyon"; this.colModeration.Name = "colModeration";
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

            this.lblEmptyTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEmptyTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.lblEmptyTitle.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblEmptyTitle.Height = 60;
            this.lblEmptyTitle.Padding = new System.Windows.Forms.Padding(0, 24, 0, 0);
            this.lblEmptyTitle.Text = "Arama kriterlerinize uygun ilan bulunamadı.";
            this.lblEmptyTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblEmptyDescription.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEmptyDescription.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.lblEmptyDescription.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblEmptyDescription.Height = 30;
            this.lblEmptyDescription.Text = "Filtreleri temizleyerek tüm ilanları tekrar listeleyebilirsiniz.";
            this.lblEmptyDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.btnEmptyClear.BackColor = System.Drawing.Color.FromArgb(255, 214, 0);
            this.btnEmptyClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEmptyClear.FlatAppearance.BorderSize = 0;
            this.btnEmptyClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEmptyClear.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold);
            this.btnEmptyClear.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnEmptyClear.Location = new System.Drawing.Point(490, 108);
            this.btnEmptyClear.Name = "btnEmptyClear";
            this.btnEmptyClear.Size = new System.Drawing.Size(156, 36);
            this.btnEmptyClear.Text = "Filtreleri Temizle";
            this.btnEmptyClear.UseVisualStyleBackColor = false;
            this.btnEmptyClear.Click += new System.EventHandler(this.BtnClearFilters_Click);

            // cmsListingActions
            this.cmsListingActions.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.miView,
                this.miEdit,
                this.miViewSeller,
                this.tss1,
                this.miRestrict,
                this.miRemoveRestriction,
                this.tss2,
                this.miDelete});
            this.cmsListingActions.Name = "cmsListingActions";

            this.miView.Name = "miView"; this.miView.Text = "Görüntüle"; this.miView.Click += new System.EventHandler(this.MiView_Click);
            this.miEdit.Name = "miEdit"; this.miEdit.Text = "Düzenle"; this.miEdit.Click += new System.EventHandler(this.MiEdit_Click);
            this.miViewSeller.Name = "miViewSeller"; this.miViewSeller.Text = "Satıcıyı Görüntüle"; this.miViewSeller.Click += new System.EventHandler(this.MiViewSeller_Click);
            this.miRestrict.Name = "miRestrict"; this.miRestrict.Text = "Yayından Kaldır"; this.miRestrict.Click += new System.EventHandler(this.MiRestrict_Click);
            this.miRemoveRestriction.Name = "miRemoveRestriction"; this.miRemoveRestriction.Text = "Kısıtlamayı Kaldır"; this.miRemoveRestriction.Click += new System.EventHandler(this.MiRemoveRestriction_Click);
            this.miDelete.Name = "miDelete"; this.miDelete.Text = "Sil"; this.miDelete.Click += new System.EventHandler(this.MiDelete_Click);

            // ListingManagementControl
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.Controls.Add(this.pnlRoot);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "ListingManagementControl";
            this.Size = new System.Drawing.Size(1160, 820);

            this.pnlRoot.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeaderLeft.ResumeLayout(false);
            this.pnlHeaderLeft.PerformLayout();
            this.pnlHeaderRight.ResumeLayout(false);
            this.pnlStatistics.ResumeLayout(false);
            this.pnlStatTotal.ResumeLayout(false);
            this.pnlStatActive.ResumeLayout(false);
            this.pnlStatInactive.ResumeLayout(false);
            this.pnlStatSold.ResumeLayout(false);
            this.pnlStatRestricted.ResumeLayout(false);
            this.pnlStatusTabs.ResumeLayout(false);
            this.pnlFilterCard.ResumeLayout(false);
            this.tlpFilters.ResumeLayout(false);
            this.tlpFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaxPrice)).EndInit();
            this.pnlFilterStatusBar.ResumeLayout(false);
            this.pnlTableHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListings)).EndInit();
            this.pnlEmptyState.ResumeLayout(false);
            this.cmsListingActions.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void ConfigureStatCard(
            System.Windows.Forms.Panel card,
            System.Windows.Forms.Panel iconPanel,
            System.Windows.Forms.Label cap,
            System.Windows.Forms.Label val,
            string name,
            string iconKey,
            string caption,
            System.Windows.Forms.Padding margin)
        {
            card.BackColor = System.Drawing.Color.White;
            card.Dock = System.Windows.Forms.DockStyle.Fill;
            card.Margin = margin;
            card.Name = name;
            card.Paint += new System.Windows.Forms.PaintEventHandler(this.CardBorder_Paint);

            iconPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            iconPanel.Location = new System.Drawing.Point(card.Width - 32, 10);
            iconPanel.Size = new System.Drawing.Size(22, 22);
            iconPanel.Tag = iconKey;
            iconPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.StatIcon_Paint);

            cap.AutoSize = true;
            cap.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            cap.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            cap.Location = new System.Drawing.Point(12, 10);
            cap.Text = caption;

            val.AutoSize = true;
            val.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            val.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            val.Location = new System.Drawing.Point(10, 32);
            val.Text = "0";

            card.Controls.Add(iconPanel);
            card.Controls.Add(cap);
            card.Controls.Add(val);
        }

        private void ConfigureTabButton(System.Windows.Forms.Button btn, string name, string text)
        {
            btn.AutoSize = true;
            btn.BackColor = System.Drawing.Color.White;
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
            btn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(209, 213, 219);
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            btn.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            btn.Height = 32;
            btn.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            btn.Name = name;
            btn.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            btn.Text = text;
            btn.UseVisualStyleBackColor = false;
            btn.Click += new System.EventHandler(this.StatusTab_Click);
        }

        private static void InitFilterCaption(System.Windows.Forms.Label lbl, string text)
        {
            lbl.Dock = System.Windows.Forms.DockStyle.Fill;
            lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            lbl.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lbl.Text = text;
        }

        private static void InitCombo(System.Windows.Forms.ComboBox cmb, string name, System.Windows.Forms.Padding margin)
        {
            cmb.Dock = System.Windows.Forms.DockStyle.Fill;
            cmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmb.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            cmb.Margin = margin;
            cmb.Name = name;
        }

        #endregion

        private System.Windows.Forms.Panel pnlRoot;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlHeaderLeft;
        private System.Windows.Forms.Panel pnlHeaderRight;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblVisibleActiveHint;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.TableLayoutPanel pnlStatistics;
        private System.Windows.Forms.Panel pnlStatTotal;
        private System.Windows.Forms.Panel pnlStatTotalIcon;
        private System.Windows.Forms.Label lblStatTotalCap;
        private System.Windows.Forms.Label lblTotalListings;
        private System.Windows.Forms.Panel pnlStatActive;
        private System.Windows.Forms.Panel pnlStatActiveIcon;
        private System.Windows.Forms.Label lblStatActiveCap;
        private System.Windows.Forms.Label lblActiveListings;
        private System.Windows.Forms.Panel pnlStatInactive;
        private System.Windows.Forms.Panel pnlStatInactiveIcon;
        private System.Windows.Forms.Label lblStatInactiveCap;
        private System.Windows.Forms.Label lblInactiveListings;
        private System.Windows.Forms.Panel pnlStatSold;
        private System.Windows.Forms.Panel pnlStatSoldIcon;
        private System.Windows.Forms.Label lblStatSoldCap;
        private System.Windows.Forms.Label lblSoldListings;
        private System.Windows.Forms.Panel pnlStatRestricted;
        private System.Windows.Forms.Panel pnlStatRestrictedIcon;
        private System.Windows.Forms.Label lblStatRestrictedCap;
        private System.Windows.Forms.Label lblRestrictedListings;
        private System.Windows.Forms.FlowLayoutPanel pnlStatusTabs;
        private System.Windows.Forms.Button btnAll;
        private System.Windows.Forms.Button btnActive;
        private System.Windows.Forms.Button btnInactive;
        private System.Windows.Forms.Button btnSold;
        private System.Windows.Forms.Button btnRestricted;
        private System.Windows.Forms.Panel pnlFilterCard;
        private System.Windows.Forms.TableLayoutPanel tlpFilters;
        private System.Windows.Forms.Label lblSearchCap;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblBrandCap;
        private System.Windows.Forms.ComboBox cmbBrand;
        private System.Windows.Forms.Label lblModelCap;
        private System.Windows.Forms.ComboBox cmbModel;
        private System.Windows.Forms.Label lblSellerStatusCap;
        private System.Windows.Forms.ComboBox cmbSellerStatus;
        private System.Windows.Forms.Label lblCityCap;
        private System.Windows.Forms.ComboBox cmbCity;
        private System.Windows.Forms.Label lblMinPriceCap;
        private System.Windows.Forms.NumericUpDown nudMinPrice;
        private System.Windows.Forms.Label lblMaxPriceCap;
        private System.Windows.Forms.NumericUpDown nudMaxPrice;
        private System.Windows.Forms.Label lblStartDateCap;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.Label lblEndDateCap;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.Label lblSortCap;
        private System.Windows.Forms.ComboBox cmbSort;
        private System.Windows.Forms.Panel pnlFilterStatusBar;
        private System.Windows.Forms.Label lblFilterError;
        private System.Windows.Forms.Label lblResultCount;
        private System.Windows.Forms.Button btnClearFilters;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Panel pnlTableHost;
        private System.Windows.Forms.DataGridView dgvListings;
        private System.Windows.Forms.DataGridViewImageColumn colThumbnail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colListingId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInfo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSeller;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModeration;
        private System.Windows.Forms.DataGridViewButtonColumn colActions;
        private System.Windows.Forms.Panel pnlEmptyState;
        private System.Windows.Forms.Label lblEmptyTitle;
        private System.Windows.Forms.Label lblEmptyDescription;
        private System.Windows.Forms.Button btnEmptyClear;
        private System.Windows.Forms.ContextMenuStrip cmsListingActions;
        private System.Windows.Forms.ToolStripMenuItem miView;
        private System.Windows.Forms.ToolStripMenuItem miEdit;
        private System.Windows.Forms.ToolStripMenuItem miViewSeller;
        private System.Windows.Forms.ToolStripSeparator tss1;
        private System.Windows.Forms.ToolStripMenuItem miRestrict;
        private System.Windows.Forms.ToolStripMenuItem miRemoveRestriction;
        private System.Windows.Forms.ToolStripSeparator tss2;
        private System.Windows.Forms.ToolStripMenuItem miDelete;
    }
}
