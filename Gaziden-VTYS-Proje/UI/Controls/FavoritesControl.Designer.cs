namespace Gaziden_VTYS_Proje.UI.Controls
{
    partial class FavoritesControl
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
                ClearFavoriteCards();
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.tlpHeader = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTitleBlock = new System.Windows.Forms.Panel();
            this.pnlHeaderHeart = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.btnExploreListings = new System.Windows.Forms.Button();
            this.pnlStatistics = new System.Windows.Forms.Panel();
            this.tlpStats = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTotalCard = new System.Windows.Forms.Panel();
            this.lblTotalFavorites = new System.Windows.Forms.Label();
            this.lblTotalCaption = new System.Windows.Forms.Label();
            this.pnlActiveCard = new System.Windows.Forms.Panel();
            this.lblActiveFavorites = new System.Windows.Forms.Label();
            this.lblActiveCaption = new System.Windows.Forms.Label();
            this.pnlUnavailableCard = new System.Windows.Forms.Panel();
            this.lblUnavailableFavorites = new System.Windows.Forms.Label();
            this.lblUnavailableCaption = new System.Windows.Forms.Label();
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
            this.pnlCardsHost = new System.Windows.Forms.Panel();
            this.flpFavorites = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlEmptyState = new System.Windows.Forms.Panel();
            this.tlpEmptyCenter = new System.Windows.Forms.TableLayoutPanel();
            this.pnlEmptyCard = new System.Windows.Forms.Panel();
            this.pnlEmptyHeart = new System.Windows.Forms.Panel();
            this.lblEmptyTitle = new System.Windows.Forms.Label();
            this.lblEmptyDescription = new System.Windows.Forms.Label();
            this.flpEmptyActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnEmptyExplore = new System.Windows.Forms.Button();
            this.btnEmptyClearFilters = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.tlpHeader.SuspendLayout();
            this.pnlTitleBlock.SuspendLayout();
            this.pnlStatistics.SuspendLayout();
            this.tlpStats.SuspendLayout();
            this.pnlTotalCard.SuspendLayout();
            this.pnlActiveCard.SuspendLayout();
            this.pnlUnavailableCard.SuspendLayout();
            this.pnlStatusTabs.SuspendLayout();
            this.flpTabs.SuspendLayout();
            this.pnlFilterBar.SuspendLayout();
            this.flpSearchLeft.SuspendLayout();
            this.flpSortRight.SuspendLayout();
            this.pnlCardsHost.SuspendLayout();
            this.pnlEmptyState.SuspendLayout();
            this.tlpEmptyCenter.SuspendLayout();
            this.pnlEmptyCard.SuspendLayout();
            this.flpEmptyActions.SuspendLayout();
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
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 168F));
            this.tlpHeader.Controls.Add(this.pnlTitleBlock, 0, 0);
            this.tlpHeader.Controls.Add(this.btnExploreListings, 1, 0);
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
            this.pnlTitleBlock.Controls.Add(this.pnlHeaderHeart);
            this.pnlTitleBlock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTitleBlock.Location = new System.Drawing.Point(0, 0);
            this.pnlTitleBlock.Margin = new System.Windows.Forms.Padding(0);
            this.pnlTitleBlock.Name = "pnlTitleBlock";
            this.pnlTitleBlock.Size = new System.Drawing.Size(952, 54);
            this.pnlTitleBlock.TabIndex = 0;
            // 
            // pnlHeaderHeart
            // 
            this.pnlHeaderHeart.Location = new System.Drawing.Point(0, 4);
            this.pnlHeaderHeart.Name = "pnlHeaderHeart";
            this.pnlHeaderHeart.Size = new System.Drawing.Size(28, 28);
            this.pnlHeaderHeart.TabIndex = 0;
            this.pnlHeaderHeart.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlHeaderHeart_Paint);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblTitle.Location = new System.Drawing.Point(34, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(134, 31);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Favorilerim";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblDescription.Location = new System.Drawing.Point(2, 33);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(316, 17);
            this.lblDescription.TabIndex = 2;
            this.lblDescription.Text = "Beğendiğiniz araçları takip edin ve favorilerinizi yönetin.";
            // 
            // btnExploreListings
            // 
            this.btnExploreListings.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExploreListings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(0)))));
            this.btnExploreListings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExploreListings.FlatAppearance.BorderSize = 0;
            this.btnExploreListings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExploreListings.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnExploreListings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnExploreListings.Location = new System.Drawing.Point(960, 6);
            this.btnExploreListings.Margin = new System.Windows.Forms.Padding(6, 6, 0, 0);
            this.btnExploreListings.Name = "btnExploreListings";
            this.btnExploreListings.Size = new System.Drawing.Size(160, 40);
            this.btnExploreListings.TabIndex = 1;
            this.btnExploreListings.Text = "İlanları Keşfet";
            this.btnExploreListings.UseVisualStyleBackColor = false;
            this.btnExploreListings.Click += new System.EventHandler(this.BtnExploreListings_Click);
            // 
            // pnlStatistics
            // 
            this.pnlStatistics.Controls.Add(this.tlpStats);
            this.pnlStatistics.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStatistics.Location = new System.Drawing.Point(20, 82);
            this.pnlStatistics.Name = "pnlStatistics";
            this.pnlStatistics.Padding = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.pnlStatistics.Size = new System.Drawing.Size(1120, 96);
            this.pnlStatistics.TabIndex = 1;
            // 
            // tlpStats
            // 
            this.tlpStats.ColumnCount = 3;
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tlpStats.Controls.Add(this.pnlTotalCard, 0, 0);
            this.tlpStats.Controls.Add(this.pnlActiveCard, 1, 0);
            this.tlpStats.Controls.Add(this.pnlUnavailableCard, 2, 0);
            this.tlpStats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpStats.Location = new System.Drawing.Point(0, 0);
            this.tlpStats.Margin = new System.Windows.Forms.Padding(0);
            this.tlpStats.Name = "tlpStats";
            this.tlpStats.RowCount = 1;
            this.tlpStats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpStats.Size = new System.Drawing.Size(1120, 82);
            this.tlpStats.TabIndex = 0;
            // 
            // pnlTotalCard
            // 
            this.pnlTotalCard.BackColor = System.Drawing.Color.White;
            this.pnlTotalCard.Controls.Add(this.lblTotalFavorites);
            this.pnlTotalCard.Controls.Add(this.lblTotalCaption);
            this.pnlTotalCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTotalCard.Location = new System.Drawing.Point(0, 0);
            this.pnlTotalCard.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlTotalCard.Name = "pnlTotalCard";
            this.pnlTotalCard.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.pnlTotalCard.Size = new System.Drawing.Size(361, 82);
            this.pnlTotalCard.TabIndex = 0;
            this.pnlTotalCard.Paint += new System.Windows.Forms.PaintEventHandler(this.CardBorder_Paint);
            // 
            // lblTotalCaption
            // 
            this.lblTotalCaption.AutoSize = true;
            this.lblTotalCaption.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTotalCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblTotalCaption.Location = new System.Drawing.Point(16, 10);
            this.lblTotalCaption.Name = "lblTotalCaption";
            this.lblTotalCaption.Size = new System.Drawing.Size(84, 15);
            this.lblTotalCaption.TabIndex = 0;
            this.lblTotalCaption.Text = "Toplam Favori";
            // 
            // lblTotalFavorites
            // 
            this.lblTotalFavorites.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalFavorites.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblTotalFavorites.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblTotalFavorites.Location = new System.Drawing.Point(16, 25);
            this.lblTotalFavorites.Name = "lblTotalFavorites";
            this.lblTotalFavorites.Size = new System.Drawing.Size(329, 47);
            this.lblTotalFavorites.TabIndex = 1;
            this.lblTotalFavorites.Text = "0";
            this.lblTotalFavorites.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlActiveCard
            // 
            this.pnlActiveCard.BackColor = System.Drawing.Color.White;
            this.pnlActiveCard.Controls.Add(this.lblActiveFavorites);
            this.pnlActiveCard.Controls.Add(this.lblActiveCaption);
            this.pnlActiveCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlActiveCard.Location = new System.Drawing.Point(373, 0);
            this.pnlActiveCard.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlActiveCard.Name = "pnlActiveCard";
            this.pnlActiveCard.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.pnlActiveCard.Size = new System.Drawing.Size(361, 82);
            this.pnlActiveCard.TabIndex = 1;
            this.pnlActiveCard.Paint += new System.Windows.Forms.PaintEventHandler(this.CardBorder_Paint);
            // 
            // lblActiveCaption
            // 
            this.lblActiveCaption.AutoSize = true;
            this.lblActiveCaption.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblActiveCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblActiveCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblActiveCaption.Location = new System.Drawing.Point(16, 10);
            this.lblActiveCaption.Name = "lblActiveCaption";
            this.lblActiveCaption.Size = new System.Drawing.Size(78, 15);
            this.lblActiveCaption.TabIndex = 0;
            this.lblActiveCaption.Text = "Aktif İlanlar";
            // 
            // lblActiveFavorites
            // 
            this.lblActiveFavorites.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblActiveFavorites.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblActiveFavorites.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.lblActiveFavorites.Location = new System.Drawing.Point(16, 25);
            this.lblActiveFavorites.Name = "lblActiveFavorites";
            this.lblActiveFavorites.Size = new System.Drawing.Size(329, 47);
            this.lblActiveFavorites.TabIndex = 1;
            this.lblActiveFavorites.Text = "0";
            this.lblActiveFavorites.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlUnavailableCard
            // 
            this.pnlUnavailableCard.BackColor = System.Drawing.Color.White;
            this.pnlUnavailableCard.Controls.Add(this.lblUnavailableFavorites);
            this.pnlUnavailableCard.Controls.Add(this.lblUnavailableCaption);
            this.pnlUnavailableCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlUnavailableCard.Location = new System.Drawing.Point(746, 0);
            this.pnlUnavailableCard.Margin = new System.Windows.Forms.Padding(0);
            this.pnlUnavailableCard.Name = "pnlUnavailableCard";
            this.pnlUnavailableCard.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.pnlUnavailableCard.Size = new System.Drawing.Size(374, 82);
            this.pnlUnavailableCard.TabIndex = 2;
            this.pnlUnavailableCard.Paint += new System.Windows.Forms.PaintEventHandler(this.CardBorder_Paint);
            // 
            // lblUnavailableCaption
            // 
            this.lblUnavailableCaption.AutoSize = true;
            this.lblUnavailableCaption.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblUnavailableCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblUnavailableCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblUnavailableCaption.Location = new System.Drawing.Point(16, 10);
            this.lblUnavailableCaption.Name = "lblUnavailableCaption";
            this.lblUnavailableCaption.Size = new System.Drawing.Size(118, 15);
            this.lblUnavailableCaption.TabIndex = 0;
            this.lblUnavailableCaption.Text = "Yayında Olmayanlar";
            // 
            // lblUnavailableFavorites
            // 
            this.lblUnavailableFavorites.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUnavailableFavorites.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblUnavailableFavorites.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblUnavailableFavorites.Location = new System.Drawing.Point(16, 25);
            this.lblUnavailableFavorites.Name = "lblUnavailableFavorites";
            this.lblUnavailableFavorites.Size = new System.Drawing.Size(342, 47);
            this.lblUnavailableFavorites.TabIndex = 1;
            this.lblUnavailableFavorites.Text = "0";
            this.lblUnavailableFavorites.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlStatusTabs
            // 
            this.pnlStatusTabs.Controls.Add(this.flpTabs);
            this.pnlStatusTabs.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStatusTabs.Location = new System.Drawing.Point(20, 178);
            this.pnlStatusTabs.Name = "pnlStatusTabs";
            this.pnlStatusTabs.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.pnlStatusTabs.Size = new System.Drawing.Size(1120, 46);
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
            this.flpTabs.Size = new System.Drawing.Size(1120, 36);
            this.flpTabs.TabIndex = 0;
            this.flpTabs.WrapContents = false;
            // 
            // btnAll
            // 
            this.btnAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAll.FlatAppearance.BorderSize = 1;
            this.btnAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAll.Location = new System.Drawing.Point(0, 0);
            this.btnAll.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnAll.Name = "btnAll";
            this.btnAll.Size = new System.Drawing.Size(118, 34);
            this.btnAll.TabIndex = 0;
            this.btnAll.Text = "Tümü (0)";
            this.btnAll.UseVisualStyleBackColor = false;
            this.btnAll.Click += new System.EventHandler(this.StatusTab_Click);
            // 
            // btnActive
            // 
            this.btnActive.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActive.FlatAppearance.BorderSize = 1;
            this.btnActive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActive.Location = new System.Drawing.Point(126, 0);
            this.btnActive.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnActive.Name = "btnActive";
            this.btnActive.Size = new System.Drawing.Size(112, 34);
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
            this.btnInactive.Location = new System.Drawing.Point(246, 0);
            this.btnInactive.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnInactive.Name = "btnInactive";
            this.btnInactive.Size = new System.Drawing.Size(112, 34);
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
            this.btnSold.Location = new System.Drawing.Point(366, 0);
            this.btnSold.Margin = new System.Windows.Forms.Padding(0);
            this.btnSold.Name = "btnSold";
            this.btnSold.Size = new System.Drawing.Size(118, 34);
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
            this.pnlFilterBar.Location = new System.Drawing.Point(20, 224);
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
            this.flpSearchLeft.Size = new System.Drawing.Size(610, 36);
            this.flpSearchLeft.TabIndex = 0;
            this.flpSearchLeft.WrapContents = false;
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSearch.Location = new System.Drawing.Point(0, 5);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(0, 5, 8, 0);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(230, 24);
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
            this.btnSearch.Location = new System.Drawing.Point(238, 2);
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
            this.btnClearFilters.Location = new System.Drawing.Point(322, 2);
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
            this.flpSortRight.Location = new System.Drawing.Point(624, 10);
            this.flpSortRight.Name = "flpSortRight";
            this.flpSortRight.Size = new System.Drawing.Size(482, 36);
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
            this.cmbSort.Size = new System.Drawing.Size(190, 23);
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
            this.lblResultCount.Text = "0 favori ilan";
            // 
            // pnlCardsHost
            // 
            this.pnlCardsHost.Controls.Add(this.flpFavorites);
            this.pnlCardsHost.Controls.Add(this.pnlEmptyState);
            this.pnlCardsHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCardsHost.Location = new System.Drawing.Point(20, 280);
            this.pnlCardsHost.Name = "pnlCardsHost";
            this.pnlCardsHost.Padding = new System.Windows.Forms.Padding(0, 14, 0, 0);
            this.pnlCardsHost.Size = new System.Drawing.Size(1120, 500);
            this.pnlCardsHost.TabIndex = 4;
            // 
            // flpFavorites
            // 
            this.flpFavorites.AutoScroll = true;
            this.flpFavorites.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.flpFavorites.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpFavorites.Location = new System.Drawing.Point(0, 14);
            this.flpFavorites.Name = "flpFavorites";
            this.flpFavorites.Padding = new System.Windows.Forms.Padding(0, 2, 0, 16);
            this.flpFavorites.Size = new System.Drawing.Size(1120, 486);
            this.flpFavorites.TabIndex = 0;
            // 
            // pnlEmptyState
            // 
            this.pnlEmptyState.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlEmptyState.Controls.Add(this.tlpEmptyCenter);
            this.pnlEmptyState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEmptyState.Location = new System.Drawing.Point(0, 14);
            this.pnlEmptyState.Name = "pnlEmptyState";
            this.pnlEmptyState.Size = new System.Drawing.Size(1120, 486);
            this.pnlEmptyState.TabIndex = 1;
            this.pnlEmptyState.Visible = false;
            // 
            // tlpEmptyCenter
            // 
            this.tlpEmptyCenter.ColumnCount = 3;
            this.tlpEmptyCenter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpEmptyCenter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 460F));
            this.tlpEmptyCenter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpEmptyCenter.Controls.Add(this.pnlEmptyCard, 1, 1);
            this.tlpEmptyCenter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpEmptyCenter.Location = new System.Drawing.Point(0, 0);
            this.tlpEmptyCenter.Name = "tlpEmptyCenter";
            this.tlpEmptyCenter.RowCount = 3;
            this.tlpEmptyCenter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpEmptyCenter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 232F));
            this.tlpEmptyCenter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpEmptyCenter.Size = new System.Drawing.Size(1120, 486);
            this.tlpEmptyCenter.TabIndex = 0;
            // 
            // pnlEmptyCard
            // 
            this.pnlEmptyCard.BackColor = System.Drawing.Color.White;
            this.pnlEmptyCard.Controls.Add(this.flpEmptyActions);
            this.pnlEmptyCard.Controls.Add(this.lblEmptyDescription);
            this.pnlEmptyCard.Controls.Add(this.lblEmptyTitle);
            this.pnlEmptyCard.Controls.Add(this.pnlEmptyHeart);
            this.pnlEmptyCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEmptyCard.Location = new System.Drawing.Point(330, 106);
            this.pnlEmptyCard.Margin = new System.Windows.Forms.Padding(0);
            this.pnlEmptyCard.Name = "pnlEmptyCard";
            this.pnlEmptyCard.Padding = new System.Windows.Forms.Padding(24, 20, 24, 20);
            this.pnlEmptyCard.Size = new System.Drawing.Size(460, 232);
            this.pnlEmptyCard.TabIndex = 0;
            this.pnlEmptyCard.Paint += new System.Windows.Forms.PaintEventHandler(this.CardBorder_Paint);
            // 
            // pnlEmptyHeart
            // 
            this.pnlEmptyHeart.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEmptyHeart.Location = new System.Drawing.Point(24, 20);
            this.pnlEmptyHeart.Name = "pnlEmptyHeart";
            this.pnlEmptyHeart.Size = new System.Drawing.Size(412, 46);
            this.pnlEmptyHeart.TabIndex = 0;
            this.pnlEmptyHeart.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlEmptyHeart_Paint);
            // 
            // lblEmptyTitle
            // 
            this.lblEmptyTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEmptyTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblEmptyTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblEmptyTitle.Location = new System.Drawing.Point(24, 66);
            this.lblEmptyTitle.Name = "lblEmptyTitle";
            this.lblEmptyTitle.Size = new System.Drawing.Size(412, 28);
            this.lblEmptyTitle.TabIndex = 1;
            this.lblEmptyTitle.Text = "Henüz favori ilanınız bulunmuyor.";
            this.lblEmptyTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblEmptyDescription
            // 
            this.lblEmptyDescription.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEmptyDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblEmptyDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblEmptyDescription.Location = new System.Drawing.Point(24, 94);
            this.lblEmptyDescription.Name = "lblEmptyDescription";
            this.lblEmptyDescription.Padding = new System.Windows.Forms.Padding(0, 6, 0, 14);
            this.lblEmptyDescription.Size = new System.Drawing.Size(412, 56);
            this.lblEmptyDescription.TabIndex = 2;
            this.lblEmptyDescription.Text = "Beğendiğiniz araçları favorilerinize ekleyerek daha sonra kolayca ulaşabilirsiniz.";
            this.lblEmptyDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flpEmptyActions
            // 
            this.flpEmptyActions.AutoSize = true;
            this.flpEmptyActions.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpEmptyActions.Controls.Add(this.btnEmptyExplore);
            this.flpEmptyActions.Controls.Add(this.btnEmptyClearFilters);
            this.flpEmptyActions.Location = new System.Drawing.Point(150, 160);
            this.flpEmptyActions.Name = "flpEmptyActions";
            this.flpEmptyActions.Size = new System.Drawing.Size(160, 40);
            this.flpEmptyActions.TabIndex = 3;
            this.flpEmptyActions.WrapContents = false;
            // 
            // btnEmptyExplore
            // 
            this.btnEmptyExplore.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(0)))));
            this.btnEmptyExplore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEmptyExplore.FlatAppearance.BorderSize = 0;
            this.btnEmptyExplore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEmptyExplore.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnEmptyExplore.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnEmptyExplore.Location = new System.Drawing.Point(0, 0);
            this.btnEmptyExplore.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnEmptyExplore.Name = "btnEmptyExplore";
            this.btnEmptyExplore.Size = new System.Drawing.Size(150, 38);
            this.btnEmptyExplore.TabIndex = 0;
            this.btnEmptyExplore.Text = "İlanları Keşfet";
            this.btnEmptyExplore.UseVisualStyleBackColor = false;
            this.btnEmptyExplore.Click += new System.EventHandler(this.BtnExploreListings_Click);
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
            this.btnEmptyClearFilters.Location = new System.Drawing.Point(158, 0);
            this.btnEmptyClearFilters.Margin = new System.Windows.Forms.Padding(0);
            this.btnEmptyClearFilters.Name = "btnEmptyClearFilters";
            this.btnEmptyClearFilters.Size = new System.Drawing.Size(140, 38);
            this.btnEmptyClearFilters.TabIndex = 1;
            this.btnEmptyClearFilters.Text = "Filtreleri Temizle";
            this.btnEmptyClearFilters.UseVisualStyleBackColor = false;
            this.btnEmptyClearFilters.Visible = false;
            this.btnEmptyClearFilters.Click += new System.EventHandler(this.BtnClearFilters_Click);
            // 
            // FavoritesControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.Controls.Add(this.pnlCardsHost);
            this.Controls.Add(this.pnlFilterBar);
            this.Controls.Add(this.pnlStatusTabs);
            this.Controls.Add(this.pnlStatistics);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Name = "FavoritesControl";
            this.Padding = new System.Windows.Forms.Padding(20, 16, 20, 0);
            this.Size = new System.Drawing.Size(1160, 780);
            this.pnlHeader.ResumeLayout(false);
            this.tlpHeader.ResumeLayout(false);
            this.pnlTitleBlock.ResumeLayout(false);
            this.pnlTitleBlock.PerformLayout();
            this.pnlStatistics.ResumeLayout(false);
            this.tlpStats.ResumeLayout(false);
            this.pnlTotalCard.ResumeLayout(false);
            this.pnlTotalCard.PerformLayout();
            this.pnlActiveCard.ResumeLayout(false);
            this.pnlActiveCard.PerformLayout();
            this.pnlUnavailableCard.ResumeLayout(false);
            this.pnlUnavailableCard.PerformLayout();
            this.pnlStatusTabs.ResumeLayout(false);
            this.flpTabs.ResumeLayout(false);
            this.pnlFilterBar.ResumeLayout(false);
            this.pnlFilterBar.PerformLayout();
            this.flpSearchLeft.ResumeLayout(false);
            this.flpSearchLeft.PerformLayout();
            this.flpSortRight.ResumeLayout(false);
            this.flpSortRight.PerformLayout();
            this.pnlCardsHost.ResumeLayout(false);
            this.pnlEmptyState.ResumeLayout(false);
            this.tlpEmptyCenter.ResumeLayout(false);
            this.pnlEmptyCard.ResumeLayout(false);
            this.pnlEmptyCard.PerformLayout();
            this.flpEmptyActions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.TableLayoutPanel tlpHeader;
        private System.Windows.Forms.Panel pnlTitleBlock;
        private System.Windows.Forms.Panel pnlHeaderHeart;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Button btnExploreListings;
        private System.Windows.Forms.Panel pnlStatistics;
        private System.Windows.Forms.TableLayoutPanel tlpStats;
        private System.Windows.Forms.Panel pnlTotalCard;
        private System.Windows.Forms.Label lblTotalCaption;
        private System.Windows.Forms.Label lblTotalFavorites;
        private System.Windows.Forms.Panel pnlActiveCard;
        private System.Windows.Forms.Label lblActiveCaption;
        private System.Windows.Forms.Label lblActiveFavorites;
        private System.Windows.Forms.Panel pnlUnavailableCard;
        private System.Windows.Forms.Label lblUnavailableCaption;
        private System.Windows.Forms.Label lblUnavailableFavorites;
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
        private System.Windows.Forms.Panel pnlCardsHost;
        private System.Windows.Forms.FlowLayoutPanel flpFavorites;
        private System.Windows.Forms.Panel pnlEmptyState;
        private System.Windows.Forms.TableLayoutPanel tlpEmptyCenter;
        private System.Windows.Forms.Panel pnlEmptyCard;
        private System.Windows.Forms.Panel pnlEmptyHeart;
        private System.Windows.Forms.Label lblEmptyTitle;
        private System.Windows.Forms.Label lblEmptyDescription;
        private System.Windows.Forms.FlowLayoutPanel flpEmptyActions;
        private System.Windows.Forms.Button btnEmptyExplore;
        private System.Windows.Forms.Button btnEmptyClearFilters;
    }
}
