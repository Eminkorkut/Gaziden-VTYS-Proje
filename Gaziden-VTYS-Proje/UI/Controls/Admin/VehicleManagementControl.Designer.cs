namespace Gaziden_VTYS_Proje.UI.Controls.Admin
{
    partial class VehicleManagementControl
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

            this.pnlRoot = new System.Windows.Forms.Panel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlHeaderLeft = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.pnlHeaderRight = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnCreateModel = new System.Windows.Forms.Button();
            this.btnCreateBrand = new System.Windows.Forms.Button();
            this.pnlStatistics = new System.Windows.Forms.TableLayoutPanel();
            this.pnlStatTotalBrands = new System.Windows.Forms.Panel();
            this.pnlStatTotalBrandsIcon = new System.Windows.Forms.Panel();
            this.lblStatTotalBrandsCap = new System.Windows.Forms.Label();
            this.lblTotalBrands = new System.Windows.Forms.Label();
            this.pnlStatActiveBrands = new System.Windows.Forms.Panel();
            this.pnlStatActiveBrandsIcon = new System.Windows.Forms.Panel();
            this.lblStatActiveBrandsCap = new System.Windows.Forms.Label();
            this.lblActiveBrands = new System.Windows.Forms.Label();
            this.pnlStatTotalModels = new System.Windows.Forms.Panel();
            this.pnlStatTotalModelsIcon = new System.Windows.Forms.Panel();
            this.lblStatTotalModelsCap = new System.Windows.Forms.Label();
            this.lblTotalModels = new System.Windows.Forms.Label();
            this.pnlStatAvailModels = new System.Windows.Forms.Panel();
            this.pnlStatAvailModelsIcon = new System.Windows.Forms.Panel();
            this.lblStatAvailModelsCap = new System.Windows.Forms.Label();
            this.lblAvailableModels = new System.Windows.Forms.Label();
            this.pnlCatalogTabs = new System.Windows.Forms.FlowLayoutPanel();
            this.btnBrands = new System.Windows.Forms.Button();
            this.btnModels = new System.Windows.Forms.Button();
            this.pnlFilterHost = new System.Windows.Forms.Panel();
            this.tlpBrandFilters = new System.Windows.Forms.TableLayoutPanel();
            this.txtBrandSearch = new System.Windows.Forms.TextBox();
            this.cmbBrandStatus = new System.Windows.Forms.ComboBox();
            this.cmbBrandSort = new System.Windows.Forms.ComboBox();
            this.btnBrandClear = new System.Windows.Forms.Button();
            this.tlpModelFilters = new System.Windows.Forms.TableLayoutPanel();
            this.txtModelSearch = new System.Windows.Forms.TextBox();
            this.cmbBrandFilter = new System.Windows.Forms.ComboBox();
            this.cmbModelStatus = new System.Windows.Forms.ComboBox();
            this.cmbAvailability = new System.Windows.Forms.ComboBox();
            this.cmbModelSort = new System.Windows.Forms.ComboBox();
            this.btnModelClear = new System.Windows.Forms.Button();
            this.lblResultCount = new System.Windows.Forms.Label();
            this.pnlTableHost = new System.Windows.Forms.Panel();
            this.dgvBrands = new System.Windows.Forms.DataGridView();
            this.colBrandId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBrandName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBrandModelCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBrandAvailModelCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBrandListingCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBrandStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBrandCreatedAt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBrandActions = new System.Windows.Forms.DataGridViewButtonColumn();
            this.dgvModels = new System.Windows.Forms.DataGridView();
            this.colModelId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colModelBrand = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colModelName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colModelListingCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colModelStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colModelAvailability = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colModelCreatedAt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colModelActions = new System.Windows.Forms.DataGridViewButtonColumn();
            this.pnlEmptyState = new System.Windows.Forms.Panel();
            this.lblEmptyTitle = new System.Windows.Forms.Label();
            this.btnEmptyAction = new System.Windows.Forms.Button();
            this.cmsBrandActions = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.miBrandViewModels = new System.Windows.Forms.ToolStripMenuItem();
            this.miBrandEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.miBrandAddModel = new System.Windows.Forms.ToolStripMenuItem();
            this.tssB1 = new System.Windows.Forms.ToolStripSeparator();
            this.miBrandDeactivate = new System.Windows.Forms.ToolStripMenuItem();
            this.miBrandActivate = new System.Windows.Forms.ToolStripMenuItem();
            this.tssB2 = new System.Windows.Forms.ToolStripSeparator();
            this.miBrandDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.cmsModelActions = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.miModelEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.tssM1 = new System.Windows.Forms.ToolStripSeparator();
            this.miModelDeactivate = new System.Windows.Forms.ToolStripMenuItem();
            this.miModelActivate = new System.Windows.Forms.ToolStripMenuItem();
            this.tssM2 = new System.Windows.Forms.ToolStripSeparator();
            this.miModelDelete = new System.Windows.Forms.ToolStripMenuItem();

            this.pnlRoot.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlHeaderLeft.SuspendLayout();
            this.pnlHeaderRight.SuspendLayout();
            this.pnlStatistics.SuspendLayout();
            this.pnlStatTotalBrands.SuspendLayout();
            this.pnlStatActiveBrands.SuspendLayout();
            this.pnlStatTotalModels.SuspendLayout();
            this.pnlStatAvailModels.SuspendLayout();
            this.pnlCatalogTabs.SuspendLayout();
            this.pnlFilterHost.SuspendLayout();
            this.tlpBrandFilters.SuspendLayout();
            this.tlpModelFilters.SuspendLayout();
            this.pnlTableHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBrands)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvModels)).BeginInit();
            this.pnlEmptyState.SuspendLayout();
            this.cmsBrandActions.SuspendLayout();
            this.cmsModelActions.SuspendLayout();
            this.SuspendLayout();

            // pnlRoot
            this.pnlRoot.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.pnlRoot.Controls.Add(this.pnlTableHost);
            this.pnlRoot.Controls.Add(this.pnlFilterHost);
            this.pnlRoot.Controls.Add(this.pnlCatalogTabs);
            this.pnlRoot.Controls.Add(this.pnlStatistics);
            this.pnlRoot.Controls.Add(this.pnlHeader);
            this.pnlRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRoot.Padding = new System.Windows.Forms.Padding(24, 16, 24, 16);

            // pnlHeader
            this.pnlHeader.Controls.Add(this.pnlHeaderLeft);
            this.pnlHeader.Controls.Add(this.pnlHeaderRight);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height = 60;

            this.pnlHeaderRight.Controls.Add(this.btnRefresh);
            this.pnlHeaderRight.Controls.Add(this.btnCreateModel);
            this.pnlHeaderRight.Controls.Add(this.btnCreateBrand);
            this.pnlHeaderRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlHeaderRight.Width = 436;

            this.btnRefresh.BackColor = System.Drawing.Color.White;
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(209, 213, 219);
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnRefresh.Location = new System.Drawing.Point(8, 8);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(124, 38);
            this.btnRefresh.Text = "Verileri Yenile";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);

            this.btnCreateModel.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnCreateModel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreateModel.FlatAppearance.BorderSize = 0;
            this.btnCreateModel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateModel.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnCreateModel.ForeColor = System.Drawing.Color.White;
            this.btnCreateModel.Location = new System.Drawing.Point(142, 8);
            this.btnCreateModel.Name = "btnCreateModel";
            this.btnCreateModel.Size = new System.Drawing.Size(138, 38);
            this.btnCreateModel.Text = "+ Yeni Model";
            this.btnCreateModel.UseVisualStyleBackColor = false;
            this.btnCreateModel.Click += new System.EventHandler(this.BtnCreateModel_Click);

            this.btnCreateBrand.BackColor = System.Drawing.Color.FromArgb(255, 214, 0);
            this.btnCreateBrand.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreateBrand.FlatAppearance.BorderSize = 0;
            this.btnCreateBrand.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateBrand.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnCreateBrand.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnCreateBrand.Location = new System.Drawing.Point(290, 8);
            this.btnCreateBrand.Name = "btnCreateBrand";
            this.btnCreateBrand.Size = new System.Drawing.Size(142, 38);
            this.btnCreateBrand.Text = "+ Yeni Marka";
            this.btnCreateBrand.UseVisualStyleBackColor = false;
            this.btnCreateBrand.Click += new System.EventHandler(this.BtnCreateBrand_Click);

            this.pnlHeaderLeft.Controls.Add(this.lblDescription);
            this.pnlHeaderLeft.Controls.Add(this.lblTitle);
            this.pnlHeaderLeft.Dock = System.Windows.Forms.DockStyle.Fill;

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Marka ve Model Yönetimi";

            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblDescription.Location = new System.Drawing.Point(2, 34);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Text = "Taşıt kataloğunu görüntüleyin, düzenleyin ve yeni kayıtlar oluşturun.";

            // pnlStatistics (4 cards)
            this.pnlStatistics.ColumnCount = 4;
            this.pnlStatistics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlStatistics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlStatistics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlStatistics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlStatistics.Controls.Add(this.pnlStatTotalBrands, 0, 0);
            this.pnlStatistics.Controls.Add(this.pnlStatActiveBrands, 1, 0);
            this.pnlStatistics.Controls.Add(this.pnlStatTotalModels, 2, 0);
            this.pnlStatistics.Controls.Add(this.pnlStatAvailModels, 3, 0);
            this.pnlStatistics.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStatistics.Height = 96;
            this.pnlStatistics.Padding = new System.Windows.Forms.Padding(0, 8, 0, 8);
            this.pnlStatistics.Name = "pnlStatistics";
            this.pnlStatistics.RowCount = 1;
            this.pnlStatistics.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            ConfigureStatCard(this.pnlStatTotalBrands, this.pnlStatTotalBrandsIcon, this.lblStatTotalBrandsCap, this.lblTotalBrands, "vehicles", "Toplam Marka", new System.Windows.Forms.Padding(0, 0, 10, 0));
            ConfigureStatCard(this.pnlStatActiveBrands, this.pnlStatActiveBrandsIcon, this.lblStatActiveBrandsCap, this.lblActiveBrands, "shield", "Aktif Marka", new System.Windows.Forms.Padding(0, 0, 10, 0));
            ConfigureStatCard(this.pnlStatTotalModels, this.pnlStatTotalModelsIcon, this.lblStatTotalModelsCap, this.lblTotalModels, "listings", "Toplam Model", new System.Windows.Forms.Padding(0, 0, 10, 0));
            ConfigureStatCard(this.pnlStatAvailModels, this.pnlStatAvailModelsIcon, this.lblStatAvailModelsCap, this.lblAvailableModels, "dashboard", "Kullanılabilir Model", new System.Windows.Forms.Padding(0));

            this.lblTotalBrands.Name = "lblTotalBrands";
            this.lblActiveBrands.Name = "lblActiveBrands";
            this.lblTotalModels.Name = "lblTotalModels";
            this.lblAvailableModels.Name = "lblAvailableModels";

            // pnlCatalogTabs
            this.pnlCatalogTabs.Controls.Add(this.btnBrands);
            this.pnlCatalogTabs.Controls.Add(this.btnModels);
            this.pnlCatalogTabs.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCatalogTabs.Height = 42;
            this.pnlCatalogTabs.Padding = new System.Windows.Forms.Padding(0, 2, 0, 6);
            this.pnlCatalogTabs.Name = "pnlCatalogTabs";

            ConfigureTabButton(this.btnBrands, "btnBrands", "Markalar (0)");
            this.btnBrands.Click += new System.EventHandler(this.BtnBrands_Click);

            ConfigureTabButton(this.btnModels, "btnModels", "Modeller (0)");
            this.btnModels.Click += new System.EventHandler(this.BtnModels_Click);

            // pnlFilterHost
            this.pnlFilterHost.BackColor = System.Drawing.Color.White;
            this.pnlFilterHost.Controls.Add(this.lblResultCount);
            this.pnlFilterHost.Controls.Add(this.tlpBrandFilters);
            this.pnlFilterHost.Controls.Add(this.tlpModelFilters);
            this.pnlFilterHost.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilterHost.Height = 76;
            this.pnlFilterHost.Padding = new System.Windows.Forms.Padding(14, 10, 14, 6);
            this.pnlFilterHost.Paint += new System.Windows.Forms.PaintEventHandler(this.CardBorder_Paint);

            // tlpBrandFilters
            this.tlpBrandFilters.ColumnCount = 4;
            this.tlpBrandFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlpBrandFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpBrandFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 24F));
            this.tlpBrandFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16F));
            this.tlpBrandFilters.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpBrandFilters.Height = 34;
            this.tlpBrandFilters.RowCount = 1;
            this.tlpBrandFilters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            this.txtBrandSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBrandSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtBrandSearch.Margin = new System.Windows.Forms.Padding(0, 2, 8, 2);
            this.txtBrandSearch.Name = "txtBrandSearch";
            this.txtBrandSearch.TextChanged += new System.EventHandler(this.BrandFilter_Changed);

            this.cmbBrandStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbBrandStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBrandStatus.Margin = new System.Windows.Forms.Padding(0, 2, 8, 2);
            this.cmbBrandStatus.Name = "cmbBrandStatus";
            this.cmbBrandStatus.SelectedIndexChanged += new System.EventHandler(this.BrandFilter_Changed);

            this.cmbBrandSort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbBrandSort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBrandSort.Margin = new System.Windows.Forms.Padding(0, 2, 8, 2);
            this.cmbBrandSort.Name = "cmbBrandSort";
            this.cmbBrandSort.SelectedIndexChanged += new System.EventHandler(this.BrandFilter_Changed);

            this.btnBrandClear.BackColor = System.Drawing.Color.White;
            this.btnBrandClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBrandClear.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnBrandClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(209, 213, 219);
            this.btnBrandClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrandClear.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnBrandClear.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnBrandClear.Text = "Temizle";
            this.btnBrandClear.UseVisualStyleBackColor = false;
            this.btnBrandClear.Click += new System.EventHandler(this.BtnBrandClear_Click);

            this.tlpBrandFilters.Controls.Add(this.txtBrandSearch, 0, 0);
            this.tlpBrandFilters.Controls.Add(this.cmbBrandStatus, 1, 0);
            this.tlpBrandFilters.Controls.Add(this.cmbBrandSort, 2, 0);
            this.tlpBrandFilters.Controls.Add(this.btnBrandClear, 3, 0);

            // tlpModelFilters
            this.tlpModelFilters.ColumnCount = 6;
            this.tlpModelFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 24F));
            this.tlpModelFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.tlpModelFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14F));
            this.tlpModelFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16F));
            this.tlpModelFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.tlpModelFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12F));
            this.tlpModelFilters.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpModelFilters.Height = 34;
            this.tlpModelFilters.RowCount = 1;
            this.tlpModelFilters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpModelFilters.Visible = false;

            this.txtModelSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtModelSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtModelSearch.Margin = new System.Windows.Forms.Padding(0, 2, 6, 2);
            this.txtModelSearch.Name = "txtModelSearch";
            this.txtModelSearch.TextChanged += new System.EventHandler(this.ModelFilter_Changed);

            this.cmbBrandFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbBrandFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBrandFilter.Margin = new System.Windows.Forms.Padding(0, 2, 6, 2);
            this.cmbBrandFilter.Name = "cmbBrandFilter";
            this.cmbBrandFilter.SelectedIndexChanged += new System.EventHandler(this.ModelFilter_Changed);

            this.cmbModelStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbModelStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbModelStatus.Margin = new System.Windows.Forms.Padding(0, 2, 6, 2);
            this.cmbModelStatus.Name = "cmbModelStatus";
            this.cmbModelStatus.SelectedIndexChanged += new System.EventHandler(this.ModelFilter_Changed);

            this.cmbAvailability.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbAvailability.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAvailability.Margin = new System.Windows.Forms.Padding(0, 2, 6, 2);
            this.cmbAvailability.Name = "cmbAvailability";
            this.cmbAvailability.SelectedIndexChanged += new System.EventHandler(this.ModelFilter_Changed);

            this.cmbModelSort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbModelSort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbModelSort.Margin = new System.Windows.Forms.Padding(0, 2, 6, 2);
            this.cmbModelSort.Name = "cmbModelSort";
            this.cmbModelSort.SelectedIndexChanged += new System.EventHandler(this.ModelFilter_Changed);

            this.btnModelClear.BackColor = System.Drawing.Color.White;
            this.btnModelClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModelClear.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnModelClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(209, 213, 219);
            this.btnModelClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModelClear.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnModelClear.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnModelClear.Text = "Temizle";
            this.btnModelClear.UseVisualStyleBackColor = false;
            this.btnModelClear.Click += new System.EventHandler(this.BtnModelClear_Click);

            this.tlpModelFilters.Controls.Add(this.txtModelSearch, 0, 0);
            this.tlpModelFilters.Controls.Add(this.cmbBrandFilter, 1, 0);
            this.tlpModelFilters.Controls.Add(this.cmbModelStatus, 2, 0);
            this.tlpModelFilters.Controls.Add(this.cmbAvailability, 3, 0);
            this.tlpModelFilters.Controls.Add(this.cmbModelSort, 4, 0);
            this.tlpModelFilters.Controls.Add(this.btnModelClear, 5, 0);

            this.lblResultCount.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblResultCount.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblResultCount.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblResultCount.Height = 20;
            this.lblResultCount.Name = "lblResultCount";
            this.lblResultCount.Text = "0 kayıt bulundu";
            this.lblResultCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // pnlTableHost
            this.pnlTableHost.BackColor = System.Drawing.Color.White;
            this.pnlTableHost.Controls.Add(this.pnlEmptyState);
            this.pnlTableHost.Controls.Add(this.dgvModels);
            this.pnlTableHost.Controls.Add(this.dgvBrands);
            this.pnlTableHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTableHost.Padding = new System.Windows.Forms.Padding(1, 12, 1, 1);

            headerStyle.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            headerStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 8.75F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(255, 247, 204);
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            altCellStyle.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);

            ConfigureGridBase(this.dgvBrands, "dgvBrands", headerStyle, cellStyle, altCellStyle);
            this.dgvBrands.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colBrandId, this.colBrandName, this.colBrandModelCount, this.colBrandAvailModelCount,
                this.colBrandListingCount, this.colBrandStatus, this.colBrandCreatedAt, this.colBrandActions });
            this.dgvBrands.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvBrands_CellClick);
            this.dgvBrands.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvBrands_CellDoubleClick);
            this.dgvBrands.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.DgvBrands_CellMouseDown);
            this.dgvBrands.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvBrands_CellFormatting);

            this.colBrandId.FillWeight = 9F; this.colBrandId.HeaderText = "Marka No"; this.colBrandId.Name = "colBrandId";
            this.colBrandName.FillWeight = 24F; this.colBrandName.HeaderText = "Marka Adı"; this.colBrandName.Name = "colBrandName";
            this.colBrandModelCount.FillWeight = 12F; this.colBrandModelCount.HeaderText = "Model Sayısı"; this.colBrandModelCount.Name = "colBrandModelCount";
            this.colBrandAvailModelCount.FillWeight = 14F; this.colBrandAvailModelCount.HeaderText = "Kullanılabilir Model"; this.colBrandAvailModelCount.Name = "colBrandAvailModelCount";
            this.colBrandListingCount.FillWeight = 11F; this.colBrandListingCount.HeaderText = "İlan Sayısı"; this.colBrandListingCount.Name = "colBrandListingCount";
            this.colBrandStatus.FillWeight = 10F; this.colBrandStatus.HeaderText = "Durum"; this.colBrandStatus.Name = "colBrandStatus";
            this.colBrandCreatedAt.FillWeight = 11F; this.colBrandCreatedAt.HeaderText = "Eklenme Tarihi"; this.colBrandCreatedAt.Name = "colBrandCreatedAt";
            this.colBrandActions.FillWeight = 10F; this.colBrandActions.HeaderText = "İşlemler"; this.colBrandActions.Name = "colBrandActions";
            this.colBrandActions.Text = "İşlemler ▾"; this.colBrandActions.UseColumnTextForButtonValue = true;

            ConfigureGridBase(this.dgvModels, "dgvModels", headerStyle, cellStyle, altCellStyle);
            this.dgvModels.Visible = false;
            this.dgvModels.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colModelId, this.colModelBrand, this.colModelName, this.colModelListingCount,
                this.colModelStatus, this.colModelAvailability, this.colModelCreatedAt, this.colModelActions });
            this.dgvModels.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvModels_CellClick);
            this.dgvModels.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.DgvModels_CellMouseDown);
            this.dgvModels.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvModels_CellFormatting);

            this.colModelId.FillWeight = 9F; this.colModelId.HeaderText = "Model No"; this.colModelId.Name = "colModelId";
            this.colModelBrand.FillWeight = 18F; this.colModelBrand.HeaderText = "Marka"; this.colModelBrand.Name = "colModelBrand";
            this.colModelName.FillWeight = 20F; this.colModelName.HeaderText = "Model Adı"; this.colModelName.Name = "colModelName";
            this.colModelListingCount.FillWeight = 11F; this.colModelListingCount.HeaderText = "İlan Sayısı"; this.colModelListingCount.Name = "colModelListingCount";
            this.colModelStatus.FillWeight = 11F; this.colModelStatus.HeaderText = "Model Durumu"; this.colModelStatus.Name = "colModelStatus";
            this.colModelAvailability.FillWeight = 13F; this.colModelAvailability.HeaderText = "Kullanılabilirlik"; this.colModelAvailability.Name = "colModelAvailability";
            this.colModelCreatedAt.FillWeight = 11F; this.colModelCreatedAt.HeaderText = "Eklenme Tarihi"; this.colModelCreatedAt.Name = "colModelCreatedAt";
            this.colModelActions.FillWeight = 10F; this.colModelActions.HeaderText = "İşlemler"; this.colModelActions.Name = "colModelActions";
            this.colModelActions.Text = "İşlemler ▾"; this.colModelActions.UseColumnTextForButtonValue = true;

            // pnlEmptyState
            this.pnlEmptyState.BackColor = System.Drawing.Color.White;
            this.pnlEmptyState.Controls.Add(this.btnEmptyAction);
            this.pnlEmptyState.Controls.Add(this.lblEmptyTitle);
            this.pnlEmptyState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEmptyState.Name = "pnlEmptyState";
            this.pnlEmptyState.Visible = false;

            this.lblEmptyTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEmptyTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblEmptyTitle.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblEmptyTitle.Height = 76;
            this.lblEmptyTitle.Padding = new System.Windows.Forms.Padding(0, 32, 0, 0);
            this.lblEmptyTitle.Text = "Arama kriterlerinize uygun kayıt bulunamadı.";
            this.lblEmptyTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.btnEmptyAction.BackColor = System.Drawing.Color.FromArgb(255, 214, 0);
            this.btnEmptyAction.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEmptyAction.FlatAppearance.BorderSize = 0;
            this.btnEmptyAction.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEmptyAction.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold);
            this.btnEmptyAction.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnEmptyAction.Location = new System.Drawing.Point(480, 92);
            this.btnEmptyAction.Size = new System.Drawing.Size(164, 36);
            this.btnEmptyAction.Text = "Filtreleri Temizle";
            this.btnEmptyAction.UseVisualStyleBackColor = false;
            this.btnEmptyAction.Click += new System.EventHandler(this.BtnEmptyAction_Click);

            // cmsBrandActions
            this.cmsBrandActions.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.miBrandViewModels, this.miBrandEdit, this.miBrandAddModel, this.tssB1,
                this.miBrandDeactivate, this.miBrandActivate, this.tssB2, this.miBrandDelete });
            this.cmsBrandActions.Name = "cmsBrandActions";
            this.miBrandViewModels.Text = "Modelleri Görüntüle"; this.miBrandViewModels.Click += new System.EventHandler(this.MiBrandViewModels_Click);
            this.miBrandEdit.Text = "Düzenle"; this.miBrandEdit.Click += new System.EventHandler(this.MiBrandEdit_Click);
            this.miBrandAddModel.Text = "Model Ekle"; this.miBrandAddModel.Click += new System.EventHandler(this.MiBrandAddModel_Click);
            this.miBrandDeactivate.Text = "Pasifleştir"; this.miBrandDeactivate.Click += new System.EventHandler(this.MiBrandDeactivate_Click);
            this.miBrandActivate.Text = "Etkinleştir"; this.miBrandActivate.Click += new System.EventHandler(this.MiBrandActivate_Click);
            this.miBrandDelete.Text = "Sil"; this.miBrandDelete.Click += new System.EventHandler(this.MiBrandDelete_Click);

            // cmsModelActions
            this.cmsModelActions.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.miModelEdit, this.tssM1, this.miModelDeactivate, this.miModelActivate, this.tssM2, this.miModelDelete });
            this.cmsModelActions.Name = "cmsModelActions";
            this.miModelEdit.Text = "Düzenle"; this.miModelEdit.Click += new System.EventHandler(this.MiModelEdit_Click);
            this.miModelDeactivate.Text = "Pasifleştir"; this.miModelDeactivate.Click += new System.EventHandler(this.MiModelDeactivate_Click);
            this.miModelActivate.Text = "Etkinleştir"; this.miModelActivate.Click += new System.EventHandler(this.MiModelActivate_Click);
            this.miModelDelete.Text = "Sil"; this.miModelDelete.Click += new System.EventHandler(this.MiModelDelete_Click);

            // VehicleManagementControl
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.Controls.Add(this.pnlRoot);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "VehicleManagementControl";
            this.Size = new System.Drawing.Size(1160, 820);

            this.pnlRoot.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeaderLeft.ResumeLayout(false);
            this.pnlHeaderLeft.PerformLayout();
            this.pnlHeaderRight.ResumeLayout(false);
            this.pnlStatistics.ResumeLayout(false);
            this.pnlStatTotalBrands.ResumeLayout(false);
            this.pnlStatActiveBrands.ResumeLayout(false);
            this.pnlStatTotalModels.ResumeLayout(false);
            this.pnlStatAvailModels.ResumeLayout(false);
            this.pnlCatalogTabs.ResumeLayout(false);
            this.pnlFilterHost.ResumeLayout(false);
            this.tlpBrandFilters.ResumeLayout(false);
            this.tlpBrandFilters.PerformLayout();
            this.tlpModelFilters.ResumeLayout(false);
            this.tlpModelFilters.PerformLayout();
            this.pnlTableHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBrands)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvModels)).EndInit();
            this.pnlEmptyState.ResumeLayout(false);
            this.cmsBrandActions.ResumeLayout(false);
            this.cmsModelActions.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void ConfigureStatCard(
            System.Windows.Forms.Panel card,
            System.Windows.Forms.Panel iconPanel,
            System.Windows.Forms.Label cap,
            System.Windows.Forms.Label val,
            string iconKey,
            string caption,
            System.Windows.Forms.Padding margin)
        {
            card.BackColor = System.Drawing.Color.White;
            card.Dock = System.Windows.Forms.DockStyle.Fill;
            card.Margin = margin;
            card.Paint += new System.Windows.Forms.PaintEventHandler(this.CardBorder_Paint);

            iconPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            iconPanel.Location = new System.Drawing.Point(card.Width - 34, 12);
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

        private static void ConfigureTabButton(System.Windows.Forms.Button btn, string name, string text)
        {
            btn.AutoSize = true;
            btn.BackColor = System.Drawing.Color.White;
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
            btn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(209, 213, 219);
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.Font = new System.Drawing.Font("Segoe UI", 9F);
            btn.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            btn.Height = 32;
            btn.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            btn.Name = name;
            btn.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            btn.Text = text;
            btn.UseVisualStyleBackColor = false;
        }

        private static void ConfigureGridBase(
            System.Windows.Forms.DataGridView dgv,
            string name,
            System.Windows.Forms.DataGridViewCellStyle headerStyle,
            System.Windows.Forms.DataGridViewCellStyle cellStyle,
            System.Windows.Forms.DataGridViewCellStyle altCellStyle)
        {
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = System.Drawing.Color.White;
            dgv.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dgv.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle = headerStyle;
            dgv.ColumnHeadersHeight = 36;
            dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.DefaultCellStyle = cellStyle;
            dgv.AlternatingRowsDefaultCellStyle = altCellStyle;
            dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            dgv.EnableHeadersVisualStyles = false;
            dgv.GridColor = System.Drawing.Color.FromArgb(229, 231, 235);
            dgv.MultiSelect = false;
            dgv.Name = name;
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.RowTemplate.Height = 38;
            dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        }

        #endregion

        private System.Windows.Forms.Panel pnlRoot;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlHeaderLeft;
        private System.Windows.Forms.Panel pnlHeaderRight;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Button btnCreateBrand;
        private System.Windows.Forms.Button btnCreateModel;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.TableLayoutPanel pnlStatistics;
        private System.Windows.Forms.Panel pnlStatTotalBrands;
        private System.Windows.Forms.Panel pnlStatTotalBrandsIcon;
        private System.Windows.Forms.Label lblStatTotalBrandsCap;
        private System.Windows.Forms.Label lblTotalBrands;
        private System.Windows.Forms.Panel pnlStatActiveBrands;
        private System.Windows.Forms.Panel pnlStatActiveBrandsIcon;
        private System.Windows.Forms.Label lblStatActiveBrandsCap;
        private System.Windows.Forms.Label lblActiveBrands;
        private System.Windows.Forms.Panel pnlStatTotalModels;
        private System.Windows.Forms.Panel pnlStatTotalModelsIcon;
        private System.Windows.Forms.Label lblStatTotalModelsCap;
        private System.Windows.Forms.Label lblTotalModels;
        private System.Windows.Forms.Panel pnlStatAvailModels;
        private System.Windows.Forms.Panel pnlStatAvailModelsIcon;
        private System.Windows.Forms.Label lblStatAvailModelsCap;
        private System.Windows.Forms.Label lblAvailableModels;
        private System.Windows.Forms.FlowLayoutPanel pnlCatalogTabs;
        private System.Windows.Forms.Button btnBrands;
        private System.Windows.Forms.Button btnModels;
        private System.Windows.Forms.Panel pnlFilterHost;
        private System.Windows.Forms.TableLayoutPanel tlpBrandFilters;
        private System.Windows.Forms.TextBox txtBrandSearch;
        private System.Windows.Forms.ComboBox cmbBrandStatus;
        private System.Windows.Forms.ComboBox cmbBrandSort;
        private System.Windows.Forms.Button btnBrandClear;
        private System.Windows.Forms.TableLayoutPanel tlpModelFilters;
        private System.Windows.Forms.TextBox txtModelSearch;
        private System.Windows.Forms.ComboBox cmbBrandFilter;
        private System.Windows.Forms.ComboBox cmbModelStatus;
        private System.Windows.Forms.ComboBox cmbAvailability;
        private System.Windows.Forms.ComboBox cmbModelSort;
        private System.Windows.Forms.Button btnModelClear;
        private System.Windows.Forms.Label lblResultCount;
        private System.Windows.Forms.Panel pnlTableHost;
        private System.Windows.Forms.DataGridView dgvBrands;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBrandId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBrandName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBrandModelCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBrandAvailModelCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBrandListingCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBrandStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBrandCreatedAt;
        private System.Windows.Forms.DataGridViewButtonColumn colBrandActions;
        private System.Windows.Forms.DataGridView dgvModels;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModelId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModelBrand;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModelName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModelListingCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModelStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModelAvailability;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModelCreatedAt;
        private System.Windows.Forms.DataGridViewButtonColumn colModelActions;
        private System.Windows.Forms.Panel pnlEmptyState;
        private System.Windows.Forms.Label lblEmptyTitle;
        private System.Windows.Forms.Button btnEmptyAction;
        private System.Windows.Forms.ContextMenuStrip cmsBrandActions;
        private System.Windows.Forms.ToolStripMenuItem miBrandViewModels;
        private System.Windows.Forms.ToolStripMenuItem miBrandEdit;
        private System.Windows.Forms.ToolStripMenuItem miBrandAddModel;
        private System.Windows.Forms.ToolStripSeparator tssB1;
        private System.Windows.Forms.ToolStripMenuItem miBrandDeactivate;
        private System.Windows.Forms.ToolStripMenuItem miBrandActivate;
        private System.Windows.Forms.ToolStripSeparator tssB2;
        private System.Windows.Forms.ToolStripMenuItem miBrandDelete;
        private System.Windows.Forms.ContextMenuStrip cmsModelActions;
        private System.Windows.Forms.ToolStripMenuItem miModelEdit;
        private System.Windows.Forms.ToolStripSeparator tssM1;
        private System.Windows.Forms.ToolStripMenuItem miModelDeactivate;
        private System.Windows.Forms.ToolStripMenuItem miModelActivate;
        private System.Windows.Forms.ToolStripSeparator tssM2;
        private System.Windows.Forms.ToolStripMenuItem miModelDelete;
    }
}
