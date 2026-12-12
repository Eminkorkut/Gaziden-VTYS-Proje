namespace Gaziden_VTYS_Proje
{
    partial class ListingDetailForm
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
                ClearThumbnails();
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.tlpHeader = new System.Windows.Forms.TableLayoutPanel();
            this.btnBack = new System.Windows.Forms.Button();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.pnlHeaderBrand = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.pnlBrandIcon = new System.Windows.Forms.Panel();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.tlpMainSections = new System.Windows.Forms.TableLayoutPanel();
            this.pnlListingHeader = new System.Windows.Forms.Panel();
            this.tlpListingHeaderRow = new System.Windows.Forms.TableLayoutPanel();
            this.tlpTitleStack = new System.Windows.Forms.TableLayoutPanel();
            this.lblListingTitle = new System.Windows.Forms.Label();
            this.lblVehicleSubtitle = new System.Windows.Forms.Label();
            this.flpHeaderMeta = new System.Windows.Forms.FlowLayoutPanel();
            this.lblLocation = new System.Windows.Forms.Label();
            this.lblListingId = new System.Windows.Forms.Label();
            this.lblListingDate = new System.Windows.Forms.Label();
            this.btnFavorite = new System.Windows.Forms.Button();
            this.tlpHero = new System.Windows.Forms.TableLayoutPanel();
            this.pnlGallery = new System.Windows.Forms.Panel();
            this.flpThumbnails = new System.Windows.Forms.FlowLayoutPanel();
            this.tlpGalleryNav = new System.Windows.Forms.TableLayoutPanel();
            this.btnPreviousImage = new System.Windows.Forms.Button();
            this.lblImageCounter = new System.Windows.Forms.Label();
            this.btnNextImage = new System.Windows.Forms.Button();
            this.picMainVehicle = new System.Windows.Forms.PictureBox();
            this.tlpRightColumn = new System.Windows.Forms.TableLayoutPanel();
            this.pnlPriceInfo = new System.Windows.Forms.Panel();
            this.tlpQuickInfo = new System.Windows.Forms.TableLayoutPanel();
            this.pnlPriceDivider = new System.Windows.Forms.Panel();
            this.lblPrice = new System.Windows.Forms.Label();
            this.pnlSeller = new System.Windows.Forms.Panel();
            this.btnShowPhone = new System.Windows.Forms.Button();
            this.lblSellerPhone = new System.Windows.Forms.Label();
            this.tlpSellerProfile = new System.Windows.Forms.TableLayoutPanel();
            this.pnlSellerAvatar = new System.Windows.Forms.Panel();
            this.tlpSellerText = new System.Windows.Forms.TableLayoutPanel();
            this.lblSellerName = new System.Windows.Forms.Label();
            this.lblSellerType = new System.Windows.Forms.Label();
            this.lblMembershipDate = new System.Windows.Forms.Label();
            this.lblSellerHeader = new System.Windows.Forms.Label();
            this.pnlSpecifications = new System.Windows.Forms.Panel();
            this.tlpSpecifications = new System.Windows.Forms.TableLayoutPanel();
            this.lblSpecsHeader = new System.Windows.Forms.Label();
            this.pnlDescription = new System.Windows.Forms.Panel();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblDescHeader = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.tlpHeader.SuspendLayout();
            this.pnlHeaderBrand.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.tlpMainSections.SuspendLayout();
            this.pnlListingHeader.SuspendLayout();
            this.tlpListingHeaderRow.SuspendLayout();
            this.tlpTitleStack.SuspendLayout();
            this.flpHeaderMeta.SuspendLayout();
            this.tlpHero.SuspendLayout();
            this.pnlGallery.SuspendLayout();
            this.tlpGalleryNav.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMainVehicle)).BeginInit();
            this.tlpRightColumn.SuspendLayout();
            this.pnlPriceInfo.SuspendLayout();
            this.pnlSeller.SuspendLayout();
            this.tlpSellerProfile.SuspendLayout();
            this.tlpSellerText.SuspendLayout();
            this.pnlSpecifications.SuspendLayout();
            this.pnlDescription.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(0)))));
            this.pnlHeader.Controls.Add(this.tlpHeader);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.pnlHeader.Size = new System.Drawing.Size(1280, 62);
            this.pnlHeader.TabIndex = 0;
            // 
            // tlpHeader
            // 
            this.tlpHeader.ColumnCount = 3;
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.tlpHeader.Controls.Add(this.btnBack, 0, 0);
            this.tlpHeader.Controls.Add(this.lblHeaderTitle, 1, 0);
            this.tlpHeader.Controls.Add(this.pnlHeaderBrand, 2, 0);
            this.tlpHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpHeader.Location = new System.Drawing.Point(20, 10);
            this.tlpHeader.Margin = new System.Windows.Forms.Padding(0);
            this.tlpHeader.Name = "tlpHeader";
            this.tlpHeader.RowCount = 1;
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeader.Size = new System.Drawing.Size(1240, 42);
            this.tlpHeader.TabIndex = 0;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(69)))), ((int)(((byte)(90)))));
            this.btnBack.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(56)))), ((int)(((byte)(74)))));
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(0, 2);
            this.btnBack.Margin = new System.Windows.Forms.Padding(0, 2, 12, 2);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(128, 38);
            this.btnBack.TabIndex = 0;
            this.btnBack.Text = "← Geri Dön";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.BtnBack_Click);
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblHeaderTitle.Location = new System.Drawing.Point(144, 0);
            this.lblHeaderTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(912, 42);
            this.lblHeaderTitle.TabIndex = 1;
            this.lblHeaderTitle.Text = "İlan Detayları";
            this.lblHeaderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlHeaderBrand
            // 
            this.pnlHeaderBrand.Controls.Add(this.lblBrand);
            this.pnlHeaderBrand.Controls.Add(this.pnlBrandIcon);
            this.pnlHeaderBrand.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeaderBrand.Location = new System.Drawing.Point(1060, 0);
            this.pnlHeaderBrand.Margin = new System.Windows.Forms.Padding(0);
            this.pnlHeaderBrand.Name = "pnlHeaderBrand";
            this.pnlHeaderBrand.Size = new System.Drawing.Size(180, 42);
            this.pnlHeaderBrand.TabIndex = 2;
            // 
            // lblBrand
            // 
            this.lblBrand.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblBrand.Location = new System.Drawing.Point(0, 0);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Padding = new System.Windows.Forms.Padding(0, 0, 6, 2);
            this.lblBrand.Size = new System.Drawing.Size(146, 42);
            this.lblBrand.TabIndex = 1;
            this.lblBrand.Text = "Gaziden";
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlBrandIcon
            // 
            this.pnlBrandIcon.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlBrandIcon.Location = new System.Drawing.Point(146, 0);
            this.pnlBrandIcon.Name = "pnlBrandIcon";
            this.pnlBrandIcon.Size = new System.Drawing.Size(34, 42);
            this.pnlBrandIcon.TabIndex = 0;
            this.pnlBrandIcon.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlBrandIcon_Paint);
            // 
            // pnlContent
            // 
            this.pnlContent.AutoScroll = true;
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlContent.Controls.Add(this.tlpMainSections);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 62);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(22, 18, 22, 24);
            this.pnlContent.Size = new System.Drawing.Size(1280, 788);
            this.pnlContent.TabIndex = 1;
            // 
            // tlpMainSections
            // 
            this.tlpMainSections.AutoSize = true;
            this.tlpMainSections.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpMainSections.ColumnCount = 1;
            this.tlpMainSections.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMainSections.Controls.Add(this.pnlListingHeader, 0, 0);
            this.tlpMainSections.Controls.Add(this.tlpHero, 0, 1);
            this.tlpMainSections.Controls.Add(this.pnlSpecifications, 0, 2);
            this.tlpMainSections.Controls.Add(this.pnlDescription, 0, 3);
            this.tlpMainSections.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpMainSections.Location = new System.Drawing.Point(22, 18);
            this.tlpMainSections.Margin = new System.Windows.Forms.Padding(0);
            this.tlpMainSections.Name = "tlpMainSections";
            this.tlpMainSections.RowCount = 4;
            this.tlpMainSections.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpMainSections.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpMainSections.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpMainSections.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpMainSections.Size = new System.Drawing.Size(1219, 962);
            this.tlpMainSections.TabIndex = 0;
            // 
            // pnlListingHeader
            // 
            this.pnlListingHeader.AutoSize = true;
            this.pnlListingHeader.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlListingHeader.BackColor = System.Drawing.Color.White;
            this.pnlListingHeader.Controls.Add(this.tlpListingHeaderRow);
            this.pnlListingHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlListingHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlListingHeader.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.pnlListingHeader.Name = "pnlListingHeader";
            this.pnlListingHeader.Padding = new System.Windows.Forms.Padding(20, 14, 20, 14);
            this.pnlListingHeader.Size = new System.Drawing.Size(1219, 126);
            this.pnlListingHeader.TabIndex = 0;
            this.pnlListingHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // tlpListingHeaderRow
            // 
            this.tlpListingHeaderRow.AutoSize = true;
            this.tlpListingHeaderRow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpListingHeaderRow.ColumnCount = 2;
            this.tlpListingHeaderRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpListingHeaderRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 196F));
            this.tlpListingHeaderRow.Controls.Add(this.tlpTitleStack, 0, 0);
            this.tlpListingHeaderRow.Controls.Add(this.btnFavorite, 1, 0);
            this.tlpListingHeaderRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpListingHeaderRow.Location = new System.Drawing.Point(20, 14);
            this.tlpListingHeaderRow.Margin = new System.Windows.Forms.Padding(0);
            this.tlpListingHeaderRow.Name = "tlpListingHeaderRow";
            this.tlpListingHeaderRow.RowCount = 1;
            this.tlpListingHeaderRow.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpListingHeaderRow.Size = new System.Drawing.Size(1179, 98);
            this.tlpListingHeaderRow.TabIndex = 0;
            // 
            // tlpTitleStack
            // 
            this.tlpTitleStack.AutoSize = true;
            this.tlpTitleStack.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpTitleStack.ColumnCount = 1;
            this.tlpTitleStack.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTitleStack.Controls.Add(this.lblListingTitle, 0, 0);
            this.tlpTitleStack.Controls.Add(this.lblVehicleSubtitle, 0, 1);
            this.tlpTitleStack.Controls.Add(this.flpHeaderMeta, 0, 2);
            this.tlpTitleStack.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTitleStack.Location = new System.Drawing.Point(0, 0);
            this.tlpTitleStack.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.tlpTitleStack.Name = "tlpTitleStack";
            this.tlpTitleStack.RowCount = 3;
            this.tlpTitleStack.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpTitleStack.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpTitleStack.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpTitleStack.Size = new System.Drawing.Size(969, 98);
            this.tlpTitleStack.TabIndex = 0;
            // 
            // lblListingTitle
            // 
            this.lblListingTitle.AutoSize = true;
            this.lblListingTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblListingTitle.Font = new System.Drawing.Font("Segoe UI", 15.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblListingTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblListingTitle.Location = new System.Drawing.Point(0, 0);
            this.lblListingTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.lblListingTitle.Name = "lblListingTitle";
            this.lblListingTitle.Size = new System.Drawing.Size(969, 30);
            this.lblListingTitle.TabIndex = 0;
            this.lblListingTitle.Text = "İlan Başlığı";
            // 
            // lblVehicleSubtitle
            // 
            this.lblVehicleSubtitle.AutoSize = true;
            this.lblVehicleSubtitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblVehicleSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblVehicleSubtitle.Location = new System.Drawing.Point(0, 32);
            this.lblVehicleSubtitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblVehicleSubtitle.Name = "lblVehicleSubtitle";
            this.lblVehicleSubtitle.Size = new System.Drawing.Size(97, 17);
            this.lblVehicleSubtitle.TabIndex = 1;
            this.lblVehicleSubtitle.Text = "Marka • Model";
            // 
            // flpHeaderMeta
            // 
            this.flpHeaderMeta.AutoSize = true;
            this.flpHeaderMeta.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpHeaderMeta.Controls.Add(this.lblLocation);
            this.flpHeaderMeta.Controls.Add(this.lblListingId);
            this.flpHeaderMeta.Controls.Add(this.lblListingDate);
            this.flpHeaderMeta.Location = new System.Drawing.Point(0, 53);
            this.flpHeaderMeta.Margin = new System.Windows.Forms.Padding(0);
            this.flpHeaderMeta.Name = "flpHeaderMeta";
            this.flpHeaderMeta.Size = new System.Drawing.Size(336, 15);
            this.flpHeaderMeta.TabIndex = 2;
            // 
            // lblLocation
            // 
            this.lblLocation.AutoSize = true;
            this.lblLocation.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblLocation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblLocation.Location = new System.Drawing.Point(0, 0);
            this.lblLocation.Margin = new System.Windows.Forms.Padding(0, 0, 18, 0);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Size = new System.Drawing.Size(100, 15);
            this.lblLocation.TabIndex = 0;
            this.lblLocation.Text = "Ankara / Çankaya";
            // 
            // lblListingId
            // 
            this.lblListingId.AutoSize = true;
            this.lblListingId.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblListingId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblListingId.Location = new System.Drawing.Point(118, 0);
            this.lblListingId.Margin = new System.Windows.Forms.Padding(0, 0, 18, 0);
            this.lblListingId.Name = "lblListingId";
            this.lblListingId.Size = new System.Drawing.Size(82, 15);
            this.lblListingId.TabIndex = 1;
            this.lblListingId.Text = "İlan No: #1001";
            // 
            // lblListingDate
            // 
            this.lblListingDate.AutoSize = true;
            this.lblListingDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblListingDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblListingDate.Location = new System.Drawing.Point(218, 0);
            this.lblListingDate.Margin = new System.Windows.Forms.Padding(0);
            this.lblListingDate.Name = "lblListingDate";
            this.lblListingDate.Size = new System.Drawing.Size(118, 15);
            this.lblListingDate.TabIndex = 2;
            this.lblListingDate.Text = "İlan Tarihi: 12.12.2026";
            // 
            // btnFavorite
            // 
            this.btnFavorite.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFavorite.BackColor = System.Drawing.Color.White;
            this.btnFavorite.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFavorite.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnFavorite.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFavorite.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnFavorite.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnFavorite.Location = new System.Drawing.Point(989, 8);
            this.btnFavorite.Margin = new System.Windows.Forms.Padding(6, 8, 0, 0);
            this.btnFavorite.Name = "btnFavorite";
            this.btnFavorite.Padding = new System.Windows.Forms.Padding(30, 0, 8, 0);
            this.btnFavorite.Size = new System.Drawing.Size(190, 40);
            this.btnFavorite.TabIndex = 1;
            this.btnFavorite.Text = "Favoriye Ekle";
            this.btnFavorite.UseVisualStyleBackColor = false;
            this.btnFavorite.Click += new System.EventHandler(this.BtnFavorite_Click);
            this.btnFavorite.Paint += new System.Windows.Forms.PaintEventHandler(this.BtnFavorite_Paint);
            // 
            // tlpHero
            // 
            this.tlpHero.AutoSize = true;
            this.tlpHero.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpHero.ColumnCount = 2;
            this.tlpHero.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.tlpHero.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.tlpHero.Controls.Add(this.pnlGallery, 0, 0);
            this.tlpHero.Controls.Add(this.tlpRightColumn, 1, 0);
            this.tlpHero.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpHero.Location = new System.Drawing.Point(0, 140);
            this.tlpHero.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.tlpHero.Name = "tlpHero";
            this.tlpHero.RowCount = 1;
            this.tlpHero.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpHero.Size = new System.Drawing.Size(1219, 540);
            this.tlpHero.TabIndex = 1;
            // 
            // pnlGallery
            // 
            this.pnlGallery.BackColor = System.Drawing.Color.White;
            this.pnlGallery.Controls.Add(this.flpThumbnails);
            this.pnlGallery.Controls.Add(this.tlpGalleryNav);
            this.pnlGallery.Controls.Add(this.picMainVehicle);
            this.pnlGallery.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGallery.Location = new System.Drawing.Point(0, 0);
            this.pnlGallery.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnlGallery.MinimumSize = new System.Drawing.Size(420, 520);
            this.pnlGallery.Name = "pnlGallery";
            this.pnlGallery.Padding = new System.Windows.Forms.Padding(16);
            this.pnlGallery.Size = new System.Drawing.Size(741, 540);
            this.pnlGallery.TabIndex = 0;
            this.pnlGallery.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // flpThumbnails
            // 
            this.flpThumbnails.AutoScroll = true;
            this.flpThumbnails.BackColor = System.Drawing.Color.White;
            this.flpThumbnails.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpThumbnails.Location = new System.Drawing.Point(16, 430);
            this.flpThumbnails.Name = "flpThumbnails";
            this.flpThumbnails.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.flpThumbnails.Size = new System.Drawing.Size(709, 88);
            this.flpThumbnails.TabIndex = 2;
            this.flpThumbnails.WrapContents = false;
            // 
            // tlpGalleryNav
            // 
            this.tlpGalleryNav.ColumnCount = 3;
            this.tlpGalleryNav.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 124F));
            this.tlpGalleryNav.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpGalleryNav.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 124F));
            this.tlpGalleryNav.Controls.Add(this.btnPreviousImage, 0, 0);
            this.tlpGalleryNav.Controls.Add(this.lblImageCounter, 1, 0);
            this.tlpGalleryNav.Controls.Add(this.btnNextImage, 2, 0);
            this.tlpGalleryNav.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpGalleryNav.Location = new System.Drawing.Point(16, 376);
            this.tlpGalleryNav.Name = "tlpGalleryNav";
            this.tlpGalleryNav.Padding = new System.Windows.Forms.Padding(0, 10, 0, 10);
            this.tlpGalleryNav.RowCount = 1;
            this.tlpGalleryNav.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpGalleryNav.Size = new System.Drawing.Size(709, 54);
            this.tlpGalleryNav.TabIndex = 1;
            // 
            // btnPreviousImage
            // 
            this.btnPreviousImage.BackColor = System.Drawing.Color.White;
            this.btnPreviousImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPreviousImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPreviousImage.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnPreviousImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPreviousImage.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnPreviousImage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnPreviousImage.Location = new System.Drawing.Point(0, 10);
            this.btnPreviousImage.Margin = new System.Windows.Forms.Padding(0);
            this.btnPreviousImage.Name = "btnPreviousImage";
            this.btnPreviousImage.Size = new System.Drawing.Size(124, 34);
            this.btnPreviousImage.TabIndex = 0;
            this.btnPreviousImage.Text = "◀ Önceki";
            this.btnPreviousImage.UseVisualStyleBackColor = false;
            this.btnPreviousImage.Click += new System.EventHandler(this.BtnPreviousImage_Click);
            // 
            // lblImageCounter
            // 
            this.lblImageCounter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblImageCounter.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblImageCounter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblImageCounter.Location = new System.Drawing.Point(127, 10);
            this.lblImageCounter.Name = "lblImageCounter";
            this.lblImageCounter.Size = new System.Drawing.Size(455, 34);
            this.lblImageCounter.TabIndex = 1;
            this.lblImageCounter.Text = "1 / 4";
            this.lblImageCounter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnNextImage
            // 
            this.btnNextImage.BackColor = System.Drawing.Color.White;
            this.btnNextImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNextImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnNextImage.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnNextImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNextImage.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnNextImage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnNextImage.Location = new System.Drawing.Point(585, 10);
            this.btnNextImage.Margin = new System.Windows.Forms.Padding(0);
            this.btnNextImage.Name = "btnNextImage";
            this.btnNextImage.Size = new System.Drawing.Size(124, 34);
            this.btnNextImage.TabIndex = 2;
            this.btnNextImage.Text = "Sonraki ▶";
            this.btnNextImage.UseVisualStyleBackColor = false;
            this.btnNextImage.Click += new System.EventHandler(this.BtnNextImage_Click);
            // 
            // picMainVehicle
            // 
            this.picMainVehicle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.picMainVehicle.Dock = System.Windows.Forms.DockStyle.Top;
            this.picMainVehicle.Location = new System.Drawing.Point(16, 16);
            this.picMainVehicle.Name = "picMainVehicle";
            this.picMainVehicle.Size = new System.Drawing.Size(709, 360);
            this.picMainVehicle.TabIndex = 0;
            this.picMainVehicle.TabStop = false;
            this.picMainVehicle.Paint += new System.Windows.Forms.PaintEventHandler(this.PicMainVehicle_Paint);
            // 
            // tlpRightColumn
            // 
            this.tlpRightColumn.AutoSize = true;
            this.tlpRightColumn.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpRightColumn.ColumnCount = 1;
            this.tlpRightColumn.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRightColumn.Controls.Add(this.pnlPriceInfo, 0, 0);
            this.tlpRightColumn.Controls.Add(this.pnlSeller, 0, 1);
            this.tlpRightColumn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRightColumn.Location = new System.Drawing.Point(755, 0);
            this.tlpRightColumn.Margin = new System.Windows.Forms.Padding(0);
            this.tlpRightColumn.Name = "tlpRightColumn";
            this.tlpRightColumn.RowCount = 2;
            this.tlpRightColumn.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpRightColumn.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpRightColumn.Size = new System.Drawing.Size(464, 540);
            this.tlpRightColumn.TabIndex = 1;
            // 
            // pnlPriceInfo
            // 
            this.pnlPriceInfo.AutoSize = true;
            this.pnlPriceInfo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlPriceInfo.BackColor = System.Drawing.Color.White;
            this.pnlPriceInfo.Controls.Add(this.tlpQuickInfo);
            this.pnlPriceInfo.Controls.Add(this.pnlPriceDivider);
            this.pnlPriceInfo.Controls.Add(this.lblPrice);
            this.pnlPriceInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPriceInfo.Location = new System.Drawing.Point(0, 0);
            this.pnlPriceInfo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.pnlPriceInfo.Name = "pnlPriceInfo";
            this.pnlPriceInfo.Padding = new System.Windows.Forms.Padding(18, 16, 18, 14);
            this.pnlPriceInfo.Size = new System.Drawing.Size(464, 85);
            this.pnlPriceInfo.TabIndex = 0;
            this.pnlPriceInfo.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // tlpQuickInfo
            // 
            this.tlpQuickInfo.AutoSize = true;
            this.tlpQuickInfo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpQuickInfo.ColumnCount = 2;
            this.tlpQuickInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44F));
            this.tlpQuickInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 56F));
            this.tlpQuickInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpQuickInfo.Location = new System.Drawing.Point(18, 63);
            this.tlpQuickInfo.Name = "tlpQuickInfo";
            this.tlpQuickInfo.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.tlpQuickInfo.RowCount = 1;
            this.tlpQuickInfo.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpQuickInfo.Size = new System.Drawing.Size(428, 8);
            this.tlpQuickInfo.TabIndex = 2;
            // 
            // pnlPriceDivider
            // 
            this.pnlPriceDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.pnlPriceDivider.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPriceDivider.Location = new System.Drawing.Point(18, 62);
            this.pnlPriceDivider.Name = "pnlPriceDivider";
            this.pnlPriceDivider.Size = new System.Drawing.Size(428, 1);
            this.pnlPriceDivider.TabIndex = 1;
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblPrice.Location = new System.Drawing.Point(18, 16);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.lblPrice.Size = new System.Drawing.Size(183, 46);
            this.lblPrice.TabIndex = 0;
            this.lblPrice.Text = "1.150.000 TL";
            // 
            // pnlSeller
            // 
            this.pnlSeller.AutoSize = true;
            this.pnlSeller.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlSeller.BackColor = System.Drawing.Color.White;
            this.pnlSeller.Controls.Add(this.btnShowPhone);
            this.pnlSeller.Controls.Add(this.lblSellerPhone);
            this.pnlSeller.Controls.Add(this.tlpSellerProfile);
            this.pnlSeller.Controls.Add(this.lblSellerHeader);
            this.pnlSeller.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSeller.Location = new System.Drawing.Point(0, 99);
            this.pnlSeller.Margin = new System.Windows.Forms.Padding(0);
            this.pnlSeller.Name = "pnlSeller";
            this.pnlSeller.Padding = new System.Windows.Forms.Padding(18, 14, 18, 16);
            this.pnlSeller.Size = new System.Drawing.Size(464, 441);
            this.pnlSeller.TabIndex = 1;
            this.pnlSeller.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // btnShowPhone
            // 
            this.btnShowPhone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnShowPhone.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowPhone.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnShowPhone.FlatAppearance.BorderSize = 0;
            this.btnShowPhone.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(69)))), ((int)(((byte)(90)))));
            this.btnShowPhone.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(56)))), ((int)(((byte)(74)))));
            this.btnShowPhone.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowPhone.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnShowPhone.ForeColor = System.Drawing.Color.White;
            this.btnShowPhone.Location = new System.Drawing.Point(18, 128);
            this.btnShowPhone.Name = "btnShowPhone";
            this.btnShowPhone.Size = new System.Drawing.Size(428, 38);
            this.btnShowPhone.TabIndex = 3;
            this.btnShowPhone.Text = "Telefonu Göster";
            this.btnShowPhone.UseVisualStyleBackColor = false;
            this.btnShowPhone.Click += new System.EventHandler(this.BtnShowPhone_Click);
            // 
            // lblSellerPhone
            // 
            this.lblSellerPhone.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSellerPhone.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSellerPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblSellerPhone.Location = new System.Drawing.Point(18, 94);
            this.lblSellerPhone.Name = "lblSellerPhone";
            this.lblSellerPhone.Padding = new System.Windows.Forms.Padding(0, 8, 0, 8);
            this.lblSellerPhone.Size = new System.Drawing.Size(428, 34);
            this.lblSellerPhone.TabIndex = 2;
            this.lblSellerPhone.Text = "05XX XXX ** **";
            this.lblSellerPhone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tlpSellerProfile
            // 
            this.tlpSellerProfile.AutoSize = true;
            this.tlpSellerProfile.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpSellerProfile.ColumnCount = 2;
            this.tlpSellerProfile.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tlpSellerProfile.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSellerProfile.Controls.Add(this.pnlSellerAvatar, 0, 0);
            this.tlpSellerProfile.Controls.Add(this.tlpSellerText, 1, 0);
            this.tlpSellerProfile.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpSellerProfile.Location = new System.Drawing.Point(18, 41);
            this.tlpSellerProfile.Name = "tlpSellerProfile";
            this.tlpSellerProfile.RowCount = 1;
            this.tlpSellerProfile.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpSellerProfile.Size = new System.Drawing.Size(428, 53);
            this.tlpSellerProfile.TabIndex = 1;
            // 
            // pnlSellerAvatar
            // 
            this.pnlSellerAvatar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlSellerAvatar.Location = new System.Drawing.Point(0, 4);
            this.pnlSellerAvatar.Margin = new System.Windows.Forms.Padding(0, 4, 10, 4);
            this.pnlSellerAvatar.Name = "pnlSellerAvatar";
            this.pnlSellerAvatar.Size = new System.Drawing.Size(42, 42);
            this.pnlSellerAvatar.TabIndex = 0;
            this.pnlSellerAvatar.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlSellerAvatar_Paint);
            // 
            // tlpSellerText
            // 
            this.tlpSellerText.AutoSize = true;
            this.tlpSellerText.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpSellerText.ColumnCount = 1;
            this.tlpSellerText.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSellerText.Controls.Add(this.lblSellerName, 0, 0);
            this.tlpSellerText.Controls.Add(this.lblSellerType, 0, 1);
            this.tlpSellerText.Controls.Add(this.lblMembershipDate, 0, 2);
            this.tlpSellerText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSellerText.Location = new System.Drawing.Point(52, 0);
            this.tlpSellerText.Margin = new System.Windows.Forms.Padding(0);
            this.tlpSellerText.Name = "tlpSellerText";
            this.tlpSellerText.RowCount = 3;
            this.tlpSellerText.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpSellerText.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpSellerText.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpSellerText.Size = new System.Drawing.Size(376, 53);
            this.tlpSellerText.TabIndex = 1;
            // 
            // lblSellerName
            // 
            this.lblSellerName.AutoSize = true;
            this.lblSellerName.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSellerName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblSellerName.Location = new System.Drawing.Point(0, 0);
            this.lblSellerName.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.lblSellerName.Name = "lblSellerName";
            this.lblSellerName.Size = new System.Drawing.Size(69, 19);
            this.lblSellerName.TabIndex = 0;
            this.lblSellerName.Text = "Satıcı Adı";
            // 
            // lblSellerType
            // 
            this.lblSellerType.AutoSize = true;
            this.lblSellerType.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSellerType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblSellerType.Location = new System.Drawing.Point(0, 21);
            this.lblSellerType.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.lblSellerType.Name = "lblSellerType";
            this.lblSellerType.Size = new System.Drawing.Size(78, 15);
            this.lblSellerType.TabIndex = 1;
            this.lblSellerType.Text = "Bireysel Satıcı";
            // 
            // lblMembershipDate
            // 
            this.lblMembershipDate.AutoSize = true;
            this.lblMembershipDate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMembershipDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblMembershipDate.Location = new System.Drawing.Point(0, 38);
            this.lblMembershipDate.Margin = new System.Windows.Forms.Padding(0);
            this.lblMembershipDate.Name = "lblMembershipDate";
            this.lblMembershipDate.Size = new System.Drawing.Size(131, 15);
            this.lblMembershipDate.TabIndex = 2;
            this.lblMembershipDate.Text = "Üyelik Tarihi: 15.04.2022";
            // 
            // lblSellerHeader
            // 
            this.lblSellerHeader.AutoSize = true;
            this.lblSellerHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSellerHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSellerHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblSellerHeader.Location = new System.Drawing.Point(18, 14);
            this.lblSellerHeader.Name = "lblSellerHeader";
            this.lblSellerHeader.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.lblSellerHeader.Size = new System.Drawing.Size(96, 27);
            this.lblSellerHeader.TabIndex = 0;
            this.lblSellerHeader.Text = "Satıcı Bilgileri";
            // 
            // pnlSpecifications
            // 
            this.pnlSpecifications.AutoSize = true;
            this.pnlSpecifications.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlSpecifications.BackColor = System.Drawing.Color.White;
            this.pnlSpecifications.Controls.Add(this.tlpSpecifications);
            this.pnlSpecifications.Controls.Add(this.lblSpecsHeader);
            this.pnlSpecifications.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSpecifications.Location = new System.Drawing.Point(0, 694);
            this.pnlSpecifications.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.pnlSpecifications.Name = "pnlSpecifications";
            this.pnlSpecifications.Padding = new System.Windows.Forms.Padding(20, 16, 20, 18);
            this.pnlSpecifications.Size = new System.Drawing.Size(1219, 67);
            this.pnlSpecifications.TabIndex = 2;
            this.pnlSpecifications.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // tlpSpecifications
            // 
            this.tlpSpecifications.AutoSize = true;
            this.tlpSpecifications.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpSpecifications.ColumnCount = 3;
            this.tlpSpecifications.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpSpecifications.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpSpecifications.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334F));
            this.tlpSpecifications.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpSpecifications.Location = new System.Drawing.Point(20, 49);
            this.tlpSpecifications.Name = "tlpSpecifications";
            this.tlpSpecifications.RowCount = 1;
            this.tlpSpecifications.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpSpecifications.Size = new System.Drawing.Size(1179, 0);
            this.tlpSpecifications.TabIndex = 1;
            // 
            // lblSpecsHeader
            // 
            this.lblSpecsHeader.AutoSize = true;
            this.lblSpecsHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSpecsHeader.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSpecsHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblSpecsHeader.Location = new System.Drawing.Point(20, 16);
            this.lblSpecsHeader.Name = "lblSpecsHeader";
            this.lblSpecsHeader.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblSpecsHeader.Size = new System.Drawing.Size(132, 33);
            this.lblSpecsHeader.TabIndex = 0;
            this.lblSpecsHeader.Text = "Araç Özellikleri";
            // 
            // pnlDescription
            // 
            this.pnlDescription.AutoSize = true;
            this.pnlDescription.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlDescription.BackColor = System.Drawing.Color.White;
            this.pnlDescription.Controls.Add(this.txtDescription);
            this.pnlDescription.Controls.Add(this.lblDescHeader);
            this.pnlDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDescription.Location = new System.Drawing.Point(0, 775);
            this.pnlDescription.Margin = new System.Windows.Forms.Padding(0);
            this.pnlDescription.Name = "pnlDescription";
            this.pnlDescription.Padding = new System.Windows.Forms.Padding(20, 16, 20, 18);
            this.pnlDescription.Size = new System.Drawing.Size(1219, 187);
            this.pnlDescription.TabIndex = 3;
            this.pnlDescription.Paint += new System.Windows.Forms.PaintEventHandler(this.CardPanel_Paint);
            // 
            // txtDescription
            // 
            this.txtDescription.BackColor = System.Drawing.Color.White;
            this.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDescription.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtDescription.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.txtDescription.Location = new System.Drawing.Point(20, 49);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ReadOnly = true;
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Size = new System.Drawing.Size(1179, 120);
            this.txtDescription.TabIndex = 1;
            this.txtDescription.TabStop = false;
            // 
            // lblDescHeader
            // 
            this.lblDescHeader.AutoSize = true;
            this.lblDescHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDescHeader.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDescHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblDescHeader.Location = new System.Drawing.Point(20, 16);
            this.lblDescHeader.Name = "lblDescHeader";
            this.lblDescHeader.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblDescHeader.Size = new System.Drawing.Size(84, 33);
            this.lblDescHeader.TabIndex = 0;
            this.lblDescHeader.Text = "Açıklama";
            // 
            // ListingDetailForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1280, 850);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.MinimumSize = new System.Drawing.Size(1000, 650);
            this.Name = "ListingDetailForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Gaziden - İlan Detayları";
            this.pnlHeader.ResumeLayout(false);
            this.tlpHeader.ResumeLayout(false);
            this.pnlHeaderBrand.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.tlpMainSections.ResumeLayout(false);
            this.tlpMainSections.PerformLayout();
            this.pnlListingHeader.ResumeLayout(false);
            this.pnlListingHeader.PerformLayout();
            this.tlpListingHeaderRow.ResumeLayout(false);
            this.tlpListingHeaderRow.PerformLayout();
            this.tlpTitleStack.ResumeLayout(false);
            this.tlpTitleStack.PerformLayout();
            this.flpHeaderMeta.ResumeLayout(false);
            this.flpHeaderMeta.PerformLayout();
            this.tlpHero.ResumeLayout(false);
            this.tlpHero.PerformLayout();
            this.pnlGallery.ResumeLayout(false);
            this.tlpGalleryNav.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picMainVehicle)).EndInit();
            this.tlpRightColumn.ResumeLayout(false);
            this.tlpRightColumn.PerformLayout();
            this.pnlPriceInfo.ResumeLayout(false);
            this.pnlPriceInfo.PerformLayout();
            this.pnlSeller.ResumeLayout(false);
            this.pnlSeller.PerformLayout();
            this.tlpSellerProfile.ResumeLayout(false);
            this.tlpSellerProfile.PerformLayout();
            this.tlpSellerText.ResumeLayout(false);
            this.tlpSellerText.PerformLayout();
            this.pnlSpecifications.ResumeLayout(false);
            this.pnlSpecifications.PerformLayout();
            this.pnlDescription.ResumeLayout(false);
            this.pnlDescription.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.TableLayoutPanel tlpHeader;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Panel pnlHeaderBrand;
        private System.Windows.Forms.Panel pnlBrandIcon;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.TableLayoutPanel tlpMainSections;
        private System.Windows.Forms.Panel pnlListingHeader;
        private System.Windows.Forms.TableLayoutPanel tlpListingHeaderRow;
        private System.Windows.Forms.TableLayoutPanel tlpTitleStack;
        private System.Windows.Forms.Label lblListingTitle;
        private System.Windows.Forms.Label lblVehicleSubtitle;
        private System.Windows.Forms.FlowLayoutPanel flpHeaderMeta;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.Label lblListingId;
        private System.Windows.Forms.Label lblListingDate;
        private System.Windows.Forms.Button btnFavorite;
        private System.Windows.Forms.TableLayoutPanel tlpHero;
        private System.Windows.Forms.Panel pnlGallery;
        private System.Windows.Forms.PictureBox picMainVehicle;
        private System.Windows.Forms.TableLayoutPanel tlpGalleryNav;
        private System.Windows.Forms.Button btnPreviousImage;
        private System.Windows.Forms.Label lblImageCounter;
        private System.Windows.Forms.Button btnNextImage;
        private System.Windows.Forms.FlowLayoutPanel flpThumbnails;
        private System.Windows.Forms.TableLayoutPanel tlpRightColumn;
        private System.Windows.Forms.Panel pnlPriceInfo;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Panel pnlPriceDivider;
        private System.Windows.Forms.TableLayoutPanel tlpQuickInfo;
        private System.Windows.Forms.Panel pnlSeller;
        private System.Windows.Forms.Label lblSellerHeader;
        private System.Windows.Forms.TableLayoutPanel tlpSellerProfile;
        private System.Windows.Forms.Panel pnlSellerAvatar;
        private System.Windows.Forms.TableLayoutPanel tlpSellerText;
        private System.Windows.Forms.Label lblSellerName;
        private System.Windows.Forms.Label lblSellerType;
        private System.Windows.Forms.Label lblMembershipDate;
        private System.Windows.Forms.Label lblSellerPhone;
        private System.Windows.Forms.Button btnShowPhone;
        private System.Windows.Forms.Panel pnlSpecifications;
        private System.Windows.Forms.Label lblSpecsHeader;
        private System.Windows.Forms.TableLayoutPanel tlpSpecifications;
        private System.Windows.Forms.Panel pnlDescription;
        private System.Windows.Forms.Label lblDescHeader;
        private System.Windows.Forms.TextBox txtDescription;
    }
}
