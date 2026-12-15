using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.Data.Mock;
using Gaziden_VTYS_Proje.Helpers;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.Security;
using Gaziden_VTYS_Proje.Services;
using Gaziden_VTYS_Proje.UI.Theme;

namespace Gaziden_VTYS_Proje.UI.Controls
{
    public partial class ProfileControl : UserControl
    {
        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        private InMemoryUserStore _userStore;
        private InMemoryListingStore _listingStore;
        private InMemoryFavoriteStore _favoriteStore;
        private ProfileService _profileService;
        private SessionManager _sessionManager;
        private UserProfileModel _postgresProfile;
        private bool _isPostgresMode;
        private bool _isEditMode;
        private bool _isLoading;
        private bool _isSavingProfile;
        private bool _isChangingPassword;
        private long _requestSequence;
        private CancellationTokenSource _loadCts;
        private CancellationTokenSource _mutationCts;
        private ToolTip _statToolTip;

        public event EventHandler<ListingStatus?> NavigateToMyListingsRequested;
        public event EventHandler NavigateToFavoritesRequested;
        public event EventHandler SessionInvalidated;

        public bool IsEditMode
        {
            get { return _isEditMode; }
        }

        public ProfileControl()
        {
            InitializeComponent();
            BuildFormFieldGrids();
            ApplyTheme();

            _statToolTip = new ToolTip();

            BrandVisualHelper.EnableDoubleBuffering(pnlScrollHost);
            BrandVisualHelper.EnableDoubleBuffering(pnlProfileSummary);
            BrandVisualHelper.EnableDoubleBuffering(picAvatar);
            BrandVisualHelper.EnableDoubleBuffering(pnlPersonalInformation);
            BrandVisualHelper.EnableDoubleBuffering(pnlSecurity);

            Disposed += ProfileControl_Disposed;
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
            if (IsInDesignMode())
            {
                return;
            }

            if (_isPostgresMode)
            {
                TriggerPostgresRefresh();
            }
            else if (_userStore != null)
            {
                RefreshData();
            }
        }

        private bool IsInDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode;
        }

        public void SetPostgresServices(ProfileService profileService, SessionManager sessionManager)
        {
            if (profileService == null)
            {
                throw new ArgumentNullException("profileService");
            }

            if (sessionManager == null)
            {
                throw new ArgumentNullException("sessionManager");
            }

            _profileService = profileService;
            _sessionManager = sessionManager;
            _isPostgresMode = true;
            _userStore = null;
            _listingStore = null;
            _favoriteStore = null;

            // Gerçek PostgreSQL oturumunda önizleme rozetini gösterme
            lblHeaderBadge.Visible = false;
        }

        public void CancelPendingOperations()
        {
            CancelTokenSourceSafely(_loadCts);
            CancelTokenSourceSafely(_mutationCts);
        }

