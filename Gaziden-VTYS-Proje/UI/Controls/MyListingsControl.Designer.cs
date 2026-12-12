namespace Gaziden_VTYS_Proje.UI.Controls
{
    partial class MyListingsControl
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
                DisposeRowThumbnails();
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.tlpHeader = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTitleBlock = new System.Windows.Forms.Panel();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnCreateListing = new System.Windows.Forms.Button();
            this.pnlStatistics = new System.Windows.Forms.Panel();
            this.tlpStats = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTotalListings = new System.Windows.Forms.Panel();
            this.lblTotalCount = new System.Windows.Forms.Label();
            this.lblTotalTitle = new System.Windows.Forms.Label();
            this.pnlActiveListings = new System.Windows.Forms.Panel();
            this.lblActiveCount = new System.Windows.Forms.Label();
            this.lblActiveTitle = new System.Windows.Forms.Label();
            this.pnlInactiveListings = new System.Windows.Forms.Panel();
            this.lblInactiveCount = new System.Windows.Forms.Label();
            this.lblInactiveTitle = new System.Windows.Forms.Label();
            this.pnlSoldListings = new System.Windows.Forms.Panel();
            this.lblSoldCount = new System.Windows.Forms.Label();
            this.lblSoldTitle = new System.Windows.Forms.Label();
            this.pnlStatusTabs = new System.Windows.Forms.Panel();
            this.flpTabs = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAll = new System.Windows.Forms.Button();
            this.btnActive = new System.Windows.Forms.Button();
            this.btnInactive = new System.Windows.Forms.Button();
            this.btnSold = new System.Windows.Forms.Button();
            this.pnlFilterBar = new System.Windows.Forms.Panel();
            this.flpSearchLeft = new System.Windows.Forms.FlowLayoutPanel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnClearFilters = new System.Windows.Forms.Button();
            this.flpSortRight = new System.Windows.Forms.FlowLayoutPanel();
            this.cmbSort = new System.Windows.Forms.ComboBox();
            this.lblSortCaption = new System.Windows.Forms.Label();
            this.lblResultCount = new System.Windows.Forms.Label();
            this.pnlTableHost = new System.Windows.Forms.Panel();
            this.dgvMyListings = new System.Windows.Forms.DataGridView();
            this.colImage = new System.Windows.Forms.DataGridViewImageColumn();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colInfo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActions = new System.Windows.Forms.DataGridViewButtonColumn();
            this.pnlEmptyState = new System.Windows.Forms.Panel();
            this.tlpEmptyCenter = new System.Windows.Forms.TableLayoutPanel();
            this.pnlEmptyCard = new System.Windows.Forms.Panel();
            this.flpEmptyActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnEmptyCreateListing = new System.Windows.Forms.Button();
            this.btnEmptyClearFilters = new System.Windows.Forms.Button();
            this.lblEmptySubtitle = new System.Windows.Forms.Label();
            this.lblEmptyTitle = new System.Windows.Forms.Label();
            this.cmsListingActions = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.miView = new System.Windows.Forms.ToolStripMenuItem();
            this.miEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.tssActions1 = new System.Windows.Forms.ToolStripSeparator();
            this.miDeactivate = new System.Windows.Forms.ToolStripMenuItem();
            this.miReactivate = new System.Windows.Forms.ToolStripMenuItem();
            this.miMarkAsSold = new System.Windows.Forms.ToolStripMenuItem();
            this.tssActions2 = new System.Windows.Forms.ToolStripSeparator();
            this.miDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlHeader.SuspendLayout();
            this.tlpHeader.SuspendLayout();
            this.pnlTitleBlock.SuspendLayout();
            this.pnlStatistics.SuspendLayout();
            this.tlpStats.SuspendLayout();
            this.pnlTotalListings.SuspendLayout();
            this.pnlActiveListings.SuspendLayout();
            this.pnlInactiveListings.SuspendLayout();
            this.pnlSoldListings.SuspendLayout();
            this.pnlStatusTabs.SuspendLayout();
            this.flpTabs.SuspendLayout();
            this.pnlFilterBar.SuspendLayout();
            this.flpSearchLeft.SuspendLayout();
            this.flpSortRight.SuspendLayout();
            this.pnlTableHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyListings)).BeginInit();
            this.pnlEmptyState.SuspendLayout();
            this.tlpEmptyCenter.SuspendLayout();
            this.pnlEmptyCard.SuspendLayout();
            this.flpEmptyActions.SuspendLayout();
            this.cmsListingActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.tlpHeader);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(20, 16);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlHeader.Size = new System.Drawing.Size(1120, 66);
            this.pnlHeader.TabIndex = 0;
            // 
            // tlpHeader
            // 
            this.tlpHeader.ColumnCount = 2;
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 184F));
            this.tlpHeader.Controls.Add(this.pnlTitleBlock, 0, 0);
            this.tlpHeader.Controls.Add(this.btnCreateListing, 1, 0);
            this.tlpHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpHeader.Location = new System.Drawing.Point(0, 0);
            this.tlpHeader.Margin = new System.Windows.Forms.Padding(0);
            this.tlpHeader.Name = "tlpHeader";
            this.tlpHeader.RowCount = 1;
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeader.Size = new System.Drawing.Size(1120, 54);
            this.tlpHeader.TabIndex = 0;
            // 
            // pnlTitleBlock
            // 
            this.pnlTitleBlock.Controls.Add(this.lblDescription);
            this.pnlTitleBlock.Controls.Add(this.lblTitle);
            this.pnlTitleBlock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTitleBlock.Location = new System.Drawing.Point(0, 0);
            this.pnlTitleBlock.Margin = new System.Windows.Forms.Padding(0);
            this.pnlTitleBlock.Name = "pnlTitleBlock";
            this.pnlTitleBlock.Size = new System.Drawing.Size(936, 54);
            this.pnlTitleBlock.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(102, 31);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "İlanlarım";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblDescription.Location = new System.Drawing.Point(2, 32);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(270, 17);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "Yayımladığınız ilanları görüntüleyin ve yönetin.";
            // 
            // btnCreateListing
            // 
            this.btnCreateListing.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCreateListing.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(0)))));
            this.btnCreateListing.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreateListing.FlatAppearance.BorderSize = 0;
            this.btnCreateListing.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateListing.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCreateListing.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnCreateListing.Location = new System.Drawing.Point(942, 6);
            this.btnCreateListing.Margin = new System.Windows.Forms.Padding(6, 6, 0, 0);
            this.btnCreateListing.Name = "btnCreateListing";
            this.btnCreateListing.Size = new System.Drawing.Size(178, 40);
            this.btnCreateListing.TabIndex = 1;
            this.btnCreateListing.Text = "+ Yeni İlan Oluştur";
            this.btnCreateListing.UseVisualStyleBackColor = false;
            this.btnCreateListing.Click += new System.EventHandler(this.BtnCreateListing_Click);
            // 
            // pnlStatistics
            // 
            this.pnlStatistics.Controls.Add(this.tlpStats);
            this.pnlStatistics.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStatistics.Location = new System.Drawing.Point(20, 82);
            this.pnlStatistics.Name = "pnlStatistics";
            this.pnlStatistics.Padding = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.pnlStatistics.Size = new System.Drawing.Size(1120, 102);
            this.pnlStatistics.TabIndex = 1;
            // 
            // tlpStats
            // 
            this.tlpStats.ColumnCount = 4;
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpStats.Controls.Add(this.pnlTotalListings, 0, 0);
            this.tlpStats.Controls.Add(this.pnlActiveListings, 1, 0);
            this.tlpStats.Controls.Add(this.pnlInactiveListings, 2, 0);
            this.tlpStats.Controls.Add(this.pnlSoldListings, 3, 0);
            this.tlpStats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpStats.Location = new System.Drawing.Point(0, 0);
            this.tlpStats.Margin = new System.Windows.Forms.Padding(0);
            this.tlpStats.Name = "tlpStats";
            this.tlpStats.RowCount = 1;
            this.tlpStats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpStats.Size = new System.Drawing.Size(1120, 88);
            this.tlpStats.TabIndex = 0;
            // 
            // pnlTotalListings
            // 
            this.pnlTotalListings.BackColor = System.Drawing.Color.White;
            this.pnlTotalListings.Controls.Add(this.lblTotalCount);
            this.pnlTotalListings.Controls.Add(this.lblTotalTitle);
            this.pnlTotalListings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTotalListings.Location = new System.Drawing.Point(0, 0);
            this.pnlTotalListings.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlTotalListings.Name = "pnlTotalListings";
            this.pnlTotalListings.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlTotalListings.Size = new System.Drawing.Size(268, 88);
            this.pnlTotalListings.TabIndex = 0;
            this.pnlTotalListings.Tag = "total";
            this.pnlTotalListings.Paint += new System.Windows.Forms.PaintEventHandler(this.StatCard_Paint);
            // 
            // lblTotalTitle
            // 
            this.lblTotalTitle.AutoSize = true;
            this.lblTotalTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTotalTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblTotalTitle.Location = new System.Drawing.Point(16, 12);
            this.lblTotalTitle.Name = "lblTotalTitle";
            this.lblTotalTitle.Size = new System.Drawing.Size(72, 15);
            this.lblTotalTitle.TabIndex = 0;
            this.lblTotalTitle.Text = "Toplam İlan";
            // 
            // lblTotalCount
            // 
            this.lblTotalCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalCount.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTotalCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblTotalCount.Location = new System.Drawing.Point(16, 27);
            this.lblTotalCount.Name = "lblTotalCount";
            this.lblTotalCount.Size = new System.Drawing.Size(236, 49);
            this.lblTotalCount.TabIndex = 1;
            this.lblTotalCount.Text = "0";
            this.lblTotalCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlActiveListings
            // 
            this.pnlActiveListings.BackColor = System.Drawing.Color.White;
            this.pnlActiveListings.Controls.Add(this.lblActiveCount);
            this.pnlActiveListings.Controls.Add(this.lblActiveTitle);
            this.pnlActiveListings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlActiveListings.Location = new System.Drawing.Point(280, 0);
            this.pnlActiveListings.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlActiveListings.Name = "pnlActiveListings";
            this.pnlActiveListings.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlActiveListings.Size = new System.Drawing.Size(268, 88);
            this.pnlActiveListings.TabIndex = 1;
            this.pnlActiveListings.Tag = "active";
            this.pnlActiveListings.Paint += new System.Windows.Forms.PaintEventHandler(this.StatCard_Paint);
            // 
            // lblActiveTitle
            // 
            this.lblActiveTitle.AutoSize = true;
            this.lblActiveTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblActiveTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblActiveTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblActiveTitle.Location = new System.Drawing.Point(16, 12);
            this.lblActiveTitle.Name = "lblActiveTitle";
            this.lblActiveTitle.Size = new System.Drawing.Size(60, 15);
            this.lblActiveTitle.TabIndex = 0;
            this.lblActiveTitle.Text = "Aktif İlan";
            // 
            // lblActiveCount
            // 
            this.lblActiveCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblActiveCount.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblActiveCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.lblActiveCount.Location = new System.Drawing.Point(16, 27);
            this.lblActiveCount.Name = "lblActiveCount";
            this.lblActiveCount.Size = new System.Drawing.Size(236, 49);
            this.lblActiveCount.TabIndex = 1;
            this.lblActiveCount.Text = "0";
            this.lblActiveCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlInactiveListings
            // 
            this.pnlInactiveListings.BackColor = System.Drawing.Color.White;
            this.pnlInactiveListings.Controls.Add(this.lblInactiveCount);
            this.pnlInactiveListings.Controls.Add(this.lblInactiveTitle);
            this.pnlInactiveListings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlInactiveListings.Location = new System.Drawing.Point(560, 0);
            this.pnlInactiveListings.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlInactiveListings.Name = "pnlInactiveListings";
            this.pnlInactiveListings.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlInactiveListings.Size = new System.Drawing.Size(268, 88);
            this.pnlInactiveListings.TabIndex = 2;
            this.pnlInactiveListings.Tag = "inactive";
            this.pnlInactiveListings.Paint += new System.Windows.Forms.PaintEventHandler(this.StatCard_Paint);
            // 
            // lblInactiveTitle
            // 
            this.lblInactiveTitle.AutoSize = true;
            this.lblInactiveTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblInactiveTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblInactiveTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblInactiveTitle.Location = new System.Drawing.Point(16, 12);
            this.lblInactiveTitle.Name = "lblInactiveTitle";
            this.lblInactiveTitle.Size = new System.Drawing.Size(58, 15);
            this.lblInactiveTitle.TabIndex = 0;
            this.lblInactiveTitle.Text = "Pasif İlan";
            // 
            // lblInactiveCount
            // 
            this.lblInactiveCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInactiveCount.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblInactiveCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblInactiveCount.Location = new System.Drawing.Point(16, 27);
            this.lblInactiveCount.Name = "lblInactiveCount";
            this.lblInactiveCount.Size = new System.Drawing.Size(236, 49);
            this.lblInactiveCount.TabIndex = 1;
            this.lblInactiveCount.Text = "0";
            this.lblInactiveCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlSoldListings
            // 
            this.pnlSoldListings.BackColor = System.Drawing.Color.White;
            this.pnlSoldListings.Controls.Add(this.lblSoldCount);
            this.pnlSoldListings.Controls.Add(this.lblSoldTitle);
            this.pnlSoldListings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSoldListings.Location = new System.Drawing.Point(840, 0);
            this.pnlSoldListings.Margin = new System.Windows.Forms.Padding(0);
            this.pnlSoldListings.Name = "pnlSoldListings";
            this.pnlSoldListings.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlSoldListings.Size = new System.Drawing.Size(280, 88);
            this.pnlSoldListings.TabIndex = 3;
            this.pnlSoldListings.Tag = "sold";
            this.pnlSoldListings.Paint += new System.Windows.Forms.PaintEventHandler(this.StatCard_Paint);
            // 
            // lblSoldTitle
            // 
            this.lblSoldTitle.AutoSize = true;
            this.lblSoldTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSoldTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblSoldTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblSoldTitle.Location = new System.Drawing.Point(16, 12);
            this.lblSoldTitle.Name = "lblSoldTitle";
            this.lblSoldTitle.Size = new System.Drawing.Size(76, 15);
            this.lblSoldTitle.TabIndex = 0;
            this.lblSoldTitle.Text = "Satılan Araç";
            // 
            // lblSoldCount
            // 
            this.lblSoldCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSoldCount.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblSoldCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblSoldCount.Location = new System.Drawing.Point(16, 27);
            this.lblSoldCount.Name = "lblSoldCount";
            this.lblSoldCount.Size = new System.Drawing.Size(248, 49);
            this.lblSoldCount.TabIndex = 1;
            this.lblSoldCount.Text = "0";
            this.lblSoldCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlStatusTabs
            // 
            this.pnlStatusTabs.Controls.Add(this.flpTabs);
            this.pnlStatusTabs.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStatusTabs.Location = new System.Drawing.Point(20, 184);
            this.pnlStatusTabs.Name = "pnlStatusTabs";
            this.pnlStatusTabs.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.pnlStatusTabs.Size = new System.Drawing.Size(1120, 48);
            this.pnlStatusTabs.TabIndex = 2;
            // 
            // flpTabs
            // 
            this.flpTabs.Controls.Add(this.btnAll);
            this.flpTabs.Controls.Add(this.btnActive);
            this.flpTabs.Controls.Add(this.btnInactive);
            this.flpTabs.Controls.Add(this.btnSold);
            this.flpTabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpTabs.Location = new System.Drawing.Point(0, 0);
            this.flpTabs.Name = "flpTabs";
            this.flpTabs.Size = new System.Drawing.Size(1120, 38);
            this.flpTabs.TabIndex = 0;
            this.flpTabs.WrapContents = false;
            // 
            // btnAll
            // 
            this.btnAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAll.FlatAppearance.BorderSize = 1;
            this.btnAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAll.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold);
            this.btnAll.Location = new System.Drawing.Point(0, 0);
            this.btnAll.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnAll.Name = "btnAll";
            this.btnAll.Size = new System.Drawing.Size(142, 36);
            this.btnAll.TabIndex = 0;
            this.btnAll.Text = "Tüm İlanlar (0)";
            this.btnAll.UseVisualStyleBackColor = false;
            this.btnAll.Click += new System.EventHandler(this.StatusTab_Click);
            // 
            // btnActive
            // 
            this.btnActive.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActive.FlatAppearance.BorderSize = 1;
            this.btnActive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActive.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.btnActive.Location = new System.Drawing.Point(150, 0);
            this.btnActive.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnActive.Name = "btnActive";
            this.btnActive.Size = new System.Drawing.Size(116, 36);
            this.btnActive.TabIndex = 1;
            this.btnActive.Text = "Aktif (0)";
            this.btnActive.UseVisualStyleBackColor = false;
            this.btnActive.Click += new System.EventHandler(this.StatusTab_Click);
            // 
            // btnInactive
            // 
            this.btnInactive.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInactive.FlatAppearance.BorderSize = 1;
            this.btnInactive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInactive.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.btnInactive.Location = new System.Drawing.Point(274, 0);
            this.btnInactive.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnInactive.Name = "btnInactive";
            this.btnInactive.Size = new System.Drawing.Size(116, 36);
            this.btnInactive.TabIndex = 2;
            this.btnInactive.Text = "Pasif (0)";
            this.btnInactive.UseVisualStyleBackColor = false;
            this.btnInactive.Click += new System.EventHandler(this.StatusTab_Click);
            // 
            // btnSold
            // 
            this.btnSold.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSold.FlatAppearance.BorderSize = 1;
            this.btnSold.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSold.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.btnSold.Location = new System.Drawing.Point(398, 0);
            this.btnSold.Margin = new System.Windows.Forms.Padding(0);
            this.btnSold.Name = "btnSold";
            this.btnSold.Size = new System.Drawing.Size(124, 36);
            this.btnSold.TabIndex = 3;
            this.btnSold.Text = "Satıldı (0)";
            this.btnSold.UseVisualStyleBackColor = false;
            this.btnSold.Click += new System.EventHandler(this.StatusTab_Click);
            // 
            // pnlFilterBar
            // 
            this.pnlFilterBar.BackColor = System.Drawing.Color.White;
            this.pnlFilterBar.Controls.Add(this.flpSearchLeft);
            this.pnlFilterBar.Controls.Add(this.flpSortRight);
            this.pnlFilterBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilterBar.Location = new System.Drawing.Point(20, 232);
            this.pnlFilterBar.Name = "pnlFilterBar";
            this.pnlFilterBar.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this.pnlFilterBar.Size = new System.Drawing.Size(1120, 56);
            this.pnlFilterBar.TabIndex = 3;
            this.pnlFilterBar.Paint += new System.Windows.Forms.PaintEventHandler(this.CardBorder_Paint);
            // 
            // flpSearchLeft
            // 
            this.flpSearchLeft.Controls.Add(this.txtSearch);
            this.flpSearchLeft.Controls.Add(this.btnSearch);
            this.flpSearchLeft.Controls.Add(this.btnClearFilters);
            this.flpSearchLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpSearchLeft.Location = new System.Drawing.Point(14, 10);
            this.flpSearchLeft.Name = "flpSearchLeft";
            this.flpSearchLeft.Size = new System.Drawing.Size(630, 36);
            this.flpSearchLeft.TabIndex = 0;
            this.flpSearchLeft.WrapContents = false;
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSearch.Location = new System.Drawing.Point(0, 5);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(0, 5, 8, 0);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(240, 24);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtSearch_KeyDown);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(248, 2);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(0, 2, 8, 0);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(76, 30);
            this.btnSearch.TabIndex = 1;
            this.btnSearch.Text = "Ara";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.BtnSearch_Click);
            // 
            // btnClearFilters
            // 
            this.btnClearFilters.BackColor = System.Drawing.Color.White;
            this.btnClearFilters.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearFilters.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnClearFilters.FlatAppearance.BorderSize = 1;
            this.btnClearFilters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearFilters.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.btnClearFilters.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnClearFilters.Location = new System.Drawing.Point(332, 2);
            this.btnClearFilters.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.btnClearFilters.Name = "btnClearFilters";
            this.btnClearFilters.Size = new System.Drawing.Size(116, 30);
            this.btnClearFilters.TabIndex = 2;
            this.btnClearFilters.Text = "Filtreleri Temizle";
            this.btnClearFilters.UseVisualStyleBackColor = false;
            this.btnClearFilters.Click += new System.EventHandler(this.BtnClearFilters_Click);
            // 
            // flpSortRight
            // 
            this.flpSortRight.AutoSize = true;
            this.flpSortRight.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpSortRight.Controls.Add(this.cmbSort);
            this.flpSortRight.Controls.Add(this.lblSortCaption);
            this.flpSortRight.Controls.Add(this.lblResultCount);
            this.flpSortRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpSortRight.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpSortRight.Location = new System.Drawing.Point(644, 10);
            this.flpSortRight.Name = "flpSortRight";
            this.flpSortRight.Size = new System.Drawing.Size(462, 36);
            this.flpSortRight.TabIndex = 1;
            this.flpSortRight.WrapContents = false;
            // 
            // cmbSort
            // 
            this.cmbSort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSort.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbSort.FormattingEnabled = true;
            this.cmbSort.Location = new System.Drawing.Point(292, 6);
            this.cmbSort.Margin = new System.Windows.Forms.Padding(6, 6, 0, 0);
            this.cmbSort.Name = "cmbSort";
            this.cmbSort.Size = new System.Drawing.Size(170, 23);
            this.cmbSort.TabIndex = 0;
            this.cmbSort.SelectedIndexChanged += new System.EventHandler(this.CmbSort_SelectedIndexChanged);
            // 
            // lblSortCaption
            // 
            this.lblSortCaption.AutoSize = true;
            this.lblSortCaption.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSortCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblSortCaption.Location = new System.Drawing.Point(231, 9);
            this.lblSortCaption.Margin = new System.Windows.Forms.Padding(12, 9, 0, 0);
            this.lblSortCaption.Name = "lblSortCaption";
            this.lblSortCaption.Size = new System.Drawing.Size(55, 15);
            this.lblSortCaption.TabIndex = 1;
            this.lblSortCaption.Text = "Sıralama:";
            // 
            // lblResultCount
            // 
            this.lblResultCount.AutoSize = true;
            this.lblResultCount.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblResultCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblResultCount.Location = new System.Drawing.Point(130, 9);
            this.lblResultCount.Margin = new System.Windows.Forms.Padding(0, 9, 4, 0);
            this.lblResultCount.Name = "lblResultCount";
            this.lblResultCount.Size = new System.Drawing.Size(85, 15);
            this.lblResultCount.TabIndex = 2;
            this.lblResultCount.Text = "0 ilan bulundu";
            // 
            // pnlTableHost
            // 
            this.pnlTableHost.Controls.Add(this.dgvMyListings);
            this.pnlTableHost.Controls.Add(this.pnlEmptyState);
            this.pnlTableHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTableHost.Location = new System.Drawing.Point(20, 288);
            this.pnlTableHost.Name = "pnlTableHost";
            this.pnlTableHost.Padding = new System.Windows.Forms.Padding(0, 12, 0, 16);
            this.pnlTableHost.Size = new System.Drawing.Size(1120, 492);
            this.pnlTableHost.TabIndex = 4;
            // 
            // dgvMyListings
            // 
            this.dgvMyListings.AllowUserToAddRows = false;
            this.dgvMyListings.AllowUserToDeleteRows = false;
            this.dgvMyListings.AllowUserToResizeRows = false;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.dgvMyListings.AlternatingRowsDefaultCellStyle = altRowStyle;
            this.dgvMyListings.AutoGenerateColumns = false;
            this.dgvMyListings.BackgroundColor = System.Drawing.Color.White;
            this.dgvMyListings.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvMyListings.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            headerStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.dgvMyListings.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvMyListings.ColumnHeadersHeight = 40;
            this.dgvMyListings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvMyListings.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colImage,
            this.colId,
            this.colInfo,
            this.colPrice,
            this.colDate,
            this.colStatus,
            this.colActions});
            rowStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            rowStyle.BackColor = System.Drawing.Color.White;
            rowStyle.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            rowStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            rowStyle.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            rowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(249)))), ((int)(((byte)(195)))));
            rowStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.dgvMyListings.DefaultCellStyle = rowStyle;
            this.dgvMyListings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMyListings.EnableHeadersVisualStyles = false;
            this.dgvMyListings.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.dgvMyListings.Location = new System.Drawing.Point(0, 12);
            this.dgvMyListings.MultiSelect = false;
            this.dgvMyListings.Name = "dgvMyListings";
            this.dgvMyListings.ReadOnly = true;
            this.dgvMyListings.RowHeadersVisible = false;
            this.dgvMyListings.RowTemplate.Height = 64;
            this.dgvMyListings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMyListings.Size = new System.Drawing.Size(1120, 464);
            this.dgvMyListings.TabIndex = 0;
            this.dgvMyListings.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvMyListings_CellClick);
            this.dgvMyListings.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvMyListings_CellDoubleClick);
            this.dgvMyListings.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvMyListings_CellFormatting);
            this.dgvMyListings.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.DgvMyListings_CellMouseDown);
            // 
            // colImage
            // 
            this.colImage.HeaderText = "Görsel";
            this.colImage.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.colImage.Name = "colImage";
            this.colImage.ReadOnly = true;
            this.colImage.Width = 88;
            // 
            // colId
            // 
            this.colId.HeaderText = "İlan No";
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            this.colId.Width = 84;
            // 
            // colInfo
            // 
            this.colInfo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colInfo.HeaderText = "İlan Bilgileri";
            this.colInfo.MinimumWidth = 220;
            this.colInfo.Name = "colInfo";
            this.colInfo.ReadOnly = true;
            // 
            // colPrice
            // 
            this.colPrice.HeaderText = "Fiyat";
            this.colPrice.Name = "colPrice";
            this.colPrice.ReadOnly = true;
            this.colPrice.Width = 128;
            // 
            // colDate
            // 
            this.colDate.HeaderText = "İlan Tarihi";
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
            this.colDate.Width = 104;
            // 
            // colStatus
            // 
            this.colStatus.HeaderText = "Durum";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            this.colStatus.Width = 96;
            // 
            // colActions
            // 
            this.colActions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colActions.HeaderText = "İşlemler";
            this.colActions.Name = "colActions";
            this.colActions.ReadOnly = true;
            this.colActions.Text = "İşlemler ▾";
            this.colActions.UseColumnTextForButtonValue = true;
            this.colActions.Width = 108;
            // 
            // pnlEmptyState
            // 
            this.pnlEmptyState.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlEmptyState.Controls.Add(this.tlpEmptyCenter);
            this.pnlEmptyState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEmptyState.Location = new System.Drawing.Point(0, 12);
            this.pnlEmptyState.Name = "pnlEmptyState";
            this.pnlEmptyState.Size = new System.Drawing.Size(1120, 464);
            this.pnlEmptyState.TabIndex = 1;
            this.pnlEmptyState.Visible = false;
            // 
            // tlpEmptyCenter
            // 
            this.tlpEmptyCenter.ColumnCount = 3;
            this.tlpEmptyCenter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpEmptyCenter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 440F));
            this.tlpEmptyCenter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpEmptyCenter.Controls.Add(this.pnlEmptyCard, 1, 1);
            this.tlpEmptyCenter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpEmptyCenter.Location = new System.Drawing.Point(0, 0);
            this.tlpEmptyCenter.Name = "tlpEmptyCenter";
            this.tlpEmptyCenter.RowCount = 3;
            this.tlpEmptyCenter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpEmptyCenter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 196F));
            this.tlpEmptyCenter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlpEmptyCenter.Size = new System.Drawing.Size(1120, 464);
            this.tlpEmptyCenter.TabIndex = 0;
            // 
            // pnlEmptyCard
            // 
            this.pnlEmptyCard.BackColor = System.Drawing.Color.White;
            this.pnlEmptyCard.Controls.Add(this.flpEmptyActions);
            this.pnlEmptyCard.Controls.Add(this.lblEmptySubtitle);
            this.pnlEmptyCard.Controls.Add(this.lblEmptyTitle);
            this.pnlEmptyCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEmptyCard.Location = new System.Drawing.Point(340, 120);
            this.pnlEmptyCard.Margin = new System.Windows.Forms.Padding(0);
            this.pnlEmptyCard.Name = "pnlEmptyCard";
            this.pnlEmptyCard.Padding = new System.Windows.Forms.Padding(24);
            this.pnlEmptyCard.Size = new System.Drawing.Size(440, 196);
            this.pnlEmptyCard.TabIndex = 0;
            this.pnlEmptyCard.Paint += new System.Windows.Forms.PaintEventHandler(this.CardBorder_Paint);
            // 
            // lblEmptyTitle
            // 
            this.lblEmptyTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEmptyTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblEmptyTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblEmptyTitle.Location = new System.Drawing.Point(24, 24);
            this.lblEmptyTitle.Name = "lblEmptyTitle";
            this.lblEmptyTitle.Size = new System.Drawing.Size(392, 28);
            this.lblEmptyTitle.TabIndex = 0;
            this.lblEmptyTitle.Text = "Henüz bir ilanınız bulunmuyor.";
            this.lblEmptyTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblEmptySubtitle
            // 
            this.lblEmptySubtitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEmptySubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblEmptySubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblEmptySubtitle.Location = new System.Drawing.Point(24, 52);
            this.lblEmptySubtitle.Name = "lblEmptySubtitle";
            this.lblEmptySubtitle.Padding = new System.Windows.Forms.Padding(0, 6, 0, 14);
            this.lblEmptySubtitle.Size = new System.Drawing.Size(392, 56);
            this.lblEmptySubtitle.TabIndex = 1;
            this.lblEmptySubtitle.Text = "İlk ilanınızı oluşturarak aracınızı satışa çıkarabilirsiniz.";
            this.lblEmptySubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flpEmptyActions
            // 
            this.flpEmptyActions.AutoSize = true;
            this.flpEmptyActions.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpEmptyActions.Controls.Add(this.btnEmptyCreateListing);
            this.flpEmptyActions.Controls.Add(this.btnEmptyClearFilters);
            this.flpEmptyActions.Location = new System.Drawing.Point(110, 120);
            this.flpEmptyActions.Name = "flpEmptyActions";
            this.flpEmptyActions.Size = new System.Drawing.Size(220, 40);
            this.flpEmptyActions.TabIndex = 2;
            this.flpEmptyActions.WrapContents = false;
            // 
            // btnEmptyCreateListing
            // 
            this.btnEmptyCreateListing.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(0)))));
            this.btnEmptyCreateListing.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEmptyCreateListing.FlatAppearance.BorderSize = 0;
            this.btnEmptyCreateListing.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEmptyCreateListing.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnEmptyCreateListing.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnEmptyCreateListing.Location = new System.Drawing.Point(0, 0);
            this.btnEmptyCreateListing.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnEmptyCreateListing.Name = "btnEmptyCreateListing";
            this.btnEmptyCreateListing.Size = new System.Drawing.Size(140, 38);
            this.btnEmptyCreateListing.TabIndex = 0;
            this.btnEmptyCreateListing.Text = "İlan Oluştur";
            this.btnEmptyCreateListing.UseVisualStyleBackColor = false;
            this.btnEmptyCreateListing.Click += new System.EventHandler(this.BtnCreateListing_Click);
            // 
            // btnEmptyClearFilters
            // 
            this.btnEmptyClearFilters.BackColor = System.Drawing.Color.White;
            this.btnEmptyClearFilters.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEmptyClearFilters.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnEmptyClearFilters.FlatAppearance.BorderSize = 1;
            this.btnEmptyClearFilters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEmptyClearFilters.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold);
            this.btnEmptyClearFilters.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnEmptyClearFilters.Location = new System.Drawing.Point(148, 0);
            this.btnEmptyClearFilters.Margin = new System.Windows.Forms.Padding(0);
            this.btnEmptyClearFilters.Name = "btnEmptyClearFilters";
            this.btnEmptyClearFilters.Size = new System.Drawing.Size(140, 38);
            this.btnEmptyClearFilters.TabIndex = 1;
            this.btnEmptyClearFilters.Text = "Filtreleri Temizle";
            this.btnEmptyClearFilters.UseVisualStyleBackColor = false;
            this.btnEmptyClearFilters.Visible = false;
            this.btnEmptyClearFilters.Click += new System.EventHandler(this.BtnClearFilters_Click);
            // 
            // cmsListingActions
            // 
            this.cmsListingActions.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miView,
            this.miEdit,
            this.tssActions1,
            this.miDeactivate,
            this.miReactivate,
            this.miMarkAsSold,
            this.tssActions2,
            this.miDelete});
            this.cmsListingActions.Name = "cmsListingActions";
            this.cmsListingActions.Size = new System.Drawing.Size(192, 148);
            // 
            // miView
            // 
            this.miView.Name = "miView";
            this.miView.Size = new System.Drawing.Size(191, 22);
            this.miView.Text = "Görüntüle";
            this.miView.Click += new System.EventHandler(this.MiView_Click);
            // 
            // miEdit
            // 
            this.miEdit.Name = "miEdit";
            this.miEdit.Size = new System.Drawing.Size(191, 22);
            this.miEdit.Text = "Düzenle";
            this.miEdit.Click += new System.EventHandler(this.MiEdit_Click);
            // 
            // tssActions1
            // 
            this.tssActions1.Name = "tssActions1";
            this.tssActions1.Size = new System.Drawing.Size(188, 6);
            // 
            // miDeactivate
            // 
            this.miDeactivate.Name = "miDeactivate";
            this.miDeactivate.Size = new System.Drawing.Size(191, 22);
            this.miDeactivate.Text = "Yayından Kaldır";
            this.miDeactivate.Click += new System.EventHandler(this.MiDeactivate_Click);
            // 
            // miReactivate
            // 
            this.miReactivate.Name = "miReactivate";
            this.miReactivate.Size = new System.Drawing.Size(191, 22);
            this.miReactivate.Text = "Yeniden Yayımla";
            this.miReactivate.Click += new System.EventHandler(this.MiReactivate_Click);
            // 
            // miMarkAsSold
            // 
            this.miMarkAsSold.Name = "miMarkAsSold";
            this.miMarkAsSold.Size = new System.Drawing.Size(191, 22);
            this.miMarkAsSold.Text = "Satıldı Olarak İşaretle";
            this.miMarkAsSold.Click += new System.EventHandler(this.MiMarkAsSold_Click);
            // 
            // tssActions2
            // 
            this.tssActions2.Name = "tssActions2";
            this.tssActions2.Size = new System.Drawing.Size(188, 6);
            // 
            // miDelete
            // 
            this.miDelete.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.miDelete.Name = "miDelete";
            this.miDelete.Size = new System.Drawing.Size(191, 22);
            this.miDelete.Text = "Sil";
            this.miDelete.Click += new System.EventHandler(this.MiDelete_Click);
            // 
            // MyListingsControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.Controls.Add(this.pnlTableHost);
            this.Controls.Add(this.pnlFilterBar);
            this.Controls.Add(this.pnlStatusTabs);
            this.Controls.Add(this.pnlStatistics);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Name = "MyListingsControl";
            this.Padding = new System.Windows.Forms.Padding(20, 16, 20, 0);
            this.Size = new System.Drawing.Size(1160, 780);
            this.pnlHeader.ResumeLayout(false);
            this.tlpHeader.ResumeLayout(false);
            this.pnlTitleBlock.ResumeLayout(false);
            this.pnlTitleBlock.PerformLayout();
            this.pnlStatistics.ResumeLayout(false);
            this.tlpStats.ResumeLayout(false);
            this.pnlTotalListings.ResumeLayout(false);
            this.pnlTotalListings.PerformLayout();
            this.pnlActiveListings.ResumeLayout(false);
            this.pnlActiveListings.PerformLayout();
            this.pnlInactiveListings.ResumeLayout(false);
            this.pnlInactiveListings.PerformLayout();
            this.pnlSoldListings.ResumeLayout(false);
            this.pnlSoldListings.PerformLayout();
            this.pnlStatusTabs.ResumeLayout(false);
            this.flpTabs.ResumeLayout(false);
            this.pnlFilterBar.ResumeLayout(false);
            this.pnlFilterBar.PerformLayout();
            this.flpSearchLeft.ResumeLayout(false);
            this.flpSearchLeft.PerformLayout();
            this.flpSortRight.ResumeLayout(false);
            this.flpSortRight.PerformLayout();
            this.pnlTableHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyListings)).EndInit();
            this.pnlEmptyState.ResumeLayout(false);
            this.tlpEmptyCenter.ResumeLayout(false);
            this.pnlEmptyCard.ResumeLayout(false);
            this.pnlEmptyCard.PerformLayout();
            this.flpEmptyActions.ResumeLayout(false);
            this.cmsListingActions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.TableLayoutPanel tlpHeader;
        private System.Windows.Forms.Panel pnlTitleBlock;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Button btnCreateListing;
        private System.Windows.Forms.Panel pnlStatistics;
        private System.Windows.Forms.TableLayoutPanel tlpStats;
        private System.Windows.Forms.Panel pnlTotalListings;
        private System.Windows.Forms.Label lblTotalTitle;
        private System.Windows.Forms.Label lblTotalCount;
        private System.Windows.Forms.Panel pnlActiveListings;
        private System.Windows.Forms.Label lblActiveTitle;
        private System.Windows.Forms.Label lblActiveCount;
        private System.Windows.Forms.Panel pnlInactiveListings;
        private System.Windows.Forms.Label lblInactiveTitle;
        private System.Windows.Forms.Label lblInactiveCount;
        private System.Windows.Forms.Panel pnlSoldListings;
        private System.Windows.Forms.Label lblSoldTitle;
        private System.Windows.Forms.Label lblSoldCount;
        private System.Windows.Forms.Panel pnlStatusTabs;
        private System.Windows.Forms.FlowLayoutPanel flpTabs;
        private System.Windows.Forms.Button btnAll;
        private System.Windows.Forms.Button btnActive;
        private System.Windows.Forms.Button btnInactive;
        private System.Windows.Forms.Button btnSold;
        private System.Windows.Forms.Panel pnlFilterBar;
        private System.Windows.Forms.FlowLayoutPanel flpSearchLeft;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnClearFilters;
        private System.Windows.Forms.FlowLayoutPanel flpSortRight;
        private System.Windows.Forms.Label lblResultCount;
        private System.Windows.Forms.Label lblSortCaption;
        private System.Windows.Forms.ComboBox cmbSort;
        private System.Windows.Forms.Panel pnlTableHost;
        private System.Windows.Forms.DataGridView dgvMyListings;
        private System.Windows.Forms.DataGridViewImageColumn colImage;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInfo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewButtonColumn colActions;
        private System.Windows.Forms.Panel pnlEmptyState;
        private System.Windows.Forms.TableLayoutPanel tlpEmptyCenter;
        private System.Windows.Forms.Panel pnlEmptyCard;
        private System.Windows.Forms.Label lblEmptyTitle;
        private System.Windows.Forms.Label lblEmptySubtitle;
        private System.Windows.Forms.FlowLayoutPanel flpEmptyActions;
        private System.Windows.Forms.Button btnEmptyCreateListing;
        private System.Windows.Forms.Button btnEmptyClearFilters;
        private System.Windows.Forms.ContextMenuStrip cmsListingActions;
        private System.Windows.Forms.ToolStripMenuItem miView;
        private System.Windows.Forms.ToolStripMenuItem miEdit;
        private System.Windows.Forms.ToolStripSeparator tssActions1;
        private System.Windows.Forms.ToolStripMenuItem miDeactivate;
        private System.Windows.Forms.ToolStripMenuItem miReactivate;
        private System.Windows.Forms.ToolStripMenuItem miMarkAsSold;
        private System.Windows.Forms.ToolStripSeparator tssActions2;
        private System.Windows.Forms.ToolStripMenuItem miDelete;
    }
}
