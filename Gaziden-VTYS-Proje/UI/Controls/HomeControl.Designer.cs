namespace Gaziden_VTYS_Proje.UI.Controls
{
    partial class HomeControl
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
                ClearListingCards();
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
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.tlpHeader = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTitleBlock = new System.Windows.Forms.Panel();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.flpSortAndCount = new System.Windows.Forms.FlowLayoutPanel();
            this.lblResultCount = new System.Windows.Forms.Label();
            this.lblSortLabel = new System.Windows.Forms.Label();
            this.cmbSort = new System.Windows.Forms.ComboBox();
            this.pnlFilters = new System.Windows.Forms.Panel();
            this.tlpFiltersLayout = new System.Windows.Forms.TableLayoutPanel();
            this.pnlFilterActions = new System.Windows.Forms.Panel();
            this.lblFilterError = new System.Windows.Forms.Label();
            this.btnClearFilters = new System.Windows.Forms.Button();
            this.btnFilter = new System.Windows.Forms.Button();
            this.flpFilterFields = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlBrandFilter = new System.Windows.Forms.Panel();
            this.cmbBrand = new System.Windows.Forms.ComboBox();
            this.lblBrandFilter = new System.Windows.Forms.Label();
            this.pnlModelFilter = new System.Windows.Forms.Panel();
            this.cmbModel = new System.Windows.Forms.ComboBox();
            this.lblModelFilter = new System.Windows.Forms.Label();
            this.pnlMinPriceFilter = new System.Windows.Forms.Panel();
            this.nudMinPrice = new System.Windows.Forms.NumericUpDown();
            this.lblMinPriceFilter = new System.Windows.Forms.Label();
            this.pnlMaxPriceFilter = new System.Windows.Forms.Panel();
            this.nudMaxPrice = new System.Windows.Forms.NumericUpDown();
            this.lblMaxPriceFilter = new System.Windows.Forms.Label();
            this.pnlMinYearFilter = new System.Windows.Forms.Panel();
            this.cmbMinYear = new System.Windows.Forms.ComboBox();
            this.lblMinYearFilter = new System.Windows.Forms.Label();
            this.pnlMaxYearFilter = new System.Windows.Forms.Panel();
            this.cmbMaxYear = new System.Windows.Forms.ComboBox();
            this.lblMaxYearFilter = new System.Windows.Forms.Label();
            this.pnlFuelFilter = new System.Windows.Forms.Panel();
            this.cmbFuelType = new System.Windows.Forms.ComboBox();
            this.lblFuelFilter = new System.Windows.Forms.Label();
            this.pnlTransmissionFilter = new System.Windows.Forms.Panel();
            this.cmbTransmission = new System.Windows.Forms.ComboBox();
            this.lblTransmissionFilter = new System.Windows.Forms.Label();
            this.pnlCityFilter = new System.Windows.Forms.Panel();
            this.cmbCity = new System.Windows.Forms.ComboBox();
            this.lblCityFilter = new System.Windows.Forms.Label();
            this.pnlListingsHost = new System.Windows.Forms.Panel();
            this.flpListings = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlEmptyState = new System.Windows.Forms.Panel();
            this.tlpEmptyCenter = new System.Windows.Forms.TableLayoutPanel();
            this.pnlEmptyCard = new System.Windows.Forms.Panel();
            this.btnEmptyClearFilters = new System.Windows.Forms.Button();
            this.lblEmptySubtitle = new System.Windows.Forms.Label();
            this.lblEmptyTitle = new System.Windows.Forms.Label();
            this.pnlTopBar.SuspendLayout();
            this.tlpHeader.SuspendLayout();
            this.pnlTitleBlock.SuspendLayout();
            this.flpSortAndCount.SuspendLayout();
            this.pnlFilters.SuspendLayout();
            this.tlpFiltersLayout.SuspendLayout();
            this.pnlFilterActions.SuspendLayout();
            this.flpFilterFields.SuspendLayout();
            this.pnlBrandFilter.SuspendLayout();
            this.pnlModelFilter.SuspendLayout();
            this.pnlMinPriceFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinPrice)).BeginInit();
            this.pnlMaxPriceFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaxPrice)).BeginInit();
            this.pnlMinYearFilter.SuspendLayout();
            this.pnlMaxYearFilter.SuspendLayout();
            this.pnlFuelFilter.SuspendLayout();
            this.pnlTransmissionFilter.SuspendLayout();
            this.pnlCityFilter.SuspendLayout();
            this.pnlListingsHost.SuspendLayout();
            this.pnlEmptyState.SuspendLayout();
            this.tlpEmptyCenter.SuspendLayout();
            this.pnlEmptyCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.Controls.Add(this.tlpHeader);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(20, 16);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.pnlTopBar.Size = new System.Drawing.Size(1120, 62);
            this.pnlTopBar.TabIndex = 0;
            // 
            // tlpHeader
            // 
            this.tlpHeader.ColumnCount = 2;
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeader.Controls.Add(this.pnlTitleBlock, 0, 0);
            this.tlpHeader.Controls.Add(this.flpSortAndCount, 1, 0);
            this.tlpHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpHeader.Location = new System.Drawing.Point(0, 0);
            this.tlpHeader.Margin = new System.Windows.Forms.Padding(0);
            this.tlpHeader.Name = "tlpHeader";
            this.tlpHeader.RowCount = 1;
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeader.Size = new System.Drawing.Size(1120, 52);
            this.tlpHeader.TabIndex = 0;
            // 
            // pnlTitleBlock
            // 
            this.pnlTitleBlock.AutoSize = true;
            this.pnlTitleBlock.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlTitleBlock.Controls.Add(this.lblDescription);
            this.pnlTitleBlock.Controls.Add(this.lblTitle);
            this.pnlTitleBlock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTitleBlock.Location = new System.Drawing.Point(0, 0);
            this.pnlTitleBlock.Margin = new System.Windows.Forms.Padding(0);
            this.pnlTitleBlock.MinimumSize = new System.Drawing.Size(210, 50);
            this.pnlTitleBlock.Name = "pnlTitleBlock";
            this.pnlTitleBlock.Size = new System.Drawing.Size(210, 52);
            this.pnlTitleBlock.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(148, 31);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Taşıt İlanları";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblDescription.Location = new System.Drawing.Point(2, 32);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(158, 17);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "Aradığınız aracı keşfedin.";
            // 
            // flpSortAndCount
            // 
            this.flpSortAndCount.Controls.Add(this.cmbSort);
            this.flpSortAndCount.Controls.Add(this.lblSortLabel);
            this.flpSortAndCount.Controls.Add(this.lblResultCount);
            this.flpSortAndCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpSortAndCount.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpSortAndCount.Location = new System.Drawing.Point(616, 0);
            this.flpSortAndCount.Margin = new System.Windows.Forms.Padding(0);
            this.flpSortAndCount.Name = "flpSortAndCount";
            this.flpSortAndCount.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.flpSortAndCount.Size = new System.Drawing.Size(504, 52);
            this.flpSortAndCount.TabIndex = 1;
            this.flpSortAndCount.WrapContents = false;
            // 
            // cmbSort
            // 
            this.cmbSort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSort.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbSort.FormattingEnabled = true;
            this.cmbSort.Location = new System.Drawing.Point(324, 15);
            this.cmbSort.Margin = new System.Windows.Forms.Padding(6, 3, 0, 0);
            this.cmbSort.Name = "cmbSort";
            this.cmbSort.Size = new System.Drawing.Size(180, 23);
            this.cmbSort.TabIndex = 0;
            this.cmbSort.SelectedIndexChanged += new System.EventHandler(this.CmbSort_SelectedIndexChanged);
            // 
            // lblSortLabel
            // 
            this.lblSortLabel.AutoSize = true;
            this.lblSortLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSortLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblSortLabel.Location = new System.Drawing.Point(263, 19);
            this.lblSortLabel.Margin = new System.Windows.Forms.Padding(12, 7, 0, 0);
            this.lblSortLabel.Name = "lblSortLabel";
            this.lblSortLabel.Size = new System.Drawing.Size(55, 15);
            this.lblSortLabel.TabIndex = 1;
            this.lblSortLabel.Text = "Sıralama:";
            // 
            // lblResultCount
            // 
            this.lblResultCount.AutoSize = true;
            this.lblResultCount.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblResultCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblResultCount.Location = new System.Drawing.Point(101, 19);
            this.lblResultCount.Margin = new System.Windows.Forms.Padding(0, 7, 6, 0);
            this.lblResultCount.Name = "lblResultCount";
            this.lblResultCount.Size = new System.Drawing.Size(150, 15);
            this.lblResultCount.TabIndex = 2;
            this.lblResultCount.Text = "16 ilan gösteriliyor (Toplam: 16)";
            // 
            // pnlFilters
            // 
            this.pnlFilters.AutoSize = true;
            this.pnlFilters.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlFilters.BackColor = System.Drawing.Color.White;
            this.pnlFilters.Controls.Add(this.tlpFiltersLayout);
            this.pnlFilters.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilters.Location = new System.Drawing.Point(20, 78);
            this.pnlFilters.Name = "pnlFilters";
            this.pnlFilters.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlFilters.Size = new System.Drawing.Size(1120, 126);
            this.pnlFilters.TabIndex = 1;
            this.pnlFilters.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlFilters_Paint);
            // 
            // tlpFiltersLayout
            // 
            this.tlpFiltersLayout.AutoSize = true;
            this.tlpFiltersLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpFiltersLayout.ColumnCount = 1;
            this.tlpFiltersLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFiltersLayout.Controls.Add(this.flpFilterFields, 0, 0);
            this.tlpFiltersLayout.Controls.Add(this.pnlFilterActions, 0, 1);
            this.tlpFiltersLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpFiltersLayout.Location = new System.Drawing.Point(16, 12);
            this.tlpFiltersLayout.Margin = new System.Windows.Forms.Padding(0);
            this.tlpFiltersLayout.Name = "tlpFiltersLayout";
            this.tlpFiltersLayout.RowCount = 2;
            this.tlpFiltersLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpFiltersLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpFiltersLayout.Size = new System.Drawing.Size(1088, 102);
            this.tlpFiltersLayout.TabIndex = 0;
            // 
            // flpFilterFields
            // 
            this.flpFilterFields.AutoSize = true;
            this.flpFilterFields.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpFilterFields.Controls.Add(this.pnlBrandFilter);
            this.flpFilterFields.Controls.Add(this.pnlModelFilter);
            this.flpFilterFields.Controls.Add(this.pnlMinPriceFilter);
            this.flpFilterFields.Controls.Add(this.pnlMaxPriceFilter);
            this.flpFilterFields.Controls.Add(this.pnlMinYearFilter);
            this.flpFilterFields.Controls.Add(this.pnlMaxYearFilter);
            this.flpFilterFields.Controls.Add(this.pnlFuelFilter);
            this.flpFilterFields.Controls.Add(this.pnlTransmissionFilter);
            this.flpFilterFields.Controls.Add(this.pnlCityFilter);
            this.flpFilterFields.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpFilterFields.Location = new System.Drawing.Point(16, 12);
            this.flpFilterFields.Name = "flpFilterFields";
            this.flpFilterFields.Size = new System.Drawing.Size(1088, 60);
            this.flpFilterFields.TabIndex = 0;
            // 
            // pnlBrandFilter
            // 
            this.pnlBrandFilter.Controls.Add(this.cmbBrand);
            this.pnlBrandFilter.Controls.Add(this.lblBrandFilter);
            this.pnlBrandFilter.Location = new System.Drawing.Point(0, 0);
            this.pnlBrandFilter.Margin = new System.Windows.Forms.Padding(0, 0, 10, 8);
            this.pnlBrandFilter.Name = "pnlBrandFilter";
            this.pnlBrandFilter.Size = new System.Drawing.Size(134, 48);
            this.pnlBrandFilter.TabIndex = 0;
            // 
            // lblBrandFilter
            // 
            this.lblBrandFilter.AutoSize = true;
            this.lblBrandFilter.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBrandFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblBrandFilter.Location = new System.Drawing.Point(0, 0);
            this.lblBrandFilter.Name = "lblBrandFilter";
            this.lblBrandFilter.Size = new System.Drawing.Size(39, 15);
            this.lblBrandFilter.TabIndex = 0;
            this.lblBrandFilter.Text = "Marka";
            // 
            // cmbBrand
            // 
            this.cmbBrand.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.cmbBrand.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBrand.FormattingEnabled = true;
            this.cmbBrand.Location = new System.Drawing.Point(0, 25);
            this.cmbBrand.Name = "cmbBrand";
            this.cmbBrand.Size = new System.Drawing.Size(134, 23);
            this.cmbBrand.TabIndex = 1;
            this.cmbBrand.SelectedIndexChanged += new System.EventHandler(this.CmbBrand_SelectedIndexChanged);
            // 
            // pnlModelFilter
            // 
            this.pnlModelFilter.Controls.Add(this.cmbModel);
            this.pnlModelFilter.Controls.Add(this.lblModelFilter);
            this.pnlModelFilter.Location = new System.Drawing.Point(144, 0);
            this.pnlModelFilter.Margin = new System.Windows.Forms.Padding(0, 0, 10, 8);
            this.pnlModelFilter.Name = "pnlModelFilter";
            this.pnlModelFilter.Size = new System.Drawing.Size(134, 48);
            this.pnlModelFilter.TabIndex = 1;
            // 
            // lblModelFilter
            // 
            this.lblModelFilter.AutoSize = true;
            this.lblModelFilter.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblModelFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblModelFilter.Location = new System.Drawing.Point(0, 0);
            this.lblModelFilter.Name = "lblModelFilter";
            this.lblModelFilter.Size = new System.Drawing.Size(40, 15);
            this.lblModelFilter.TabIndex = 0;
            this.lblModelFilter.Text = "Model";
            // 
            // cmbModel
            // 
            this.cmbModel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.cmbModel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbModel.FormattingEnabled = true;
            this.cmbModel.Location = new System.Drawing.Point(0, 25);
            this.cmbModel.Name = "cmbModel";
            this.cmbModel.Size = new System.Drawing.Size(134, 23);
            this.cmbModel.TabIndex = 1;
            // 
            // pnlMinPriceFilter
            // 
            this.pnlMinPriceFilter.Controls.Add(this.nudMinPrice);
            this.pnlMinPriceFilter.Controls.Add(this.lblMinPriceFilter);
            this.pnlMinPriceFilter.Location = new System.Drawing.Point(288, 0);
            this.pnlMinPriceFilter.Margin = new System.Windows.Forms.Padding(0, 0, 10, 8);
            this.pnlMinPriceFilter.Name = "pnlMinPriceFilter";
            this.pnlMinPriceFilter.Size = new System.Drawing.Size(128, 48);
            this.pnlMinPriceFilter.TabIndex = 2;
            // 
            // lblMinPriceFilter
            // 
            this.lblMinPriceFilter.AutoSize = true;
            this.lblMinPriceFilter.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMinPriceFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblMinPriceFilter.Location = new System.Drawing.Point(0, 0);
            this.lblMinPriceFilter.Name = "lblMinPriceFilter";
            this.lblMinPriceFilter.Size = new System.Drawing.Size(76, 15);
            this.lblMinPriceFilter.TabIndex = 0;
            this.lblMinPriceFilter.Text = "Min. Fiyat (TL)";
            // 
            // nudMinPrice
            // 
            this.nudMinPrice.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.nudMinPrice.Increment = new decimal(new int[] { 50000, 0, 0, 0 });
            this.nudMinPrice.Location = new System.Drawing.Point(0, 25);
            this.nudMinPrice.Maximum = new decimal(new int[] { 50000000, 0, 0, 0 });
            this.nudMinPrice.Name = "nudMinPrice";
            this.nudMinPrice.Size = new System.Drawing.Size(128, 23);
            this.nudMinPrice.TabIndex = 1;
            this.nudMinPrice.ThousandsSeparator = true;
            // 
            // pnlMaxPriceFilter
            // 
            this.pnlMaxPriceFilter.Controls.Add(this.nudMaxPrice);
            this.pnlMaxPriceFilter.Controls.Add(this.lblMaxPriceFilter);
            this.pnlMaxPriceFilter.Location = new System.Drawing.Point(426, 0);
            this.pnlMaxPriceFilter.Margin = new System.Windows.Forms.Padding(0, 0, 10, 8);
            this.pnlMaxPriceFilter.Name = "pnlMaxPriceFilter";
            this.pnlMaxPriceFilter.Size = new System.Drawing.Size(128, 48);
            this.pnlMaxPriceFilter.TabIndex = 3;
            // 
            // lblMaxPriceFilter
            // 
            this.lblMaxPriceFilter.AutoSize = true;
            this.lblMaxPriceFilter.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMaxPriceFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblMaxPriceFilter.Location = new System.Drawing.Point(0, 0);
            this.lblMaxPriceFilter.Name = "lblMaxPriceFilter";
            this.lblMaxPriceFilter.Size = new System.Drawing.Size(83, 15);
            this.lblMaxPriceFilter.TabIndex = 0;
            this.lblMaxPriceFilter.Text = "Maks. Fiyat (TL)";
            // 
            // nudMaxPrice
            // 
            this.nudMaxPrice.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.nudMaxPrice.Increment = new decimal(new int[] { 50000, 0, 0, 0 });
            this.nudMaxPrice.Location = new System.Drawing.Point(0, 25);
            this.nudMaxPrice.Maximum = new decimal(new int[] { 50000000, 0, 0, 0 });
            this.nudMaxPrice.Name = "nudMaxPrice";
            this.nudMaxPrice.Size = new System.Drawing.Size(128, 23);
            this.nudMaxPrice.TabIndex = 1;
            this.nudMaxPrice.ThousandsSeparator = true;
            // 
            // pnlMinYearFilter
            // 
            this.pnlMinYearFilter.Controls.Add(this.cmbMinYear);
            this.pnlMinYearFilter.Controls.Add(this.lblMinYearFilter);
            this.pnlMinYearFilter.Location = new System.Drawing.Point(564, 0);
            this.pnlMinYearFilter.Margin = new System.Windows.Forms.Padding(0, 0, 10, 8);
            this.pnlMinYearFilter.Name = "pnlMinYearFilter";
            this.pnlMinYearFilter.Size = new System.Drawing.Size(92, 48);
            this.pnlMinYearFilter.TabIndex = 4;
            // 
            // lblMinYearFilter
            // 
            this.lblMinYearFilter.AutoSize = true;
            this.lblMinYearFilter.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMinYearFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblMinYearFilter.Location = new System.Drawing.Point(0, 0);
            this.lblMinYearFilter.Name = "lblMinYearFilter";
            this.lblMinYearFilter.Size = new System.Drawing.Size(44, 15);
            this.lblMinYearFilter.TabIndex = 0;
            this.lblMinYearFilter.Text = "Min. Yıl";
            // 
            // cmbMinYear
            // 
            this.cmbMinYear.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.cmbMinYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMinYear.FormattingEnabled = true;
            this.cmbMinYear.Location = new System.Drawing.Point(0, 25);
            this.cmbMinYear.Name = "cmbMinYear";
            this.cmbMinYear.Size = new System.Drawing.Size(92, 23);
            this.cmbMinYear.TabIndex = 1;
            // 
            // pnlMaxYearFilter
            // 
            this.pnlMaxYearFilter.Controls.Add(this.cmbMaxYear);
            this.pnlMaxYearFilter.Controls.Add(this.lblMaxYearFilter);
            this.pnlMaxYearFilter.Location = new System.Drawing.Point(666, 0);
            this.pnlMaxYearFilter.Margin = new System.Windows.Forms.Padding(0, 0, 10, 8);
            this.pnlMaxYearFilter.Name = "pnlMaxYearFilter";
            this.pnlMaxYearFilter.Size = new System.Drawing.Size(92, 48);
            this.pnlMaxYearFilter.TabIndex = 5;
            // 
            // lblMaxYearFilter
            // 
            this.lblMaxYearFilter.AutoSize = true;
            this.lblMaxYearFilter.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMaxYearFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblMaxYearFilter.Location = new System.Drawing.Point(0, 0);
            this.lblMaxYearFilter.Name = "lblMaxYearFilter";
            this.lblMaxYearFilter.Size = new System.Drawing.Size(51, 15);
            this.lblMaxYearFilter.TabIndex = 0;
            this.lblMaxYearFilter.Text = "Maks. Yıl";
            // 
            // cmbMaxYear
            // 
            this.cmbMaxYear.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.cmbMaxYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMaxYear.FormattingEnabled = true;
            this.cmbMaxYear.Location = new System.Drawing.Point(0, 25);
            this.cmbMaxYear.Name = "cmbMaxYear";
            this.cmbMaxYear.Size = new System.Drawing.Size(92, 23);
            this.cmbMaxYear.TabIndex = 1;
            // 
            // pnlFuelFilter
            // 
            this.pnlFuelFilter.Controls.Add(this.cmbFuelType);
            this.pnlFuelFilter.Controls.Add(this.lblFuelFilter);
            this.pnlFuelFilter.Location = new System.Drawing.Point(768, 0);
            this.pnlFuelFilter.Margin = new System.Windows.Forms.Padding(0, 0, 10, 8);
            this.pnlFuelFilter.Name = "pnlFuelFilter";
            this.pnlFuelFilter.Size = new System.Drawing.Size(118, 48);
            this.pnlFuelFilter.TabIndex = 6;
            // 
            // lblFuelFilter
            // 
            this.lblFuelFilter.AutoSize = true;
            this.lblFuelFilter.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblFuelFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblFuelFilter.Location = new System.Drawing.Point(0, 0);
            this.lblFuelFilter.Name = "lblFuelFilter";
            this.lblFuelFilter.Size = new System.Drawing.Size(54, 15);
            this.lblFuelFilter.TabIndex = 0;
            this.lblFuelFilter.Text = "Yakıt Tipi";
            // 
            // cmbFuelType
            // 
            this.cmbFuelType.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.cmbFuelType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFuelType.FormattingEnabled = true;
            this.cmbFuelType.Location = new System.Drawing.Point(0, 25);
            this.cmbFuelType.Name = "cmbFuelType";
            this.cmbFuelType.Size = new System.Drawing.Size(118, 23);
            this.cmbFuelType.TabIndex = 1;
            // 
            // pnlTransmissionFilter
            // 
            this.pnlTransmissionFilter.Controls.Add(this.cmbTransmission);
            this.pnlTransmissionFilter.Controls.Add(this.lblTransmissionFilter);
            this.pnlTransmissionFilter.Location = new System.Drawing.Point(896, 0);
            this.pnlTransmissionFilter.Margin = new System.Windows.Forms.Padding(0, 0, 10, 8);
            this.pnlTransmissionFilter.Name = "pnlTransmissionFilter";
            this.pnlTransmissionFilter.Size = new System.Drawing.Size(124, 48);
            this.pnlTransmissionFilter.TabIndex = 7;
            // 
            // lblTransmissionFilter
            // 
            this.lblTransmissionFilter.AutoSize = true;
            this.lblTransmissionFilter.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTransmissionFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblTransmissionFilter.Location = new System.Drawing.Point(0, 0);
            this.lblTransmissionFilter.Name = "lblTransmissionFilter";
            this.lblTransmissionFilter.Size = new System.Drawing.Size(54, 15);
            this.lblTransmissionFilter.TabIndex = 0;
            this.lblTransmissionFilter.Text = "Vites Tipi";
            // 
            // cmbTransmission
            // 
            this.cmbTransmission.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.cmbTransmission.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTransmission.FormattingEnabled = true;
            this.cmbTransmission.Location = new System.Drawing.Point(0, 25);
            this.cmbTransmission.Name = "cmbTransmission";
            this.cmbTransmission.Size = new System.Drawing.Size(124, 23);
            this.cmbTransmission.TabIndex = 1;
            // 
            // pnlCityFilter
            // 
            this.pnlCityFilter.Controls.Add(this.cmbCity);
            this.pnlCityFilter.Controls.Add(this.lblCityFilter);
            this.pnlCityFilter.Location = new System.Drawing.Point(0, 56);
            this.pnlCityFilter.Margin = new System.Windows.Forms.Padding(0, 0, 10, 8);
            this.pnlCityFilter.Name = "pnlCityFilter";
            this.pnlCityFilter.Size = new System.Drawing.Size(124, 48);
            this.pnlCityFilter.TabIndex = 8;
            // 
            // lblCityFilter
            // 
            this.lblCityFilter.AutoSize = true;
            this.lblCityFilter.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCityFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblCityFilter.Location = new System.Drawing.Point(0, 0);
            this.lblCityFilter.Name = "lblCityFilter";
            this.lblCityFilter.Size = new System.Drawing.Size(33, 15);
            this.lblCityFilter.TabIndex = 0;
            this.lblCityFilter.Text = "Şehir";
            // 
            // cmbCity
            // 
            this.cmbCity.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.cmbCity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCity.FormattingEnabled = true;
            this.cmbCity.Location = new System.Drawing.Point(0, 25);
            this.cmbCity.Name = "cmbCity";
            this.cmbCity.Size = new System.Drawing.Size(124, 23);
            this.cmbCity.TabIndex = 1;
            // 
            // pnlFilterActions
            // 
            this.pnlFilterActions.Controls.Add(this.lblFilterError);
            this.pnlFilterActions.Controls.Add(this.btnClearFilters);
            this.pnlFilterActions.Controls.Add(this.btnFilter);
            this.pnlFilterActions.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilterActions.Location = new System.Drawing.Point(16, 72);
            this.pnlFilterActions.Name = "pnlFilterActions";
            this.pnlFilterActions.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.pnlFilterActions.Size = new System.Drawing.Size(1088, 38);
            this.pnlFilterActions.TabIndex = 1;
            // 
            // lblFilterError
            // 
            this.lblFilterError.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFilterError.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblFilterError.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblFilterError.Location = new System.Drawing.Point(0, 4);
            this.lblFilterError.Name = "lblFilterError";
            this.lblFilterError.Size = new System.Drawing.Size(816, 34);
            this.lblFilterError.TabIndex = 0;
            this.lblFilterError.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnClearFilters
            // 
            this.btnClearFilters.BackColor = System.Drawing.Color.White;
            this.btnClearFilters.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearFilters.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnClearFilters.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnClearFilters.FlatAppearance.BorderSize = 1;
            this.btnClearFilters.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.btnClearFilters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearFilters.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnClearFilters.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnClearFilters.Location = new System.Drawing.Point(816, 4);
            this.btnClearFilters.Name = "btnClearFilters";
            this.btnClearFilters.Size = new System.Drawing.Size(142, 34);
            this.btnClearFilters.TabIndex = 1;
            this.btnClearFilters.Text = "Filtreleri Temizle";
            this.btnClearFilters.UseVisualStyleBackColor = false;
            this.btnClearFilters.Click += new System.EventHandler(this.BtnClearFilters_Click);
            // 
            // btnFilter
            // 
            this.btnFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(0)))));
            this.btnFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFilter.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnFilter.FlatAppearance.BorderSize = 0;
            this.btnFilter.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(184)))), ((int)(((byte)(0)))));
            this.btnFilter.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(202)))), ((int)(((byte)(0)))));
            this.btnFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnFilter.Location = new System.Drawing.Point(968, 4);
            this.btnFilter.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(120, 34);
            this.btnFilter.TabIndex = 2;
            this.btnFilter.Text = "Filtrele";
            this.btnFilter.UseVisualStyleBackColor = false;
            this.btnFilter.Click += new System.EventHandler(this.BtnFilter_Click);
            // 
            // pnlListingsHost
            // 
            this.pnlListingsHost.Controls.Add(this.flpListings);
            this.pnlListingsHost.Controls.Add(this.pnlEmptyState);
            this.pnlListingsHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlListingsHost.Location = new System.Drawing.Point(20, 204);
            this.pnlListingsHost.Name = "pnlListingsHost";
            this.pnlListingsHost.Padding = new System.Windows.Forms.Padding(0, 14, 0, 0);
            this.pnlListingsHost.Size = new System.Drawing.Size(1120, 560);
            this.pnlListingsHost.TabIndex = 2;
            // 
            // flpListings
            // 
            this.flpListings.AutoScroll = true;
            this.flpListings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.flpListings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpListings.Location = new System.Drawing.Point(0, 14);
            this.flpListings.Name = "flpListings";
            this.flpListings.Padding = new System.Windows.Forms.Padding(0, 2, 0, 16);
            this.flpListings.Size = new System.Drawing.Size(1120, 546);
            this.flpListings.TabIndex = 0;
            // 
            // pnlEmptyState
            // 
            this.pnlEmptyState.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlEmptyState.Controls.Add(this.tlpEmptyCenter);
            this.pnlEmptyState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEmptyState.Location = new System.Drawing.Point(0, 14);
            this.pnlEmptyState.Name = "pnlEmptyState";
            this.pnlEmptyState.Size = new System.Drawing.Size(1120, 546);
            this.pnlEmptyState.TabIndex = 1;
            this.pnlEmptyState.Visible = false;
            // 
            // tlpEmptyCenter
            // 
            this.tlpEmptyCenter.ColumnCount = 3;
            this.tlpEmptyCenter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpEmptyCenter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 420F));
            this.tlpEmptyCenter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpEmptyCenter.Controls.Add(this.pnlEmptyCard, 1, 1);
            this.tlpEmptyCenter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpEmptyCenter.Location = new System.Drawing.Point(0, 0);
            this.tlpEmptyCenter.Name = "tlpEmptyCenter";
            this.tlpEmptyCenter.RowCount = 3;
            this.tlpEmptyCenter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpEmptyCenter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.tlpEmptyCenter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlpEmptyCenter.Size = new System.Drawing.Size(1120, 546);
            this.tlpEmptyCenter.TabIndex = 0;
            // 
            // pnlEmptyCard
            // 
            this.pnlEmptyCard.BackColor = System.Drawing.Color.White;
            this.pnlEmptyCard.Controls.Add(this.btnEmptyClearFilters);
            this.pnlEmptyCard.Controls.Add(this.lblEmptySubtitle);
            this.pnlEmptyCard.Controls.Add(this.lblEmptyTitle);
            this.pnlEmptyCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEmptyCard.Location = new System.Drawing.Point(350, 165);
            this.pnlEmptyCard.Margin = new System.Windows.Forms.Padding(0);
            this.pnlEmptyCard.Name = "pnlEmptyCard";
            this.pnlEmptyCard.Padding = new System.Windows.Forms.Padding(24);
            this.pnlEmptyCard.Size = new System.Drawing.Size(420, 180);
            this.pnlEmptyCard.TabIndex = 0;
            this.pnlEmptyCard.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlEmptyCard_Paint);
            // 
            // lblEmptyTitle
            // 
            this.lblEmptyTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEmptyTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblEmptyTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblEmptyTitle.Location = new System.Drawing.Point(24, 24);
            this.lblEmptyTitle.Name = "lblEmptyTitle";
            this.lblEmptyTitle.Size = new System.Drawing.Size(372, 28);
            this.lblEmptyTitle.TabIndex = 0;
            this.lblEmptyTitle.Text = "Aramanıza uygun ilan bulunamadı.";
            this.lblEmptyTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblEmptySubtitle
            // 
            this.lblEmptySubtitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEmptySubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblEmptySubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblEmptySubtitle.Location = new System.Drawing.Point(24, 52);
            this.lblEmptySubtitle.Name = "lblEmptySubtitle";
            this.lblEmptySubtitle.Padding = new System.Windows.Forms.Padding(0, 6, 0, 12);
            this.lblEmptySubtitle.Size = new System.Drawing.Size(372, 54);
            this.lblEmptySubtitle.TabIndex = 1;
            this.lblEmptySubtitle.Text = "Farklı anahtar kelimeler deneyebilir veya filtreleri temizleyebilirsiniz.";
            this.lblEmptySubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnEmptyClearFilters
            // 
            this.btnEmptyClearFilters.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(0)))));
            this.btnEmptyClearFilters.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEmptyClearFilters.FlatAppearance.BorderSize = 0;
            this.btnEmptyClearFilters.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(184)))), ((int)(((byte)(0)))));
            this.btnEmptyClearFilters.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(202)))), ((int)(((byte)(0)))));
            this.btnEmptyClearFilters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEmptyClearFilters.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnEmptyClearFilters.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnEmptyClearFilters.Location = new System.Drawing.Point(130, 114);
            this.btnEmptyClearFilters.Name = "btnEmptyClearFilters";
            this.btnEmptyClearFilters.Size = new System.Drawing.Size(160, 38);
            this.btnEmptyClearFilters.TabIndex = 2;
            this.btnEmptyClearFilters.Text = "Filtreleri Temizle";
            this.btnEmptyClearFilters.UseVisualStyleBackColor = false;
            this.btnEmptyClearFilters.Click += new System.EventHandler(this.BtnEmptyClearFilters_Click);
            // 
            // HomeControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.Controls.Add(this.pnlListingsHost);
            this.Controls.Add(this.pnlFilters);
            this.Controls.Add(this.pnlTopBar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Name = "HomeControl";
            this.Padding = new System.Windows.Forms.Padding(20, 16, 20, 0);
            this.Size = new System.Drawing.Size(1160, 780);
            this.pnlTopBar.ResumeLayout(false);
            this.tlpHeader.ResumeLayout(false);
            this.pnlTitleBlock.ResumeLayout(false);
            this.pnlTitleBlock.PerformLayout();
            this.flpSortAndCount.ResumeLayout(false);
            this.flpSortAndCount.PerformLayout();
            this.pnlFilters.ResumeLayout(false);
            this.pnlFilters.PerformLayout();
            this.tlpFiltersLayout.ResumeLayout(false);
            this.tlpFiltersLayout.PerformLayout();
            this.pnlFilterActions.ResumeLayout(false);
            this.flpFilterFields.ResumeLayout(false);
            this.pnlBrandFilter.ResumeLayout(false);
            this.pnlBrandFilter.PerformLayout();
            this.pnlModelFilter.ResumeLayout(false);
            this.pnlModelFilter.PerformLayout();
            this.pnlMinPriceFilter.ResumeLayout(false);
            this.pnlMinPriceFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinPrice)).EndInit();
            this.pnlMaxPriceFilter.ResumeLayout(false);
            this.pnlMaxPriceFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaxPrice)).EndInit();
            this.pnlMinYearFilter.ResumeLayout(false);
            this.pnlMinYearFilter.PerformLayout();
            this.pnlMaxYearFilter.ResumeLayout(false);
            this.pnlMaxYearFilter.PerformLayout();
            this.pnlFuelFilter.ResumeLayout(false);
            this.pnlFuelFilter.PerformLayout();
            this.pnlTransmissionFilter.ResumeLayout(false);
            this.pnlTransmissionFilter.PerformLayout();
            this.pnlCityFilter.ResumeLayout(false);
            this.pnlCityFilter.PerformLayout();
            this.pnlListingsHost.ResumeLayout(false);
            this.pnlEmptyState.ResumeLayout(false);
            this.tlpEmptyCenter.ResumeLayout(false);
            this.pnlEmptyCard.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.TableLayoutPanel tlpHeader;
        private System.Windows.Forms.Panel pnlTitleBlock;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.FlowLayoutPanel flpSortAndCount;
        private System.Windows.Forms.Label lblResultCount;
        private System.Windows.Forms.Label lblSortLabel;
        private System.Windows.Forms.ComboBox cmbSort;
        private System.Windows.Forms.Panel pnlFilters;
        private System.Windows.Forms.TableLayoutPanel tlpFiltersLayout;
        private System.Windows.Forms.FlowLayoutPanel flpFilterFields;
        private System.Windows.Forms.Panel pnlBrandFilter;
        private System.Windows.Forms.Label lblBrandFilter;
        private System.Windows.Forms.ComboBox cmbBrand;
        private System.Windows.Forms.Panel pnlModelFilter;
        private System.Windows.Forms.Label lblModelFilter;
        private System.Windows.Forms.ComboBox cmbModel;
        private System.Windows.Forms.Panel pnlMinPriceFilter;
        private System.Windows.Forms.Label lblMinPriceFilter;
        private System.Windows.Forms.NumericUpDown nudMinPrice;
        private System.Windows.Forms.Panel pnlMaxPriceFilter;
        private System.Windows.Forms.Label lblMaxPriceFilter;
        private System.Windows.Forms.NumericUpDown nudMaxPrice;
        private System.Windows.Forms.Panel pnlMinYearFilter;
        private System.Windows.Forms.Label lblMinYearFilter;
        private System.Windows.Forms.ComboBox cmbMinYear;
        private System.Windows.Forms.Panel pnlMaxYearFilter;
        private System.Windows.Forms.Label lblMaxYearFilter;
        private System.Windows.Forms.ComboBox cmbMaxYear;
        private System.Windows.Forms.Panel pnlFuelFilter;
        private System.Windows.Forms.Label lblFuelFilter;
        private System.Windows.Forms.ComboBox cmbFuelType;
        private System.Windows.Forms.Panel pnlTransmissionFilter;
        private System.Windows.Forms.Label lblTransmissionFilter;
        private System.Windows.Forms.ComboBox cmbTransmission;
        private System.Windows.Forms.Panel pnlCityFilter;
        private System.Windows.Forms.Label lblCityFilter;
        private System.Windows.Forms.ComboBox cmbCity;
        private System.Windows.Forms.Panel pnlFilterActions;
        private System.Windows.Forms.Label lblFilterError;
        private System.Windows.Forms.Button btnClearFilters;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Panel pnlListingsHost;
        private System.Windows.Forms.FlowLayoutPanel flpListings;
        private System.Windows.Forms.Panel pnlEmptyState;
        private System.Windows.Forms.TableLayoutPanel tlpEmptyCenter;
        private System.Windows.Forms.Panel pnlEmptyCard;
        private System.Windows.Forms.Label lblEmptyTitle;
        private System.Windows.Forms.Label lblEmptySubtitle;
        private System.Windows.Forms.Button btnEmptyClearFilters;
    }
}
