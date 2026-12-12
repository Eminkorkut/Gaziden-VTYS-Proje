namespace Gaziden_VTYS_Proje
{
    partial class EditListingForm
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

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        /// içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeEditComponents()
        {
            this.btnBackToListings = new System.Windows.Forms.Button();
            this.flpEditHeaderInfo = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblListingId = new System.Windows.Forms.Label();
            this.lblListingStatus = new System.Windows.Forms.Label();
            this.btnSaveChanges = new System.Windows.Forms.Button();
            this.pnlChangeSummary = new System.Windows.Forms.Panel();
            this.lblChangeSummaryHeader = new System.Windows.Forms.Label();
            this.lblChangeSummaryBody = new System.Windows.Forms.Label();
            this.flpEditHeaderInfo.SuspendLayout();
            this.pnlChangeSummary.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnBackToListings
            // 
            this.btnBackToListings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnBackToListings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBackToListings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnBackToListings.FlatAppearance.BorderSize = 0;
            this.btnBackToListings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackToListings.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnBackToListings.ForeColor = System.Drawing.Color.White;
            this.btnBackToListings.Margin = new System.Windows.Forms.Padding(0, 2, 12, 2);
            this.btnBackToListings.Name = "btnBackToListings";
            this.btnBackToListings.Size = new System.Drawing.Size(164, 38);
            this.btnBackToListings.TabIndex = 0;
            this.btnBackToListings.Text = "← İlanlarıma Dön";
            this.btnBackToListings.UseVisualStyleBackColor = false;
            this.btnBackToListings.Click += new System.EventHandler(this.BtnBackToListings_Click);
            // 
            // flpEditHeaderInfo
            // 
            this.flpEditHeaderInfo.Controls.Add(this.lblTitle);
            this.flpEditHeaderInfo.Controls.Add(this.lblListingId);
            this.flpEditHeaderInfo.Controls.Add(this.lblListingStatus);
            this.flpEditHeaderInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpEditHeaderInfo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.flpEditHeaderInfo.Name = "flpEditHeaderInfo";
            this.flpEditHeaderInfo.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.flpEditHeaderInfo.TabIndex = 1;
            this.flpEditHeaderInfo.WrapContents = false;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblTitle.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "İlanı Düzenle";
            // 
            // lblListingId
            // 
            this.lblListingId.AutoSize = true;
            this.lblListingId.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblListingId.Font = new System.Drawing.Font("Segoe UI Semibold", 8.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblListingId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(0)))));
            this.lblListingId.Margin = new System.Windows.Forms.Padding(0, 3, 8, 0);
            this.lblListingId.Name = "lblListingId";
            this.lblListingId.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
            this.lblListingId.Text = "İlan No: #0";
            // 
            // lblListingStatus
            // 
            this.lblListingStatus.AutoSize = true;
            this.lblListingStatus.BackColor = System.Drawing.Color.White;
            this.lblListingStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 8.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblListingStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.lblListingStatus.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.lblListingStatus.Name = "lblListingStatus";
            this.lblListingStatus.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
            this.lblListingStatus.Text = "Aktif";
            // 
            // btnSaveChanges
            // 
            this.btnSaveChanges.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(214)))), ((int)(((byte)(0)))));
            this.btnSaveChanges.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveChanges.FlatAppearance.BorderSize = 0;
            this.btnSaveChanges.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveChanges.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSaveChanges.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnSaveChanges.Margin = new System.Windows.Forms.Padding(10, 2, 0, 2);
            this.btnSaveChanges.Name = "btnSaveChanges";
            this.btnSaveChanges.Size = new System.Drawing.Size(186, 40);
            this.btnSaveChanges.TabIndex = 4;
            this.btnSaveChanges.Text = "Değişiklikleri Kaydet";
            this.btnSaveChanges.UseVisualStyleBackColor = false;
            this.btnSaveChanges.Visible = false;
            this.btnSaveChanges.Click += new System.EventHandler(this.BtnSaveChanges_Click);
            // 
            // pnlChangeSummary
            // 
            this.pnlChangeSummary.AutoSize = true;
            this.pnlChangeSummary.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlChangeSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlChangeSummary.Controls.Add(this.lblChangeSummaryBody);
            this.pnlChangeSummary.Controls.Add(this.lblChangeSummaryHeader);
            this.pnlChangeSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlChangeSummary.Margin = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.pnlChangeSummary.Name = "pnlChangeSummary";
            this.pnlChangeSummary.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.pnlChangeSummary.TabIndex = 4;
            // 
            // lblChangeSummaryHeader
            // 
            this.lblChangeSummaryHeader.AutoSize = true;
            this.lblChangeSummaryHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblChangeSummaryHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblChangeSummaryHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblChangeSummaryHeader.Name = "lblChangeSummaryHeader";
            this.lblChangeSummaryHeader.Padding = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.lblChangeSummaryHeader.Text = "Değişiklik Özeti";
            // 
            // lblChangeSummaryBody
            // 
            this.lblChangeSummaryBody.AutoSize = true;
            this.lblChangeSummaryBody.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblChangeSummaryBody.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblChangeSummaryBody.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblChangeSummaryBody.Name = "lblChangeSummaryBody";
            this.lblChangeSummaryBody.Text = "Henüz bir değişiklik yapılmadı.";
            // 
            // EditListingForm
            // 
            this.Name = "EditListingForm";
            this.Text = "Gaziden - İlanı Düzenle";
            this.flpEditHeaderInfo.ResumeLayout(false);
            this.flpEditHeaderInfo.PerformLayout();
            this.pnlChangeSummary.ResumeLayout(false);
            this.pnlChangeSummary.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button btnBackToListings;
        private System.Windows.Forms.FlowLayoutPanel flpEditHeaderInfo;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblListingId;
        private System.Windows.Forms.Label lblListingStatus;
        private System.Windows.Forms.Button btnSaveChanges;
        private System.Windows.Forms.Panel pnlChangeSummary;
        private System.Windows.Forms.Label lblChangeSummaryHeader;
        private System.Windows.Forms.Label lblChangeSummaryBody;
    }
}
