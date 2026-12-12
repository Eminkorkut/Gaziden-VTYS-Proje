using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.Data.Mock;
using Gaziden_VTYS_Proje.Helpers;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.UI.Theme;

namespace Gaziden_VTYS_Proje.UI.Controls
{
    public partial class ProfileControl : UserControl
    {
        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        private InMemoryUserStore _userStore;
        private InMemoryListingStore _listingStore;
        private InMemoryFavoriteStore _favoriteStore;
        private bool _isEditMode;
        private bool _isLoading;

        public event EventHandler<ListingStatus?> NavigateToMyListingsRequested;
        public event EventHandler NavigateToFavoritesRequested;

        public bool IsEditMode
        {
            get { return _isEditMode; }
        }

        public ProfileControl()
        {
            InitializeComponent();
            BuildFormFieldGrids();
            ApplyTheme();

            BrandVisualHelper.EnableDoubleBuffering(pnlScrollHost);
            BrandVisualHelper.EnableDoubleBuffering(pnlProfileSummary);
            BrandVisualHelper.EnableDoubleBuffering(picAvatar);
            BrandVisualHelper.EnableDoubleBuffering(pnlPersonalInformation);
            BrandVisualHelper.EnableDoubleBuffering(pnlSecurity);
        }

        private void ApplyTheme()
        {
            BackColor = AppTheme.Background;
            pnlScrollHost.BackColor = AppTheme.Background;

            lblTitle.ForeColor = AppTheme.TextPrimary;
            lblDescription.ForeColor = AppTheme.TextSecondary;
            lblHeaderBadge.BackColor = AppTheme.Dark;
            lblHeaderBadge.ForeColor = AppTheme.Primary;

            pnlStatTotal.BackColor = AppTheme.Surface;
            pnlStatActive.BackColor = AppTheme.Surface;
            pnlStatSold.BackColor = AppTheme.Surface;
            pnlStatFavorites.BackColor = AppTheme.Surface;

            lblTotalListings.ForeColor = AppTheme.TextPrimary;
            lblActiveListings.ForeColor = AppTheme.Success;
            lblSoldListings.ForeColor = AppTheme.Dark;
            lblFavoriteCount.ForeColor = AppTheme.Error;

            pnlProfileSummary.BackColor = AppTheme.Surface;
            lblFullName.ForeColor = AppTheme.TextPrimary;
            lblEmailSummary.ForeColor = AppTheme.TextSecondary;
            pnlSummaryDivider.BackColor = AppTheme.Divider;
            lblRole.ForeColor = AppTheme.Dark;
            lblMembershipDate.ForeColor = AppTheme.TextSecondary;
            lblAccountStatus.ForeColor = AppTheme.TextSecondary;

            pnlPersonalInformation.BackColor = AppTheme.Surface;
            lblPersonalTitle.ForeColor = AppTheme.TextPrimary;
            btnEditProfile.BackColor = AppTheme.Dark;
            btnEditProfile.ForeColor = AppTheme.Surface;
            btnEditProfile.FlatAppearance.MouseOverBackColor = AppTheme.DarkHover;

            AppTheme.ApplyPrimaryButton(btnSaveProfile);
            btnCancelEdit.BackColor = AppTheme.Surface;
            btnCancelEdit.ForeColor = AppTheme.Dark;
            btnCancelEdit.FlatAppearance.BorderColor = AppTheme.Border;

            pnlSecurity.BackColor = AppTheme.Surface;
            lblSecurityTitle.ForeColor = AppTheme.TextPrimary;
            lblSecuritySubtitle.ForeColor = AppTheme.TextSecondary;
            chkShowPassword.ForeColor = AppTheme.TextSecondary;

            btnChangePassword.BackColor = AppTheme.Dark;
            btnChangePassword.ForeColor = AppTheme.Surface;
            btnChangePassword.FlatAppearance.MouseOverBackColor = AppTheme.DarkHover;
        }

