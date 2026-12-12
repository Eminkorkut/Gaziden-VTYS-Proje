using System;
using System.Globalization;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.UI.Theme;

namespace Gaziden_VTYS_Proje
{
    public partial class ListingModerationForm : Form
    {
        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        public string SelectedReason
        {
            get { return cmbReason.SelectedItem as string; }
        }

        public string ModerationNote
        {
            get { return (txtNote.Text ?? string.Empty).Trim(); }
        }

        public ListingModerationForm()
            : this(null, null)
        {
        }

        public ListingModerationForm(ListingPreviewModel listing, string sellerName)
        {
            InitializeComponent();
            ApplyTheme();
            PopulateReasons();
            BindSummary(listing, sellerName);
        }

        private void ApplyTheme()
        {
            BackColor = AppTheme.Surface;
            pnlHeader.BackColor = AppTheme.Primary;
            lblTitle.ForeColor = AppTheme.Dark;
            lblSubtitle.ForeColor = AppTheme.Dark;
            pnlSummary.BackColor = AppTheme.Background;
            lblValidation.ForeColor = AppTheme.Error;
            btnConfirm.BackColor = AppTheme.Error;
            btnConfirm.ForeColor = AppTheme.Surface;
            btnCancel.BackColor = AppTheme.Surface;
            btnCancel.ForeColor = AppTheme.Dark;
            btnCancel.FlatAppearance.BorderColor = AppTheme.Border;
        }

        private void PopulateReasons()
        {
            cmbReason.Items.Clear();
            cmbReason.Items.Add("Yanıltıcı ilan bilgisi");
            cmbReason.Items.Add("Uygunsuz içerik");
            cmbReason.Items.Add("Mükerrer ilan");
            cmbReason.Items.Add("Hatalı fiyat veya araç bilgisi");
            cmbReason.Items.Add("Platform kurallarına aykırılık");
            cmbReason.Items.Add("Diğer");
            cmbReason.SelectedIndex = 0;
        }

        private void BindSummary(ListingPreviewModel listing, string sellerName)
        {
            if (listing == null)
            {
                lblListingSummary.Text = "İlan özeti yüklenmedi.";
                return;
            }

            lblListingSummary.Text = string.Format(
                TrCulture,
                "İlan No: #{0}\r\nBaşlık: {1}\r\nSatıcı: {2}\r\nMevcut Durum: {3}  •  İşlem: Yönetici Kısıtlaması Uygula",
                listing.Id,
                listing.Title ?? string.Empty,
                string.IsNullOrWhiteSpace(sellerName) ? "Belirtilmemiş" : sellerName,
                listing.Status.ToTurkishText());
        }

        private void TxtNote_TextChanged(object sender, EventArgs e)
        {
            lblCharCount.Text = string.Format(TrCulture, "{0} / 500", txtNote.TextLength);
            if (!string.IsNullOrEmpty(lblValidation.Text))
            {
                lblValidation.Text = string.Empty;
            }
        }

        public bool ValidateAndConfirm()
        {
            lblValidation.Text = string.Empty;
            string reason = SelectedReason;
            string note = ModerationNote;

            if (string.IsNullOrWhiteSpace(reason))
            {
                lblValidation.Text = "Lütfen bir moderasyon nedeni seçin.";
                return false;
            }

            if (string.Equals(reason, "Diğer", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(note))
            {
                lblValidation.Text = "'Diğer' nedeni seçildiğinde açıklama girilmesi zorunludur.";
                txtNote.Focus();
                return false;
            }

            if (note.Length > 500)
            {
                lblValidation.Text = "Açıklama en fazla 500 karakter olabilir.";
                return false;
            }

            DialogResult = DialogResult.OK;
            return true;
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            if (ValidateAndConfirm())
            {
                Close();
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
