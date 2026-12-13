namespace Gaziden_VTYS_Proje.UI.Controls.Admin
{
    partial class ReportsControl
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
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altCellStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this.pnlScrollHost = new System.Windows.Forms.Panel();
            this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlHeaderLeft = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.pnlHeaderRight = new System.Windows.Forms.Panel();
            this.lblDataSource = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.pnlStatistics = new System.Windows.Forms.TableLayoutPanel();
            this.pnlStatTotal = new System.Windows.Forms.Panel();
            this.lblStatTotalCap = new System.Windows.Forms.Label();
            this.lblTotalListings = new System.Windows.Forms.Label();
            this.pnlStatVisible = new System.Windows.Forms.Panel();
            this.lblStatVisibleCap = new System.Windows.Forms.Label();
            this.lblVisibleListings = new System.Windows.Forms.Label();
            this.pnlStatAvgPrice = new System.Windows.Forms.Panel();
            this.lblStatAvgPriceCap = new System.Windows.Forms.Label();
            this.lblAveragePrice = new System.Windows.Forms.Label();
            this.pnlStatFavorites = new System.Windows.Forms.Panel();
            this.lblStatFavoritesCap = new System.Windows.Forms.Label();
            this.lblTotalFavorites = new System.Windows.Forms.Label();
            this.pnlConfigCard = new System.Windows.Forms.Panel();
            this.tlpReportSelector = new System.Windows.Forms.TableLayoutPanel();
            this.lblCatCap = new System.Windows.Forms.Label();
            this.cmbReportCategory = new System.Windows.Forms.ComboBox();
            this.lblTypeCap = new System.Windows.Forms.Label();
            this.cmbReportType = new System.Windows.Forms.ComboBox();
            this.lblReportDescription = new System.Windows.Forms.Label();
            this.pnlReportParameters = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlParamScope = new System.Windows.Forms.Panel();
            this.cmbListingScope = new System.Windows.Forms.ComboBox();
            this.pnlParamStartDate = new System.Windows.Forms.Panel();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.pnlParamEndDate = new System.Windows.Forms.Panel();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.pnlParamBrand = new System.Windows.Forms.Panel();
            this.cmbBrand = new System.Windows.Forms.ComboBox();
            this.pnlParamModel = new System.Windows.Forms.Panel();
            this.cmbModel = new System.Windows.Forms.ComboBox();
            this.pnlParamCity = new System.Windows.Forms.Panel();
            this.cmbCity = new System.Windows.Forms.ComboBox();
            this.pnlParamMinPrice = new System.Windows.Forms.Panel();
            this.nudMinPrice = new System.Windows.Forms.NumericUpDown();
            this.pnlParamMaxPrice = new System.Windows.Forms.Panel();
            this.nudMaxPrice = new System.Windows.Forms.NumericUpDown();
            this.pnlParamMinYear = new System.Windows.Forms.Panel();
            this.nudMinYear = new System.Windows.Forms.NumericUpDown();
            this.pnlParamMaxYear = new System.Windows.Forms.Panel();
            this.nudMaxYear = new System.Windows.Forms.NumericUpDown();
            this.pnlParamMinCount = new System.Windows.Forms.Panel();
            this.nudMinListingCount = new System.Windows.Forms.NumericUpDown();
            this.pnlParamLimit = new System.Windows.Forms.Panel();
            this.cmbResultLimit = new System.Windows.Forms.ComboBox();
            this.pnlConfigActions = new System.Windows.Forms.Panel();
            this.lblValidation = new System.Windows.Forms.Label();
            this.btnExportCsv = new System.Windows.Forms.Button();
            this.btnClearParameters = new System.Windows.Forms.Button();
            this.btnRunReport = new System.Windows.Forms.Button();
            this.pnlReportSummary = new System.Windows.Forms.Panel();
            this.lblReportStatus = new System.Windows.Forms.Label();
            this.lblResultCount = new System.Windows.Forms.Label();
            this.lblGeneratedAt = new System.Windows.Forms.Label();
            this.lblSummaryDetails = new System.Windows.Forms.Label();
            this.pnlChartCard = new System.Windows.Forms.Panel();
            this.pnlChart = new System.Windows.Forms.Panel();
            this.pnlResultsCard = new System.Windows.Forms.Panel();
            this.dgvReportResults = new System.Windows.Forms.DataGridView();
            this.pnlEmptyState = new System.Windows.Forms.Panel();
            this.lblEmptyMessage = new System.Windows.Forms.Label();

            this.pnlScrollHost.SuspendLayout();
            this.tlpRoot.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlHeaderLeft.SuspendLayout();
            this.pnlHeaderRight.SuspendLayout();
            this.pnlStatistics.SuspendLayout();
            this.pnlStatTotal.SuspendLayout();
            this.pnlStatVisible.SuspendLayout();
            this.pnlStatAvgPrice.SuspendLayout();
            this.pnlStatFavorites.SuspendLayout();
            this.pnlConfigCard.SuspendLayout();
            this.tlpReportSelector.SuspendLayout();
            this.pnlReportParameters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaxPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaxYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinListingCount)).BeginInit();
            this.pnlConfigActions.SuspendLayout();
            this.pnlReportSummary.SuspendLayout();
            this.pnlChartCard.SuspendLayout();
            this.pnlResultsCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReportResults)).BeginInit();
            this.pnlEmptyState.SuspendLayout();
            this.SuspendLayout();

            // pnlScrollHost
            this.pnlScrollHost.AutoScroll = true;
            this.pnlScrollHost.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.pnlScrollHost.Controls.Add(this.tlpRoot);
            this.pnlScrollHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlScrollHost.Padding = new System.Windows.Forms.Padding(24, 18, 24, 24);
            this.pnlScrollHost.Name = "pnlScrollHost";
            this.pnlScrollHost.Resize += new System.EventHandler(this.PnlScrollHost_Resize);

            // tlpRoot
            this.tlpRoot.AutoSize = true;
            this.tlpRoot.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Controls.Add(this.pnlHeader, 0, 0);
            this.tlpRoot.Controls.Add(this.pnlStatistics, 0, 1);
            this.tlpRoot.Controls.Add(this.pnlConfigCard, 0, 2);
            this.tlpRoot.Controls.Add(this.pnlReportSummary, 0, 3);
            this.tlpRoot.Controls.Add(this.pnlChartCard, 0, 4);
            this.tlpRoot.Controls.Add(this.pnlResultsCard, 0, 5);
            this.tlpRoot.Location = new System.Drawing.Point(24, 18);
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.RowCount = 6;
            for (int i = 0; i < 6; i++)
            {
                this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            }
            this.tlpRoot.Size = new System.Drawing.Size(1100, 1080);

            // pnlHeader
            this.pnlHeader.Controls.Add(this.pnlHeaderLeft);
            this.pnlHeader.Controls.Add(this.pnlHeaderRight);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeader.Height = 64;
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);

            this.pnlHeaderRight.Controls.Add(this.lblDataSource);
            this.pnlHeaderRight.Controls.Add(this.btnRefresh);
            this.pnlHeaderRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlHeaderRight.Width = 370;

            this.lblDataSource.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblDataSource.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblDataSource.ForeColor = System.Drawing.Color.FromArgb(255, 214, 0);
            this.lblDataSource.Location = new System.Drawing.Point(4, 12);
            this.lblDataSource.Name = "lblDataSource";
            this.lblDataSource.Size = new System.Drawing.Size(216, 30);
            this.lblDataSource.Text = "Veri Kaynağı: Bellek İçi Önizleme";
            this.lblDataSource.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.btnRefresh.BackColor = System.Drawing.Color.White;
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(209, 213, 219);
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnRefresh.Location = new System.Drawing.Point(228, 8);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(140, 38);
            this.btnRefresh.Text = "Verileri Yenile";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);

            this.pnlHeaderLeft.Controls.Add(this.lblDescription);
            this.pnlHeaderLeft.Controls.Add(this.lblTitle);
            this.pnlHeaderLeft.Dock = System.Windows.Forms.DockStyle.Fill;

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Raporlar ve İstatistikler";

            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblDescription.Location = new System.Drawing.Point(2, 34);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Text = "Platform verilerini analiz edin ve gelişmiş raporları görüntüleyin.";

            // pnlStatistics (4 overview cards)
            this.pnlStatistics.ColumnCount = 4;
            for (int i = 0; i < 4; i++) this.pnlStatistics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.pnlStatistics.Controls.Add(this.pnlStatTotal, 0, 0);
            this.pnlStatistics.Controls.Add(this.pnlStatVisible, 1, 0);
            this.pnlStatistics.Controls.Add(this.pnlStatAvgPrice, 2, 0);
            this.pnlStatistics.Controls.Add(this.pnlStatFavorites, 3, 0);
            this.pnlStatistics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStatistics.Height = 86;
            this.pnlStatistics.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlStatistics.Name = "pnlStatistics";
            this.pnlStatistics.RowCount = 1;
            this.pnlStatistics.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            ConfigureStatCard(this.pnlStatTotal, this.lblStatTotalCap, this.lblTotalListings, "Toplam İlan", new System.Windows.Forms.Padding(0, 0, 10, 0));
            ConfigureStatCard(this.pnlStatVisible, this.lblStatVisibleCap, this.lblVisibleListings, "Yayındaki İlan", new System.Windows.Forms.Padding(0, 0, 10, 0));
            ConfigureStatCard(this.pnlStatAvgPrice, this.lblStatAvgPriceCap, this.lblAveragePrice, "Ortalama İlan Fiyatı", new System.Windows.Forms.Padding(0, 0, 10, 0));
            ConfigureStatCard(this.pnlStatFavorites, this.lblStatFavoritesCap, this.lblTotalFavorites, "Toplam Favori", new System.Windows.Forms.Padding(0));

            this.lblTotalListings.Name = "lblTotalListings";
            this.lblVisibleListings.Name = "lblVisibleListings";
            this.lblAveragePrice.Name = "lblAveragePrice";
            this.lblTotalFavorites.Name = "lblTotalFavorites";

            // pnlConfigCard
            this.pnlConfigCard.AutoSize = true;
            this.pnlConfigCard.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlConfigCard.BackColor = System.Drawing.Color.White;
            this.pnlConfigCard.Controls.Add(this.pnlConfigActions);
            this.pnlConfigCard.Controls.Add(this.pnlReportParameters);
            this.pnlConfigCard.Controls.Add(this.lblReportDescription);
            this.pnlConfigCard.Controls.Add(this.tlpReportSelector);
            this.pnlConfigCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlConfigCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlConfigCard.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlConfigCard.Paint += new System.Windows.Forms.PaintEventHandler(this.CardBorder_Paint);

            // tlpReportSelector
            this.tlpReportSelector.ColumnCount = 2;
            this.tlpReportSelector.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.tlpReportSelector.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.tlpReportSelector.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpReportSelector.Height = 52;
            this.tlpReportSelector.RowCount = 2;
            this.tlpReportSelector.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 18F));
            this.tlpReportSelector.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));

            this.lblCatCap.Text = "Rapor Kategorisi"; this.lblCatCap.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold); this.lblCatCap.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128); this.lblCatCap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTypeCap.Text = "Rapor Türü"; this.lblTypeCap.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold); this.lblTypeCap.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128); this.lblTypeCap.Dock = System.Windows.Forms.DockStyle.Fill;

            this.cmbReportCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbReportCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReportCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbReportCategory.Margin = new System.Windows.Forms.Padding(0, 2, 12, 2);
            this.cmbReportCategory.Name = "cmbReportCategory";
            this.cmbReportCategory.SelectedIndexChanged += new System.EventHandler(this.CmbReportCategory_SelectedIndexChanged);

            this.cmbReportType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbReportType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReportType.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbReportType.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.cmbReportType.Name = "cmbReportType";
            this.cmbReportType.SelectedIndexChanged += new System.EventHandler(this.CmbReportType_SelectedIndexChanged);

            this.tlpReportSelector.Controls.Add(this.lblCatCap, 0, 0);
            this.tlpReportSelector.Controls.Add(this.lblTypeCap, 1, 0);
            this.tlpReportSelector.Controls.Add(this.cmbReportCategory, 0, 1);
            this.tlpReportSelector.Controls.Add(this.cmbReportType, 1, 1);

            // lblReportDescription
            this.lblReportDescription.AutoSize = false;
            this.lblReportDescription.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblReportDescription.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblReportDescription.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblReportDescription.Height = 36;
            this.lblReportDescription.Name = "lblReportDescription";
            this.lblReportDescription.Padding = new System.Windows.Forms.Padding(0, 6, 0, 4);

            // pnlReportParameters
            this.pnlReportParameters.AutoSize = true;
            this.pnlReportParameters.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlReportParameters.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlReportParameters.Name = "pnlReportParameters";
            this.pnlReportParameters.Padding = new System.Windows.Forms.Padding(0, 4, 0, 6);

            BuildParamBox(this.pnlParamScope, "İlan Kapsamı", this.cmbListingScope, 185);
            this.cmbListingScope.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbListingScope.Name = "cmbListingScope";

            BuildParamBox(this.pnlParamStartDate, "Başlangıç Tarihi", this.dtpStartDate, 145);
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartDate.ShowCheckBox = true;
            this.dtpStartDate.Checked = false;
            this.dtpStartDate.Name = "dtpStartDate";

            BuildParamBox(this.pnlParamEndDate, "Bitiş Tarihi", this.dtpEndDate, 145);
            this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEndDate.ShowCheckBox = true;
            this.dtpEndDate.Checked = false;
            this.dtpEndDate.Name = "dtpEndDate";

            BuildParamBox(this.pnlParamBrand, "Marka", this.cmbBrand, 150);
            this.cmbBrand.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBrand.Name = "cmbBrand";
            this.cmbBrand.SelectedIndexChanged += new System.EventHandler(this.CmbBrand_SelectedIndexChanged);

            BuildParamBox(this.pnlParamModel, "Model", this.cmbModel, 145);
            this.cmbModel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbModel.Name = "cmbModel";

            BuildParamBox(this.pnlParamCity, "Şehir", this.cmbCity, 135);
            this.cmbCity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCity.Name = "cmbCity";

            BuildParamBox(this.pnlParamMinPrice, "Min. Fiyat (TL)", this.nudMinPrice, 135);
            this.nudMinPrice.Maximum = 100000000M; this.nudMinPrice.Increment = 50000M; this.nudMinPrice.ThousandsSeparator = true;
            this.nudMinPrice.Name = "nudMinPrice";

            BuildParamBox(this.pnlParamMaxPrice, "Maks. Fiyat (TL)", this.nudMaxPrice, 135);
            this.nudMaxPrice.Maximum = 100000000M; this.nudMaxPrice.Increment = 50000M; this.nudMaxPrice.ThousandsSeparator = true;
            this.nudMaxPrice.Name = "nudMaxPrice";

            BuildParamBox(this.pnlParamMinYear, "Min. Model Yılı", this.nudMinYear, 115);
            this.nudMinYear.Minimum = 0; this.nudMinYear.Maximum = 2100; this.nudMinYear.Value = 0;
            this.nudMinYear.Name = "nudMinYear";

            BuildParamBox(this.pnlParamMaxYear, "Maks. Model Yılı", this.nudMaxYear, 115);
            this.nudMaxYear.Minimum = 0; this.nudMaxYear.Maximum = 2100; this.nudMaxYear.Value = 0;
            this.nudMaxYear.Name = "nudMaxYear";

            BuildParamBox(this.pnlParamMinCount, "Min. İlan Sayısı", this.nudMinListingCount, 115);
            this.nudMinListingCount.Minimum = 0; this.nudMinListingCount.Maximum = 10000;
            this.nudMinListingCount.Name = "nudMinListingCount";

            BuildParamBox(this.pnlParamLimit, "Sonuç Limiti", this.cmbResultLimit, 120);
            this.cmbResultLimit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbResultLimit.Name = "cmbResultLimit";

            this.pnlReportParameters.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.pnlParamScope, this.pnlParamStartDate, this.pnlParamEndDate, this.pnlParamBrand,
                this.pnlParamModel, this.pnlParamCity, this.pnlParamMinPrice, this.pnlParamMaxPrice,
                this.pnlParamMinYear, this.pnlParamMaxYear, this.pnlParamMinCount, this.pnlParamLimit });

            // pnlConfigActions
            this.pnlConfigActions.Controls.Add(this.lblValidation);
            this.pnlConfigActions.Controls.Add(this.btnExportCsv);
            this.pnlConfigActions.Controls.Add(this.btnClearParameters);
            this.pnlConfigActions.Controls.Add(this.btnRunReport);
            this.pnlConfigActions.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlConfigActions.Height = 42;
            this.pnlConfigActions.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);

            this.lblValidation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValidation.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblValidation.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblValidation.Name = "lblValidation";
            this.lblValidation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.btnExportCsv.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnExportCsv.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportCsv.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnExportCsv.Enabled = false;
            this.btnExportCsv.FlatAppearance.BorderSize = 0;
            this.btnExportCsv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportCsv.Font = new System.Drawing.Font("Segoe UI Semibold", 8.75F, System.Drawing.FontStyle.Bold);
            this.btnExportCsv.ForeColor = System.Drawing.Color.White;
            this.btnExportCsv.Name = "btnExportCsv";
            this.btnExportCsv.Width = 156;
            this.btnExportCsv.Text = "CSV Olarak Dışa Aktar";
            this.btnExportCsv.UseVisualStyleBackColor = false;
            this.btnExportCsv.Click += new System.EventHandler(this.BtnExportCsv_Click);

            this.btnClearParameters.BackColor = System.Drawing.Color.White;
            this.btnClearParameters.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearParameters.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnClearParameters.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(209, 213, 219);
            this.btnClearParameters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearParameters.Font = new System.Drawing.Font("Segoe UI Semibold", 8.75F, System.Drawing.FontStyle.Bold);
            this.btnClearParameters.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnClearParameters.Name = "btnClearParameters";
            this.btnClearParameters.Width = 136;
            this.btnClearParameters.Text = "Parametreleri Temizle";
            this.btnClearParameters.UseVisualStyleBackColor = false;
            this.btnClearParameters.Click += new System.EventHandler(this.BtnClearParameters_Click);

            this.btnRunReport.BackColor = System.Drawing.Color.FromArgb(255, 214, 0);
            this.btnRunReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRunReport.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnRunReport.FlatAppearance.BorderSize = 0;
            this.btnRunReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRunReport.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnRunReport.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnRunReport.Name = "btnRunReport";
            this.btnRunReport.Width = 136;
            this.btnRunReport.Text = "Raporu Çalıştır";
            this.btnRunReport.UseVisualStyleBackColor = false;
            this.btnRunReport.Click += new System.EventHandler(this.BtnRunReport_Click);

            // pnlReportSummary
            this.pnlReportSummary.BackColor = System.Drawing.Color.White;
            this.pnlReportSummary.Controls.Add(this.lblSummaryDetails);
            this.pnlReportSummary.Controls.Add(this.lblGeneratedAt);
            this.pnlReportSummary.Controls.Add(this.lblResultCount);
            this.pnlReportSummary.Controls.Add(this.lblReportStatus);
            this.pnlReportSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReportSummary.Height = 62;
            this.pnlReportSummary.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlReportSummary.Name = "pnlReportSummary";
            this.pnlReportSummary.Padding = new System.Windows.Forms.Padding(16, 8, 16, 8);
            this.pnlReportSummary.Visible = false;
            this.pnlReportSummary.Paint += new System.Windows.Forms.PaintEventHandler(this.CardBorder_Paint);

            this.lblResultCount.AutoSize = true;
            this.lblResultCount.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold);
            this.lblResultCount.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblResultCount.Location = new System.Drawing.Point(16, 10);
            this.lblResultCount.Name = "lblResultCount";
            this.lblResultCount.Text = "0 satır";

            this.lblGeneratedAt.AutoSize = true;
            this.lblGeneratedAt.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblGeneratedAt.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblGeneratedAt.Location = new System.Drawing.Point(180, 11);
            this.lblGeneratedAt.Name = "lblGeneratedAt";

            this.lblReportStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblReportStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblReportStatus.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.lblReportStatus.Location = new System.Drawing.Point(620, 10);
            this.lblReportStatus.Name = "lblReportStatus";
            this.lblReportStatus.Size = new System.Drawing.Size(460, 20);
            this.lblReportStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblSummaryDetails.AutoEllipsis = true;
            this.lblSummaryDetails.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblSummaryDetails.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblSummaryDetails.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblSummaryDetails.Height = 20;
            this.lblSummaryDetails.Name = "lblSummaryDetails";

            // pnlChartCard
            this.pnlChartCard.BackColor = System.Drawing.Color.White;
            this.pnlChartCard.Controls.Add(this.pnlChart);
            this.pnlChartCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChartCard.Height = 230;
            this.pnlChartCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlChartCard.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlChartCard.Visible = false;
            this.pnlChartCard.Paint += new System.Windows.Forms.PaintEventHandler(this.CardBorder_Paint);

            this.pnlChart.BackColor = System.Drawing.Color.White;
            this.pnlChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChart.Name = "pnlChart";
            this.pnlChart.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlChart_Paint);

            // pnlResultsCard
            this.pnlResultsCard.BackColor = System.Drawing.Color.White;
            this.pnlResultsCard.Controls.Add(this.pnlEmptyState);
            this.pnlResultsCard.Controls.Add(this.dgvReportResults);
            this.pnlResultsCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlResultsCard.Height = 360;
            this.pnlResultsCard.Padding = new System.Windows.Forms.Padding(14, 12, 14, 12);
            this.pnlResultsCard.Paint += new System.Windows.Forms.PaintEventHandler(this.CardBorder_Paint);

            headerStyle.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            headerStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 8.75F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(255, 247, 204);
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            altCellStyle.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);

            this.dgvReportResults.AllowUserToAddRows = false;
            this.dgvReportResults.AllowUserToDeleteRows = false;
            this.dgvReportResults.AllowUserToResizeRows = false;
            this.dgvReportResults.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReportResults.BackgroundColor = System.Drawing.Color.White;
            this.dgvReportResults.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvReportResults.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvReportResults.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvReportResults.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvReportResults.ColumnHeadersHeight = 36;
            this.dgvReportResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvReportResults.DefaultCellStyle = cellStyle;
            this.dgvReportResults.AlternatingRowsDefaultCellStyle = altCellStyle;
            this.dgvReportResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReportResults.EnableHeadersVisualStyles = false;
            this.dgvReportResults.GridColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.dgvReportResults.MultiSelect = false;
            this.dgvReportResults.Name = "dgvReportResults";
            this.dgvReportResults.ReadOnly = true;
            this.dgvReportResults.RowHeadersVisible = false;
            this.dgvReportResults.RowTemplate.Height = 34;
            this.dgvReportResults.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReportResults.Visible = false;

            // pnlEmptyState
            this.pnlEmptyState.BackColor = System.Drawing.Color.White;
            this.pnlEmptyState.Controls.Add(this.lblEmptyMessage);
            this.pnlEmptyState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEmptyState.Name = "pnlEmptyState";

            this.lblEmptyMessage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmptyMessage.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblEmptyMessage.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblEmptyMessage.Text = "Bir rapor seçin ve raporu çalıştırın.";
            this.lblEmptyMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ReportsControl
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.Controls.Add(this.pnlScrollHost);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "ReportsControl";
            this.Size = new System.Drawing.Size(1160, 820);

            this.pnlScrollHost.ResumeLayout(false);
            this.pnlScrollHost.PerformLayout();
            this.tlpRoot.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeaderLeft.ResumeLayout(false);
            this.pnlHeaderLeft.PerformLayout();
            this.pnlHeaderRight.ResumeLayout(false);
            this.pnlStatistics.ResumeLayout(false);
            this.pnlStatTotal.ResumeLayout(false);
            this.pnlStatVisible.ResumeLayout(false);
            this.pnlStatAvgPrice.ResumeLayout(false);
            this.pnlStatFavorites.ResumeLayout(false);
            this.pnlConfigCard.ResumeLayout(false);
            this.pnlConfigCard.PerformLayout();
            this.tlpReportSelector.ResumeLayout(false);
            this.pnlReportParameters.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudMinPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaxPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaxYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinListingCount)).EndInit();
            this.pnlConfigActions.ResumeLayout(false);
            this.pnlReportSummary.ResumeLayout(false);
            this.pnlReportSummary.PerformLayout();
            this.pnlChartCard.ResumeLayout(false);
            this.pnlResultsCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReportResults)).EndInit();
            this.pnlEmptyState.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void ConfigureStatCard(System.Windows.Forms.Panel card, System.Windows.Forms.Label cap, System.Windows.Forms.Label val, string caption, System.Windows.Forms.Padding margin)
        {
            card.BackColor = System.Drawing.Color.White;
            card.Dock = System.Windows.Forms.DockStyle.Fill;
            card.Margin = margin;
            card.Paint += new System.Windows.Forms.PaintEventHandler(this.CardBorder_Paint);

            cap.AutoSize = true;
            cap.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            cap.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            cap.Location = new System.Drawing.Point(14, 12);
            cap.Text = caption;

            val.AutoSize = true;
            val.Font = new System.Drawing.Font("Segoe UI", 16.5F, System.Drawing.FontStyle.Bold);
            val.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            val.Location = new System.Drawing.Point(12, 36);
            val.Text = "0";

            card.Controls.Add(cap);
            card.Controls.Add(val);
        }

        private static void BuildParamBox(System.Windows.Forms.Panel host, string caption, System.Windows.Forms.Control input, int width)
        {
            host.Size = new System.Drawing.Size(width, 48);
            host.Margin = new System.Windows.Forms.Padding(0, 2, 10, 4);

            System.Windows.Forms.Label lbl = new System.Windows.Forms.Label();
            lbl.AutoSize = true;
            lbl.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            lbl.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            lbl.Location = new System.Drawing.Point(0, 0);
            lbl.Text = caption;

            input.Location = new System.Drawing.Point(0, 18);
            input.Size = new System.Drawing.Size(width, 24);

            host.Controls.Add(lbl);
            host.Controls.Add(input);
        }

        #endregion

        private System.Windows.Forms.Panel pnlScrollHost;
        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlHeaderLeft;
        private System.Windows.Forms.Panel pnlHeaderRight;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblDataSource;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.TableLayoutPanel pnlStatistics;
        private System.Windows.Forms.Panel pnlStatTotal;
        private System.Windows.Forms.Label lblStatTotalCap;
        private System.Windows.Forms.Label lblTotalListings;
        private System.Windows.Forms.Panel pnlStatVisible;
        private System.Windows.Forms.Label lblStatVisibleCap;
        private System.Windows.Forms.Label lblVisibleListings;
        private System.Windows.Forms.Panel pnlStatAvgPrice;
        private System.Windows.Forms.Label lblStatAvgPriceCap;
        private System.Windows.Forms.Label lblAveragePrice;
        private System.Windows.Forms.Panel pnlStatFavorites;
        private System.Windows.Forms.Label lblStatFavoritesCap;
        private System.Windows.Forms.Label lblTotalFavorites;
        private System.Windows.Forms.Panel pnlConfigCard;
        private System.Windows.Forms.TableLayoutPanel tlpReportSelector;
        private System.Windows.Forms.Label lblCatCap;
        private System.Windows.Forms.ComboBox cmbReportCategory;
        private System.Windows.Forms.Label lblTypeCap;
        private System.Windows.Forms.ComboBox cmbReportType;
        private System.Windows.Forms.Label lblReportDescription;
        private System.Windows.Forms.FlowLayoutPanel pnlReportParameters;
        private System.Windows.Forms.Panel pnlParamScope;
        private System.Windows.Forms.ComboBox cmbListingScope;
        private System.Windows.Forms.Panel pnlParamStartDate;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.Panel pnlParamEndDate;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.Panel pnlParamBrand;
        private System.Windows.Forms.ComboBox cmbBrand;
        private System.Windows.Forms.Panel pnlParamModel;
        private System.Windows.Forms.ComboBox cmbModel;
        private System.Windows.Forms.Panel pnlParamCity;
        private System.Windows.Forms.ComboBox cmbCity;
        private System.Windows.Forms.Panel pnlParamMinPrice;
        private System.Windows.Forms.NumericUpDown nudMinPrice;
        private System.Windows.Forms.Panel pnlParamMaxPrice;
        private System.Windows.Forms.NumericUpDown nudMaxPrice;
        private System.Windows.Forms.Panel pnlParamMinYear;
        private System.Windows.Forms.NumericUpDown nudMinYear;
        private System.Windows.Forms.Panel pnlParamMaxYear;
        private System.Windows.Forms.NumericUpDown nudMaxYear;
        private System.Windows.Forms.Panel pnlParamMinCount;
        private System.Windows.Forms.NumericUpDown nudMinListingCount;
        private System.Windows.Forms.Panel pnlParamLimit;
        private System.Windows.Forms.ComboBox cmbResultLimit;
        private System.Windows.Forms.Panel pnlConfigActions;
        private System.Windows.Forms.Label lblValidation;
        private System.Windows.Forms.Button btnExportCsv;
        private System.Windows.Forms.Button btnClearParameters;
        private System.Windows.Forms.Button btnRunReport;
        private System.Windows.Forms.Panel pnlReportSummary;
        private System.Windows.Forms.Label lblReportStatus;
        private System.Windows.Forms.Label lblResultCount;
        private System.Windows.Forms.Label lblGeneratedAt;
        private System.Windows.Forms.Label lblSummaryDetails;
        private System.Windows.Forms.Panel pnlChartCard;
        private System.Windows.Forms.Panel pnlChart;
        private System.Windows.Forms.Panel pnlResultsCard;
        private System.Windows.Forms.DataGridView dgvReportResults;
        private System.Windows.Forms.Panel pnlEmptyState;
        private System.Windows.Forms.Label lblEmptyMessage;
    }
}