        private void BuildFormFieldGrids()
        {
            // Kişisel Bilgiler 2 sütunlu ızgara
            tlpPersonalFields.Controls.Clear();
            tlpPersonalFields.RowStyles.Clear();
            tlpPersonalFields.RowCount = 4;
            for (int r = 0; r < 4; r++)
            {
                tlpPersonalFields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            tlpPersonalFields.Controls.Add(CreateFieldPanel("Kullanıcı Numarası", txtUserId), 0, 0);
            tlpPersonalFields.Controls.Add(CreateFieldPanel("Kullanıcı Tipi", txtRoleReadOnly), 1, 0);
            tlpPersonalFields.Controls.Add(CreateFieldPanel("Ad *", txtFirstName), 0, 1);
            tlpPersonalFields.Controls.Add(CreateFieldPanel("Soyad *", txtLastName), 1, 1);
            tlpPersonalFields.Controls.Add(CreateFieldPanel("E-posta Adresi *", txtEmail), 0, 2);
            tlpPersonalFields.Controls.Add(CreateFieldPanel("Telefon Numarası *", txtPhone), 1, 2);
            tlpPersonalFields.Controls.Add(CreateFieldPanel("Üyelik Tarihi", txtMembershipReadOnly), 0, 3);

            // Hesap Güvenliği 3 sütunlu ızgara
            tlpSecurityFields.Controls.Clear();
            tlpSecurityFields.RowStyles.Clear();
            tlpSecurityFields.RowCount = 1;
            tlpSecurityFields.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            tlpSecurityFields.Controls.Add(CreateFieldPanel("Mevcut Şifre *", txtCurrentPassword), 0, 0);
            tlpSecurityFields.Controls.Add(CreateFieldPanel("Yeni Şifre *", txtNewPassword), 1, 0);
            tlpSecurityFields.Controls.Add(CreateFieldPanel("Yeni Şifre Tekrar *", txtConfirmNewPassword), 2, 0);
        }

        private static Panel CreateFieldPanel(string labelText, TextBox textBox)
        {
            Panel p = new Panel();
            p.AutoSize = true;
            p.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            p.Dock = DockStyle.Fill;
            p.Margin = new Padding(0, 0, 14, 12);

            Label lbl = new Label();
            lbl.AutoSize = true;
            lbl.Dock = DockStyle.Top;
            lbl.Font = new Font(AppTheme.FontFamilySemibold, 8.75F, FontStyle.Bold);
            lbl.ForeColor = AppTheme.TextSecondary;
            lbl.Padding = new Padding(0, 0, 0, 4);
            lbl.Text = labelText;

            textBox.Dock = DockStyle.Top;
            p.Controls.Add(textBox);
            p.Controls.Add(lbl);
            return p;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!IsInDesignMode() && _userStore != null)
            {
                RefreshData();
            }
        }

        private bool IsInDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode;
        }

        public void SetStores(
            InMemoryUserStore userStore,
            InMemoryListingStore listingStore,
            InMemoryFavoriteStore favoriteStore)
        {
            _userStore = userStore;
            _listingStore = listingStore;
            _favoriteStore = favoriteStore;

            if (!IsInDesignMode() && _userStore != null)
            {
                RefreshData();
            }
        }

        public void RefreshData()
        {
            if (_userStore == null)
            {
                return;
            }

            UserPreviewModel user = _userStore.GetCurrentUser();
            if (user != null)
            {
                BindUserProfile(user);
            }

            RefreshStatistics();
        }

        public void RefreshStatistics()
        {
            if (_listingStore == null || _favoriteStore == null)
            {
                return;
            }

            int userId = _userStore != null ? _userStore.CurrentUserId : _listingStore.CurrentUserId;
            IReadOnlyList<ListingPreviewModel> ownerListings = _listingStore.GetByOwnerId(userId);
            int total = ownerListings.Count;
            int active = ownerListings.Count(x => x.Status == ListingStatus.Active);
            int sold = ownerListings.Count(x => x.Status == ListingStatus.Sold);
            int favorites = _favoriteStore.GetFavoritesByUserId(userId).Count;

            lblTotalListings.Text = total.ToString(TrCulture);
            lblActiveListings.Text = active.ToString(TrCulture);
            lblSoldListings.Text = sold.ToString(TrCulture);
            lblFavoriteCount.Text = favorites.ToString(TrCulture);
        }

        private void BindUserProfile(UserPreviewModel user)
        {
            lblFullName.Text = user.FullName;
            lblEmailSummary.Text = user.Email;
            lblRole.Text = "Kullanıcı Tipi: " + user.Role.ToTurkishText();
            lblMembershipDate.Text = string.Format(TrCulture, "Üyelik Tarihi: {0}", user.CreatedAt.ToString("dd.MM.yyyy", TrCulture));
            lblAccountStatus.Text = "Hesap Durumu: " + (string.IsNullOrWhiteSpace(user.AccountStatusText) ? "Önizleme Hesabı" : user.AccountStatusText);
            picAvatar.Invalidate();

            if (!_isEditMode)
            {
                LoadFieldsFromUser(user);
            }
        }

        private void LoadFieldsFromUser(UserPreviewModel user)
        {
            _isLoading = true;
            try
            {
                txtUserId.Text = "#" + user.Id.ToString(TrCulture);
                txtRoleReadOnly.Text = user.Role.ToTurkishText();
                txtFirstName.Text = user.FirstName ?? string.Empty;
                txtLastName.Text = user.LastName ?? string.Empty;
                txtEmail.Text = user.Email ?? string.Empty;
                txtPhone.Text = user.Phone ?? string.Empty;
                txtMembershipReadOnly.Text = user.CreatedAt.ToString("dd.MM.yyyy", TrCulture);
            }
            finally
            {
                _isLoading = false;
            }
        }

