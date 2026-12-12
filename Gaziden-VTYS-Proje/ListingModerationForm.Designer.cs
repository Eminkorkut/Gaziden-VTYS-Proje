namespace Gaziden_VTYS_Proje
{
    partial class ListingModerationForm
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.pnlSummary = new System.Windows.Forms.Panel();
            this.lblListingSummary = new System.Windows.Forms.Label();
            this.lblReasonCap = new System.Windows.Forms.Label();
            this.cmbReason = new System.Windows.Forms.ComboBox();
            this.lblNoteCap = new System.Windows.Forms.Label();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.lblCharCount = new System.Windows.Forms.Label();
            this.lblValidation = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnConfirm = new System.Windows.Forms.Button();

            this.pnlHeader.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.pnlSummary.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(255, 214, 0);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(524, 68);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblTitle.Location = new System.Drawing.Point(22, 10);
            this.lblTitle.Text = "İlanı Yayından Kaldır (Moderasyon)";

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblSubtitle.Location = new System.Drawing.Point(23, 38);
            this.lblSubtitle.Text = "İlan fiziksel olarak silinmez; normal kullanıcılara görünürlüğü kısıtlanır.";

            // pnlBody
            this.pnlBody.BackColor = System.Drawing.Color.White;
            this.pnlBody.Controls.Add(this.lblValidation);
            this.pnlBody.Controls.Add(this.lblCharCount);
            this.pnlBody.Controls.Add(this.txtNote);
            this.pnlBody.Controls.Add(this.lblNoteCap);
            this.pnlBody.Controls.Add(this.cmbReason);
            this.pnlBody.Controls.Add(this.lblReasonCap);
            this.pnlBody.Controls.Add(this.pnlSummary);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;

            // pnlSummary
            this.pnlSummary.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.pnlSummary.Controls.Add(this.lblListingSummary);
            this.pnlSummary.Location = new System.Drawing.Point(22, 16);
            this.pnlSummary.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.pnlSummary.Size = new System.Drawing.Size(480, 92);

            this.lblListingSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblListingSummary.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblListingSummary.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblListingSummary.Name = "lblListingSummary";

            this.lblReasonCap.AutoSize = true;
            this.lblReasonCap.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblReasonCap.Location = new System.Drawing.Point(22, 122);
            this.lblReasonCap.Text = "Moderasyon Nedeni *";

            this.cmbReason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReason.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbReason.Location = new System.Drawing.Point(22, 144);
            this.cmbReason.Name = "cmbReason";
            this.cmbReason.Size = new System.Drawing.Size(480, 24);
            this.cmbReason.TabIndex = 0;

            this.lblNoteCap.AutoSize = true;
            this.lblNoteCap.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblNoteCap.Location = new System.Drawing.Point(22, 182);
            this.lblNoteCap.Text = "Açıklama (Diğer seçeneğinde zorunlu)";

            this.txtNote.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNote.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.txtNote.Location = new System.Drawing.Point(22, 204);
            this.txtNote.MaxLength = 500;
            this.txtNote.Multiline = true;
            this.txtNote.Name = "txtNote";
            this.txtNote.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNote.Size = new System.Drawing.Size(480, 92);
            this.txtNote.TabIndex = 1;
            this.txtNote.TextChanged += new System.EventHandler(this.TxtNote_TextChanged);

            this.lblCharCount.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblCharCount.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblCharCount.Location = new System.Drawing.Point(380, 300);
            this.lblCharCount.Size = new System.Drawing.Size(122, 18);
            this.lblCharCount.Text = "0 / 500";
            this.lblCharCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblValidation.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblValidation.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.lblValidation.Location = new System.Drawing.Point(22, 302);
            this.lblValidation.Name = "lblValidation";
            this.lblValidation.Size = new System.Drawing.Size(356, 36);

            // pnlFooter
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.pnlFooter.Controls.Add(this.btnConfirm);
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Size = new System.Drawing.Size(524, 60);

            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(209, 213, 219);
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.btnCancel.Location = new System.Drawing.Point(230, 12);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(108, 36);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "Vazgeç";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.BtnCancel_Click);

            this.btnConfirm.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnConfirm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfirm.FlatAppearance.BorderSize = 0;
            this.btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirm.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold);
            this.btnConfirm.ForeColor = System.Drawing.Color.White;
            this.btnConfirm.Location = new System.Drawing.Point(348, 12);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(154, 36);
            this.btnConfirm.TabIndex = 2;
            this.btnConfirm.Text = "Yayından Kaldır";
            this.btnConfirm.UseVisualStyleBackColor = false;
            this.btnConfirm.Click += new System.EventHandler(this.BtnConfirm_Click);

            // ListingModerationForm
            this.AcceptButton = this.btnConfirm;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(524, 476);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ListingModerationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Gaziden - İlan Moderasyonu";

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlBody.ResumeLayout(false);
            this.pnlBody.PerformLayout();
            this.pnlSummary.ResumeLayout(false);
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Panel pnlSummary;
        private System.Windows.Forms.Label lblListingSummary;
        private System.Windows.Forms.Label lblReasonCap;
        private System.Windows.Forms.ComboBox cmbReason;
        private System.Windows.Forms.Label lblNoteCap;
        private System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.Label lblCharCount;
        private System.Windows.Forms.Label lblValidation;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnConfirm;
    }
}
