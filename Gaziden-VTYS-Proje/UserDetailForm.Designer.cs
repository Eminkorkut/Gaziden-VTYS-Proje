namespace Gaziden_VTYS_Proje
{
    partial class UserDetailForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altCellStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.pnlPersonalCard = new System.Windows.Forms.Panel();
            this.lblPersonalHeader = new System.Windows.Forms.Label();
            this.tlpPersonal = new System.Windows.Forms.TableLayoutPanel();
            this.tlpStats = new System.Windows.Forms.TableLayoutPanel();
            this.pnlListingsCard = new System.Windows.Forms.Panel();
            this.lblListingsHeader = new System.Windows.Forms.Label();
            this.lblEmptyListings = new System.Windows.Forms.Label();
            this.dgvUserListings = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVehicle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.pnlHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.pnlPersonalCard.SuspendLayout();
            this.pnlListingsCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUserListings)).BeginInit();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(255, 214, 0);
            this.pnlHeader.Controls.Add(this.btnClose);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(864, 68);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTitle.Location = new System.Drawing.Point(22, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Kullanıcı Detayları";

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblSubtitle.Location = new System.Drawing.Point(23, 38);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text = "Salt okunur hesap özeti ve platform faaliyetleri";

            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(746, 16);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(96, 36);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "Kapat";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.BtnClose_Click);

            // pnlBody
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.pnlBody.Controls.Add(this.pnlListingsCard);
            this.pnlBody.Controls.Add(this.tlpStats);
            this.pnlBody.Controls.Add(this.pnlPersonalCard);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            this.pnlBody.Name = "pnlBody";

            // pnlPersonalCard
            this.pnlPersonalCard.BackColor = System.Drawing.Color.White;
            this.pnlPersonalCard.Controls.Add(this.tlpPersonal);
            this.pnlPersonalCard.Controls.Add(this.lblPersonalHeader);
            this.pnlPersonalCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPersonalCard.Height = 176;
            this.pnlPersonalCard.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlPersonalCard.Name = "pnlPersonalCard";

            this.lblPersonalHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPersonalHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblPersonalHeader.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblPersonalHeader.Height = 28;
            this.lblPersonalHeader.Text = "Kişisel Bilgiler";

            this.tlpPersonal.ColumnCount = 4;
            this.tlpPersonal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18F));
            this.tlpPersonal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.tlpPersonal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18F));
            this.tlpPersonal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.tlpPersonal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPersonal.RowCount = 4;
            this.tlpPersonal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpPersonal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpPersonal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpPersonal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpPersonal.Name = "tlpPersonal";

            // tlpStats (5 stat cards)
            this.tlpStats.ColumnCount = 5;
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpStats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpStats.Height = 88;
            this.tlpStats.Padding = new System.Windows.Forms.Padding(0, 12, 0, 12);
            this.tlpStats.RowCount = 1;
            this.tlpStats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpStats.Name = "tlpStats";

            // pnlListingsCard
            this.pnlListingsCard.BackColor = System.Drawing.Color.White;
            this.pnlListingsCard.Controls.Add(this.lblEmptyListings);
            this.pnlListingsCard.Controls.Add(this.dgvUserListings);
            this.pnlListingsCard.Controls.Add(this.lblListingsHeader);
            this.pnlListingsCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlListingsCard.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlListingsCard.Name = "pnlListingsCard";

            this.lblListingsHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblListingsHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblListingsHeader.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblListingsHeader.Height = 30;
            this.lblListingsHeader.Text = "Kullanıcının İlanları";

            this.lblEmptyListings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmptyListings.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblEmptyListings.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblEmptyListings.Name = "lblEmptyListings";
            this.lblEmptyListings.Text = "Bu kullanıcıya ait ilan kaydı bulunmamaktadır.";
            this.lblEmptyListings.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEmptyListings.Visible = false;

            this.dgvUserListings.AllowUserToAddRows = false;
            this.dgvUserListings.AllowUserToDeleteRows = false;
            this.dgvUserListings.AllowUserToResizeRows = false;
            this.dgvUserListings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUserListings.BackgroundColor = System.Drawing.Color.White;
            this.dgvUserListings.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvUserListings.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvUserListings.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(31, 41, 55);
            headerStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 8.75F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            this.dgvUserListings.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvUserListings.ColumnHeadersHeight = 34;
            this.dgvUserListings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvUserListings.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colId, this.colTitle, this.colVehicle, this.colPrice, this.colDate, this.colStatus });
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(255, 247, 204);
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.dgvUserListings.DefaultCellStyle = cellStyle;
            altCellStyle.BackColor = System.Drawing.Color.FromArgb(249, 250, 251);
            this.dgvUserListings.AlternatingRowsDefaultCellStyle = altCellStyle;
            this.dgvUserListings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUserListings.EnableHeadersVisualStyles = false;
            this.dgvUserListings.GridColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.dgvUserListings.MultiSelect = false;
            this.dgvUserListings.Name = "dgvUserListings";
            this.dgvUserListings.ReadOnly = true;
            this.dgvUserListings.RowHeadersVisible = false;
            this.dgvUserListings.RowTemplate.Height = 34;
            this.dgvUserListings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.colId.FillWeight = 11F; this.colId.HeaderText = "İlan No"; this.colId.Name = "colId";
            this.colTitle.FillWeight = 33F; this.colTitle.HeaderText = "İlan Başlığı"; this.colTitle.Name = "colTitle";
            this.colVehicle.FillWeight = 20F; this.colVehicle.HeaderText = "Marka / Model"; this.colVehicle.Name = "colVehicle";
            this.colPrice.FillWeight = 14F; this.colPrice.HeaderText = "Fiyat"; this.colPrice.Name = "colPrice";
            this.colDate.FillWeight = 12F; this.colDate.HeaderText = "İlan Tarihi"; this.colDate.Name = "colDate";
            this.colStatus.FillWeight = 10F; this.colStatus.HeaderText = "Durum"; this.colStatus.Name = "colStatus";

            // UserDetailForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(864, 640);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(760, 560);
            this.Name = "UserDetailForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Gaziden - Kullanıcı Detayları";

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.pnlPersonalCard.ResumeLayout(false);
            this.pnlListingsCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUserListings)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Panel pnlPersonalCard;
        private System.Windows.Forms.Label lblPersonalHeader;
        private System.Windows.Forms.TableLayoutPanel tlpPersonal;
        private System.Windows.Forms.TableLayoutPanel tlpStats;
        private System.Windows.Forms.Panel pnlListingsCard;
        private System.Windows.Forms.Label lblListingsHeader;
        private System.Windows.Forms.Label lblEmptyListings;
        private System.Windows.Forms.DataGridView dgvUserListings;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehicle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
    }
}