        public void SetEditMode(bool enable)
        {
            _isEditMode = enable;

            txtFirstName.ReadOnly = !enable;
            txtLastName.ReadOnly = !enable;
            txtEmail.ReadOnly = !enable;
            txtPhone.ReadOnly = !enable;

            Color fieldBack = enable ? AppTheme.Surface : AppTheme.Background;
            txtFirstName.BackColor = fieldBack;
            txtLastName.BackColor = fieldBack;
            txtEmail.BackColor = fieldBack;
            txtPhone.BackColor = fieldBack;

            txtUserId.BackColor = AppTheme.Background;
            txtRoleReadOnly.BackColor = AppTheme.Background;
            txtMembershipReadOnly.BackColor = AppTheme.Background;

            btnEditProfile.Visible = !enable;
            btnSaveProfile.Visible = enable;
            btnCancelEdit.Visible = enable;

            if (enable)
            {
                lblProfileValidation.Text = string.Empty;
                txtFirstName.Focus();
            }
        }

        public bool HasUnsavedProfileChanges()
        {
            if (!_isEditMode || _userStore == null)
            {
                return false;
            }

            UserPreviewModel user = _userStore.GetCurrentUser();
            if (user == null)
            {
                return false;
            }

            string currentFirst = (txtFirstName.Text ?? string.Empty).Trim();
            string currentLast = (txtLastName.Text ?? string.Empty).Trim();
            string currentEmail = (txtEmail.Text ?? string.Empty).Trim();
            string currentPhone = (txtPhone.Text ?? string.Empty).Trim();

            string normalizedCurrentPhone = UserValidationHelper.IsValidTurkishPhone(currentPhone)
                ? UserValidationHelper.NormalizeTurkishPhone(currentPhone)
                : currentPhone;

            return !string.Equals(currentFirst, user.FirstName ?? string.Empty, StringComparison.Ordinal) ||
                   !string.Equals(currentLast, user.LastName ?? string.Empty, StringComparison.Ordinal) ||
                   !string.Equals(currentEmail, user.Email ?? string.Empty, StringComparison.Ordinal) ||
                   !string.Equals(normalizedCurrentPhone, user.Phone ?? string.Empty, StringComparison.Ordinal);
        }

        public void DiscardUnsavedChanges()
        {
            if (_userStore != null)
            {
                UserPreviewModel user = _userStore.GetCurrentUser();
                if (user != null)
                {
                    LoadFieldsFromUser(user);
                }
            }

            lblProfileValidation.Text = string.Empty;
            SetEditMode(false);
        }

        public void ClearPasswordFields()
        {
            if (txtCurrentPassword != null)
            {
                txtCurrentPassword.Text = string.Empty;
            }
            if (txtNewPassword != null)
            {
                txtNewPassword.Text = string.Empty;
            }
            if (txtConfirmNewPassword != null)
            {
                txtConfirmNewPassword.Text = string.Empty;
            }
            if (chkShowPassword != null)
            {
                chkShowPassword.Checked = false;
            }
            if (lblSecurityValidation != null)
            {
                lblSecurityValidation.Text = string.Empty;
            }
        }

        public bool SaveProfileChanges()
        {
            if (_userStore == null)
            {
                return false;
            }

            lblProfileValidation.Text = string.Empty;

            if (!HasUnsavedProfileChanges())
            {
                lblProfileValidation.ForeColor = AppTheme.Dark;
                lblProfileValidation.Text = "Herhangi bir değişiklik yapılmadı.";
                return false;
            }

            string errorMessage;
            bool updated = _userStore.UpdateProfile(
                _userStore.CurrentUserId,
                txtFirstName.Text,
                txtLastName.Text,
                txtEmail.Text,
                txtPhone.Text,
                out errorMessage);

            if (!updated)
            {
                lblProfileValidation.ForeColor = AppTheme.Error;
                lblProfileValidation.Text = errorMessage ?? "Profil bilgileri güncellenemedi.";
                return false;
            }

            SetEditMode(false);
            RefreshData();
            lblProfileValidation.ForeColor = AppTheme.Success;
            lblProfileValidation.Text = "Profil bilgileri mevcut önizleme oturumunda güncellendi.";
            return true;
        }

