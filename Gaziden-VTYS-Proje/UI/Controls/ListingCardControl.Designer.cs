namespace Gaziden_VTYS_Proje.UI.Controls
{
    partial class ListingCardControl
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
            if (disposing && (components != null))
            {
                components.Dispose();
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
            this.pnlImageHost = new System.Windows.Forms.Panel();
            this.picVehicle = new System.Windows.Forms.PictureBox();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.pnlCardTopRow = new System.Windows.Forms.Panel();
            this.btnFavorite = new System.Windows.Forms.Button();
            this.lblVehicleName = new System.Windows.Forms.Label();
            this.lblListingTitle = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.tlpSpecs = new System.Windows.Forms.TableLayoutPanel();
            this.lblModelYear = new System.Windows.Forms.Label();
            this.lblMileage = new System.Windows.Forms.Label();
            this.lblFuelType = new System.Windows.Forms.Label();
            this.lblTransmission = new System.Windows.Forms.Label();
            this.pnlFooterDivider = new System.Windows.Forms.Panel();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lblCity = new System.Windows.Forms.Label();
            this.lblListingDate = new System.Windows.Forms.Label();
            this.pnlImageHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picVehicle)).BeginInit();
            this.pnlBody.SuspendLayout();
            this.pnlCardTopRow.SuspendLayout();
            this.tlpSpecs.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlImageHost
            // 
            this.pnlImageHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.pnlImageHost.Controls.Add(this.picVehicle);
            this.pnlImageHost.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlImageHost.Location = new System.Drawing.Point(1, 1);
            this.pnlImageHost.Name = "pnlImageHost";
            this.pnlImageHost.Size = new System.Drawing.Size(260, 126);
            this.pnlImageHost.TabIndex = 0;
            // 
            // picVehicle
            // 
            this.picVehicle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.picVehicle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picVehicle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picVehicle.Location = new System.Drawing.Point(0, 0);
            this.picVehicle.Name = "picVehicle";
            this.picVehicle.Size = new System.Drawing.Size(260, 126);
            this.picVehicle.TabIndex = 0;
            this.picVehicle.TabStop = false;
            this.picVehicle.Paint += new System.Windows.Forms.PaintEventHandler(this.PicVehicle_Paint);
            // 
            // pnlBody
            // 
            this.pnlBody.BackColor = System.Drawing.Color.White;
            this.pnlBody.Controls.Add(this.pnlFooter);
            this.pnlBody.Controls.Add(this.pnlFooterDivider);
            this.pnlBody.Controls.Add(this.tlpSpecs);
            this.pnlBody.Controls.Add(this.lblPrice);
            this.pnlBody.Controls.Add(this.lblListingTitle);
            this.pnlBody.Controls.Add(this.pnlCardTopRow);
            this.pnlBody.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(1, 127);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(14, 8, 14, 10);
            this.pnlBody.Size = new System.Drawing.Size(260, 194);
            this.pnlBody.TabIndex = 1;
            // 
            // pnlCardTopRow
            // 
            this.pnlCardTopRow.Controls.Add(this.lblVehicleName);
            this.pnlCardTopRow.Controls.Add(this.btnFavorite);
            this.pnlCardTopRow.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCardTopRow.Location = new System.Drawing.Point(14, 8);
            this.pnlCardTopRow.Name = "pnlCardTopRow";
            this.pnlCardTopRow.Size = new System.Drawing.Size(232, 26);
            this.pnlCardTopRow.TabIndex = 0;
            // 
            // btnFavorite
            // 
            this.btnFavorite.BackColor = System.Drawing.Color.White;
            this.btnFavorite.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFavorite.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnFavorite.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnFavorite.FlatAppearance.BorderSize = 1;
            this.btnFavorite.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnFavorite.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFavorite.Location = new System.Drawing.Point(204, 0);
            this.btnFavorite.Name = "btnFavorite";
            this.btnFavorite.Size = new System.Drawing.Size(28, 26);
            this.btnFavorite.TabIndex = 1;
            this.btnFavorite.TabStop = false;
            this.btnFavorite.UseVisualStyleBackColor = false;
            this.btnFavorite.Click += new System.EventHandler(this.BtnFavorite_Click);
            this.btnFavorite.Paint += new System.Windows.Forms.PaintEventHandler(this.BtnFavorite_Paint);
            // 
            // lblVehicleName
            // 
            this.lblVehicleName.AutoEllipsis = true;
            this.lblVehicleName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblVehicleName.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblVehicleName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblVehicleName.Location = new System.Drawing.Point(0, 0);
            this.lblVehicleName.Name = "lblVehicleName";
            this.lblVehicleName.Size = new System.Drawing.Size(204, 26);
            this.lblVehicleName.TabIndex = 0;
            this.lblVehicleName.Text = "Marka Model";
            this.lblVehicleName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblListingTitle
            // 
            this.lblListingTitle.AutoEllipsis = true;
            this.lblListingTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblListingTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblListingTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblListingTitle.Location = new System.Drawing.Point(14, 27);
            this.lblListingTitle.Name = "lblListingTitle";
            this.lblListingTitle.Padding = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.lblListingTitle.Size = new System.Drawing.Size(232, 40);
            this.lblListingTitle.TabIndex = 1;
            this.lblListingTitle.Text = "Örnek İlan Başlığı";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoEllipsis = true;
            this.lblPrice.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblPrice.Location = new System.Drawing.Point(14, 67);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Padding = new System.Windows.Forms.Padding(0, 2, 0, 4);
            this.lblPrice.Size = new System.Drawing.Size(232, 32);
            this.lblPrice.TabIndex = 2;
            this.lblPrice.Text = "1.150.000 TL";
            // 
            // tlpSpecs
            // 
            this.tlpSpecs.ColumnCount = 2;
            this.tlpSpecs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 46F));
            this.tlpSpecs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 54F));
            this.tlpSpecs.Controls.Add(this.lblModelYear, 0, 0);
            this.tlpSpecs.Controls.Add(this.lblMileage, 1, 0);
            this.tlpSpecs.Controls.Add(this.lblFuelType, 0, 1);
            this.tlpSpecs.Controls.Add(this.lblTransmission, 1, 1);
            this.tlpSpecs.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpSpecs.Location = new System.Drawing.Point(14, 99);
            this.tlpSpecs.Name = "tlpSpecs";
            this.tlpSpecs.RowCount = 2;
            this.tlpSpecs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSpecs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSpecs.Size = new System.Drawing.Size(232, 46);
            this.tlpSpecs.TabIndex = 3;
            // 
            // lblModelYear
            // 
            this.lblModelYear.AutoEllipsis = true;
            this.lblModelYear.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblModelYear.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblModelYear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblModelYear.Location = new System.Drawing.Point(0, 0);
            this.lblModelYear.Margin = new System.Windows.Forms.Padding(0);
            this.lblModelYear.Name = "lblModelYear";
            this.lblModelYear.Size = new System.Drawing.Size(106, 23);
            this.lblModelYear.TabIndex = 0;
            this.lblModelYear.Text = "2021";
            this.lblModelYear.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMileage
            // 
            this.lblMileage.AutoEllipsis = true;
            this.lblMileage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMileage.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMileage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblMileage.Location = new System.Drawing.Point(106, 0);
            this.lblMileage.Margin = new System.Windows.Forms.Padding(0);
            this.lblMileage.Name = "lblMileage";
            this.lblMileage.Size = new System.Drawing.Size(126, 23);
            this.lblMileage.TabIndex = 1;
            this.lblMileage.Text = "65.000 km";
            this.lblMileage.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblFuelType
            // 
            this.lblFuelType.AutoEllipsis = true;
            this.lblFuelType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFuelType.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblFuelType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblFuelType.Location = new System.Drawing.Point(0, 23);
            this.lblFuelType.Margin = new System.Windows.Forms.Padding(0);
            this.lblFuelType.Name = "lblFuelType";
            this.lblFuelType.Size = new System.Drawing.Size(106, 23);
            this.lblFuelType.TabIndex = 2;
            this.lblFuelType.Text = "Benzin";
            this.lblFuelType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFuelType.UseMnemonic = false;
            // 
            // lblTransmission
            // 
            this.lblTransmission.AutoEllipsis = true;
            this.lblTransmission.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTransmission.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTransmission.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblTransmission.Location = new System.Drawing.Point(106, 23);
            this.lblTransmission.Margin = new System.Windows.Forms.Padding(0);
            this.lblTransmission.Name = "lblTransmission";
            this.lblTransmission.Size = new System.Drawing.Size(126, 23);
            this.lblTransmission.TabIndex = 3;
            this.lblTransmission.Text = "Otomatik";
            this.lblTransmission.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlFooterDivider
            // 
            this.pnlFooterDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.pnlFooterDivider.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooterDivider.Location = new System.Drawing.Point(14, 159);
            this.pnlFooterDivider.Name = "pnlFooterDivider";
            this.pnlFooterDivider.Size = new System.Drawing.Size(232, 1);
            this.pnlFooterDivider.TabIndex = 4;
            // 
            // pnlFooter
            // 
            this.pnlFooter.Controls.Add(this.lblListingDate);
            this.pnlFooter.Controls.Add(this.lblCity);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(14, 160);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.pnlFooter.Size = new System.Drawing.Size(232, 24);
            this.pnlFooter.TabIndex = 5;
            // 
            // lblCity
            // 
            this.lblCity.AutoEllipsis = true;
            this.lblCity.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblCity.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblCity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblCity.Location = new System.Drawing.Point(0, 6);
            this.lblCity.Name = "lblCity";
            this.lblCity.Size = new System.Drawing.Size(124, 18);
            this.lblCity.TabIndex = 0;
            this.lblCity.Text = "Ankara";
            this.lblCity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblListingDate
            // 
            this.lblListingDate.AutoEllipsis = true;
            this.lblListingDate.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblListingDate.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblListingDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblListingDate.Location = new System.Drawing.Point(132, 6);
            this.lblListingDate.Name = "lblListingDate";
            this.lblListingDate.Size = new System.Drawing.Size(100, 18);
            this.lblListingDate.TabIndex = 1;
            this.lblListingDate.Text = "12.12.2026";
            this.lblListingDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // ListingCardControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlImageHost);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.Name = "ListingCardControl";
            this.Padding = new System.Windows.Forms.Padding(1);
            this.Size = new System.Drawing.Size(262, 322);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.ListingCardControl_Paint);
            this.pnlImageHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picVehicle)).EndInit();
            this.pnlBody.ResumeLayout(false);
            this.pnlCardTopRow.ResumeLayout(false);
            this.tlpSpecs.ResumeLayout(false);
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlImageHost;
        private System.Windows.Forms.Button btnFavorite;
        private System.Windows.Forms.PictureBox picVehicle;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Panel pnlCardTopRow;
        private System.Windows.Forms.Label lblVehicleName;
        private System.Windows.Forms.Label lblListingTitle;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TableLayoutPanel tlpSpecs;
        private System.Windows.Forms.Label lblModelYear;
        private System.Windows.Forms.Label lblMileage;
        private System.Windows.Forms.Label lblFuelType;
        private System.Windows.Forms.Label lblTransmission;
        private System.Windows.Forms.Panel pnlFooterDivider;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblCity;
        private System.Windows.Forms.Label lblListingDate;
    }
}