        public async Task RefreshPostgresAsync()
        {
            if (!_isPostgresMode || _profileService == null || IsDisposed)
            {
                return;
            }

            long mySeq = ++_requestSequence;
            CancellationTokenSource cts = ReplaceCancellationSource(ref _loadCts);
            SessionContext activeSession = _sessionManager != null ? _sessionManager.CurrentSession : null;

            ProfileLoadResult result = null;
            try
            {
                result = await _profileService.GetCurrentProfileAsync(cts.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            if (IsDisposed || !IsHandleCreated || mySeq != _requestSequence ||
                _sessionManager == null || !_sessionManager.IsSessionActive(activeSession))
            {
                return;
            }

            if (result == null || result.SessionInvalidated)
            {
                RaiseSessionInvalidated();
                return;
            }

            if (!result.IsSuccess || result.Profile == null)
            {
                lblProfileValidation.ForeColor = AppTheme.Error;
                lblProfileValidation.Text = string.IsNullOrWhiteSpace(result.ErrorMessage)
                    ? "Profil bilgileri yüklenemedi."
                    : result.ErrorMessage;
                return;
            }

            _postgresProfile = result.Profile;
            BindPostgresProfile(result.Profile);
            BindPostgresStatistics(result.Statistics);
        }

        private async void TriggerPostgresRefresh()
        {
            await RefreshPostgresAsync();
        }

        private void BindPostgresProfile(UserProfileModel profile)
        {
            lblFullName.Text = profile.FullName;
            lblEmailSummary.Text = profile.Email;
            lblRole.Text = "Kullanıcı Tipi: " + profile.Role.ToTurkishText();
            lblMembershipDate.Text = string.Format(
                TrCulture,
                "Üyelik Tarihi: {0}",
                profile.CreatedAt.ToLocalTime().ToString("dd.MM.yyyy", TrCulture));
            lblAccountStatus.Text = "Hesap Durumu: " + profile.Status.ToTurkishText();
            picAvatar.Invalidate();

            if (!_isEditMode)
            {
                LoadFieldsFromPostgresProfile(profile);
            }
        }

        private void LoadFieldsFromPostgresProfile(UserProfileModel profile)
        {
            _isLoading = true;
            try
            {
                txtUserId.Text = "#" + profile.UserId.ToString(TrCulture);
                txtRoleReadOnly.Text = profile.Role.ToTurkishText();
                txtFirstName.Text = profile.FirstName ?? string.Empty;
                txtLastName.Text = profile.LastName ?? string.Empty;
                txtEmail.Text = profile.Email ?? string.Empty;
                txtPhone.Text = profile.Phone ?? string.Empty;
                txtMembershipReadOnly.Text = profile.CreatedAt.ToLocalTime().ToString("dd.MM.yyyy", TrCulture);
            }
            finally
            {
                _isLoading = false;
            }
        }

        private void BindPostgresStatistics(UserProfileStatistics stats)
        {
            if (stats == null)
            {
                return;
            }

            lblTotalListings.Text = stats.TotalListings.ToString(TrCulture);
            lblActiveListings.Text = stats.ActiveListings.ToString(TrCulture);
            lblSoldListings.Text = stats.SoldListings.ToString(TrCulture);
            lblFavoriteCount.Text = stats.FavoriteCount.ToString(TrCulture);

            if (_statToolTip != null)
            {
                string activeTip = stats.VisibleListings != stats.ActiveListings
                    ? string.Format(
                        TrCulture,
                        "Aktif durumundaki ilanlarınız: {0} (Herkese görünür: {1}, Kısıtlı: {2})",
                        stats.ActiveListings,
                        stats.VisibleListings,
                        stats.RestrictedListings)
                    : string.Format(
                        TrCulture,
                        "Aktif durumundaki ilanlarınız: {0} (Tümü herkese görünür)",
                        stats.ActiveListings);

                _statToolTip.SetToolTip(pnlStatActive, activeTip);
                _statToolTip.SetToolTip(lblActiveListings, activeTip);
            }
        }

        public void SetStores(
            InMemoryUserStore userStore,
            InMemoryListingStore listingStore,
            InMemoryFavoriteStore favoriteStore)
        {
            _userStore = userStore;
            _listingStore = listingStore;
            _favoriteStore = favoriteStore;
            _isPostgresMode = false;
            lblHeaderBadge.Visible = true;

            if (!IsInDesignMode() && _userStore != null)
            {
                RefreshData();
            }
        }

        public void RefreshData()
        {
            if (_isPostgresMode)
            {
                TriggerPostgresRefresh();
                return;
            }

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
            if (_isPostgresMode)
            {
                TriggerPostgresRefresh();
                return;
            }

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
            if (!_isEditMode)
            {
                return false;
            }

            string origFirst;
            string origLast;
            string origEmail;
            string origPhone;

            if (_isPostgresMode)
            {
                if (_postgresProfile == null)
                {
                    return false;
                }

                origFirst = _postgresProfile.FirstName ?? string.Empty;
                origLast = _postgresProfile.LastName ?? string.Empty;
                origEmail = _postgresProfile.Email ?? string.Empty;
                origPhone = _postgresProfile.Phone ?? string.Empty;
            }
            else
            {
                if (_userStore == null)
                {
                    return false;
                }

                UserPreviewModel user = _userStore.GetCurrentUser();
                if (user == null)
                {
                    return false;
                }

                origFirst = user.FirstName ?? string.Empty;
                origLast = user.LastName ?? string.Empty;
                origEmail = user.Email ?? string.Empty;
                origPhone = user.Phone ?? string.Empty;
            }

            string currentFirst = (txtFirstName.Text ?? string.Empty).Trim();
            string currentLast = (txtLastName.Text ?? string.Empty).Trim();
            string currentEmail = (txtEmail.Text ?? string.Empty).Trim();
            string currentPhone = (txtPhone.Text ?? string.Empty).Trim();

            string normalizedCurrentPhone = UserValidationHelper.IsValidTurkishPhone(currentPhone)
                ? UserValidationHelper.NormalizeTurkishPhone(currentPhone)
                : currentPhone;

            return !string.Equals(currentFirst, origFirst, StringComparison.Ordinal) ||
                   !string.Equals(currentLast, origLast, StringComparison.Ordinal) ||
                   !string.Equals(currentEmail, origEmail, StringComparison.Ordinal) ||
                   !string.Equals(normalizedCurrentPhone, origPhone, StringComparison.Ordinal);
        }

        public void DiscardUnsavedChanges()
        {
            if (_isPostgresMode)
            {
                if (_postgresProfile != null)
                {
                    LoadFieldsFromPostgresProfile(_postgresProfile);
                }
            }
            else if (_userStore != null)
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
            ClearPasswordFields(preserveValidationMessage: false);
        }

        private void ClearPasswordFields(bool preserveValidationMessage)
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
            if (!preserveValidationMessage && lblSecurityValidation != null)
            {
                lblSecurityValidation.Text = string.Empty;
            }
        }

        public bool SaveProfileChanges()
        {
            if (_isPostgresMode)
            {
                TriggerSavePostgresProfile();
                return true;
            }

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

        private async void TriggerSavePostgresProfile()
        {
            await SavePostgresProfileAsync();
        }

        private async Task SavePostgresProfileAsync()
        {
            if (!_isPostgresMode || _profileService == null || _isSavingProfile)
            {
                return;
            }

            lblProfileValidation.Text = string.Empty;

            if (!HasUnsavedProfileChanges())
            {
                lblProfileValidation.ForeColor = AppTheme.Dark;
                lblProfileValidation.Text = "Herhangi bir değişiklik yapılmadı.";
                return;
            }

            ProfileUpdateRequest request = new ProfileUpdateRequest
            {
                FirstName = txtFirstName.Text,
                LastName = txtLastName.Text,
                Email = txtEmail.Text,
                Phone = txtPhone.Text
            };

            string dummy1, dummy2, dummy3, dummy4;
            string clientValidationError = request.ValidateAndNormalize(out dummy1, out dummy2, out dummy3, out dummy4);
            if (clientValidationError != null)
            {
                lblProfileValidation.ForeColor = AppTheme.Error;
                lblProfileValidation.Text = clientValidationError;
                return;
            }

            SessionContext activeSession = _sessionManager != null ? _sessionManager.CurrentSession : null;
            _isSavingProfile = true;
            btnSaveProfile.Enabled = false;
            btnCancelEdit.Enabled = false;
            UseWaitCursor = true;

            if (_mutationCts == null || _mutationCts.IsCancellationRequested)
            {
                _mutationCts = new CancellationTokenSource();
            }

            ProfileUpdateResult result = null;
            try
            {
                result = await _profileService.UpdateCurrentProfileAsync(request, _mutationCts.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            finally
            {
                _isSavingProfile = false;
                if (!IsDisposed)
                {
                    btnSaveProfile.Enabled = true;
                    btnCancelEdit.Enabled = true;
                    UseWaitCursor = false;
                }
            }

            if (IsDisposed || !IsHandleCreated ||
                _sessionManager == null || !_sessionManager.IsSessionActive(activeSession))
            {
                return;
            }

            if (result == null || result.SessionInvalidated)
            {
                RaiseSessionInvalidated();
                return;
            }

            if (!result.IsSuccess || result.UpdatedProfile == null)
            {
                if (result.IsCommitOutcomeUncertain && result.UpdatedProfile != null)
                {
                    _postgresProfile = result.UpdatedProfile;
                    SetEditMode(false);
                    BindPostgresProfile(result.UpdatedProfile);
                }

                lblProfileValidation.ForeColor = AppTheme.Error;
                lblProfileValidation.Text = string.IsNullOrWhiteSpace(result.ErrorMessage)
                    ? "Profil bilgileri güncellenemedi."
                    : result.ErrorMessage;
                return;
            }

            _postgresProfile = result.UpdatedProfile;
            SetEditMode(false);
            BindPostgresProfile(result.UpdatedProfile);
            lblProfileValidation.ForeColor = AppTheme.Success;
            lblProfileValidation.Text = "Profil bilgileriniz başarıyla güncellendi.";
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

            if (_isPostgresMode)
            {
                return true;
            }

            // Mock önizleme modunda gerçek şifre güncelleme yapılmaz; şifre alanları temizlenir ve açık bilgilendirme gösterilir.
            ClearPasswordFields();
            lblSecurityValidation.ForeColor = AppTheme.Dark;
            lblSecurityValidation.Text = "Şifre değiştirme işlemi veri tabanı ve kimlik doğrulama entegrasyonu tamamlandığında etkinleştirilecektir.";
            return true;
        }

        private async Task ChangePostgresPasswordAsync()
        {
            if (!_isPostgresMode || _profileService == null || _isChangingPassword)
            {
                return;
            }

            if (!ValidatePasswordChangeRequest())
            {
                return;
            }

            // Parolalara kesinlikle Trim uygulanmaz
            string currentPwd = txtCurrentPassword.Text;
            string newPwd = txtNewPassword.Text;
            string confirmPwd = txtConfirmNewPassword.Text;

            SessionContext activeSession = _sessionManager != null ? _sessionManager.CurrentSession : null;
            _isChangingPassword = true;
            btnChangePassword.Enabled = false;
            UseWaitCursor = true;
            lblSecurityValidation.ForeColor = AppTheme.Dark;
            lblSecurityValidation.Text = "Şifreniz güncelleniyor...";

            if (_mutationCts == null || _mutationCts.IsCancellationRequested)
            {
                _mutationCts = new CancellationTokenSource();
            }

            ProfilePasswordChangeResult result = null;
            try
            {
                result = await _profileService.ChangeCurrentPasswordAsync(
                    currentPwd,
                    newPwd,
                    confirmPwd,
                    _mutationCts.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            finally
            {
                _isChangingPassword = false;
                if (!IsDisposed)
                {
                    btnChangePassword.Enabled = true;
                    UseWaitCursor = false;
                    ClearPasswordFields(preserveValidationMessage: true);
                }
            }

            if (IsDisposed || !IsHandleCreated)
            {
                return;
            }

            if (result == null || result.SessionInvalidated ||
                _sessionManager == null || !_sessionManager.IsSessionActive(activeSession))
            {
                RaiseSessionInvalidated();
                return;
            }

            if (!result.IsSuccess)
            {
                lblSecurityValidation.ForeColor = AppTheme.Error;
                lblSecurityValidation.Text = string.IsNullOrWhiteSpace(result.ErrorMessage)
                    ? "Şifre değiştirilemedi."
                    : result.ErrorMessage;
                return;
            }

            lblSecurityValidation.ForeColor = AppTheme.Success;
            lblSecurityValidation.Text = "Şifreniz başarıyla güncellendi. Bir sonraki girişinizde yeni şifrenizi kullanabilirsiniz.";
        }

        private void RaiseSessionInvalidated()
        {
            EventHandler handler = SessionInvalidated;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        private static CancellationTokenSource ReplaceCancellationSource(ref CancellationTokenSource field)
        {
            CancellationTokenSource previous = field;
            CancellationTokenSource next = new CancellationTokenSource();
            field = next;
            CancelTokenSourceSafely(previous);
            return next;
        }

        private static void CancelTokenSourceSafely(CancellationTokenSource cts)
        {
            if (cts == null)
            {
                return;
            }

            try
            {
                if (!cts.IsCancellationRequested)
                {
                    cts.Cancel();
                }
            }
            catch (ObjectDisposedException)
            {
            }
        }

        private void ProfileControl_Disposed(object sender, EventArgs e)
        {
            CancelPendingOperations();
            if (_loadCts != null)
            {
                _loadCts.Dispose();
                _loadCts = null;
            }

            if (_mutationCts != null)
            {
                _mutationCts.Dispose();
                _mutationCts = null;
            }

            if (_statToolTip != null)
            {
                _statToolTip.Dispose();
                _statToolTip = null;
            }
        }

        private void BtnEditProfile_Click(object sender, EventArgs e)
        {
            SetEditMode(true);
        }

        private async void BtnSaveProfile_Click(object sender, EventArgs e)
        {
            if (_isPostgresMode)
            {
                await SavePostgresProfileAsync();
                return;
            }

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

        private async void BtnChangePassword_Click(object sender, EventArgs e)
        {
            if (_isPostgresMode)
            {
                await ChangePostgresPasswordAsync();
                return;
            }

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

            string initials = "GK";
            if (_isPostgresMode && _postgresProfile != null)
            {
                initials = _postgresProfile.Initials;
            }
            else if (!_isPostgresMode && _userStore != null)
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