        public bool ValidatePasswordChangeRequest()
        {
            string currentPwd = txtCurrentPassword.Text;
            string newPwd = txtNewPassword.Text;
            string confirmPwd = txtConfirmNewPassword.Text;

            lblSecurityValidation.ForeColor = AppTheme.Error;

            if (string.IsNullOrEmpty(currentPwd))
            {
                lblSecurityValidation.Text = "Lütfen mevcut şifrenizi girin.";
                txtCurrentPassword.Focus();
                return false;
            }

            string pwdError = UserValidationHelper.ValidatePassword(newPwd);
            if (pwdError != null)
            {
                lblSecurityValidation.Text = pwdError;
                txtNewPassword.Focus();
                return false;
            }

            if (string.Equals(currentPwd, newPwd, StringComparison.Ordinal))
            {
                lblSecurityValidation.Text = "Yeni şifre mevcut şifre ile aynı olamaz.";
                txtNewPassword.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(confirmPwd))
            {
                lblSecurityValidation.Text = "Lütfen yeni şifrenizi tekrar girin.";
                txtConfirmNewPassword.Focus();
                return false;
            }

            if (!string.Equals(newPwd, confirmPwd, StringComparison.Ordinal))
            {
                lblSecurityValidation.Text = "Yeni şifreler birbiriyle eşleşmiyor.";
                txtConfirmNewPassword.Focus();
                return false;
            }

            // Gerçek şifre güncelleme yapılmaz; şifre alanları temizlenir ve açık bilgilendirme gösterilir.
            ClearPasswordFields();
            lblSecurityValidation.ForeColor = AppTheme.Dark;
            lblSecurityValidation.Text = "Şifre değiştirme işlemi veri tabanı ve kimlik doğrulama entegrasyonu tamamlandığında etkinleştirilecektir.";
            return true;
        }

        private void BtnEditProfile_Click(object sender, EventArgs e)
        {
            SetEditMode(true);
        }

        private void BtnSaveProfile_Click(object sender, EventArgs e)
        {
            SaveProfileChanges();
        }

        private void BtnCancelEdit_Click(object sender, EventArgs e)
        {
            DiscardUnsavedChanges();
        }

        private void ProfileField_TextChanged(object sender, EventArgs e)
        {
            if (!_isLoading && !string.IsNullOrEmpty(lblProfileValidation.Text))
            {
                lblProfileValidation.Text = string.Empty;
            }
        }

        private void SecurityField_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(lblSecurityValidation.Text))
            {
                lblSecurityValidation.Text = string.Empty;
            }
        }

        private void ChkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            bool mask = !chkShowPassword.Checked;
            txtCurrentPassword.UseSystemPasswordChar = mask;
            txtNewPassword.UseSystemPasswordChar = mask;
            txtConfirmNewPassword.UseSystemPasswordChar = mask;
        }

        private void BtnChangePassword_Click(object sender, EventArgs e)
        {
            ValidatePasswordChangeRequest();
        }

        private void StatTotal_Click(object sender, EventArgs e)
        {
            EventHandler<ListingStatus?> handler = NavigateToMyListingsRequested;
            if (handler != null)
            {
                handler(this, null);
            }
        }

        private void StatActive_Click(object sender, EventArgs e)
        {
            EventHandler<ListingStatus?> handler = NavigateToMyListingsRequested;
            if (handler != null)
            {
                handler(this, ListingStatus.Active);
            }
        }

        private void StatSold_Click(object sender, EventArgs e)
        {
            EventHandler<ListingStatus?> handler = NavigateToMyListingsRequested;
            if (handler != null)
            {
                handler(this, ListingStatus.Sold);
            }
        }

        private void StatFavorites_Click(object sender, EventArgs e)
        {
            EventHandler handler = NavigateToFavoritesRequested;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        private void PicAvatar_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle circleRect = new Rectangle(2, 2, picAvatar.Width - 5, picAvatar.Height - 5);
            using (SolidBrush bg = new SolidBrush(AppTheme.Dark))
            using (Pen ring = new Pen(AppTheme.Primary, 3f))
            {
                g.FillEllipse(bg, circleRect);
                g.DrawEllipse(ring, circleRect);
            }

            string initials = "ÖK";
            if (_userStore != null)
            {
                UserPreviewModel user = _userStore.GetCurrentUser();
                if (user != null)
                {
                    initials = user.Initials;
                }
            }

            using (Font font = new Font(AppTheme.FontFamily, 22F, FontStyle.Bold))
            using (SolidBrush fg = new SolidBrush(AppTheme.Primary))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.DrawString(initials, font, fg, circleRect, sf);
            }
        }

        private void CardBorder_Paint(object sender, PaintEventArgs e)
        {
            Panel p = sender as Panel;
            if (p != null)
            {
                BrandVisualHelper.DrawRoundedCardBorder(e.Graphics, p.Size, AppTheme.CardBorder, 6, 1);
            }
        }
    }
}
