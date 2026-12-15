using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.Data.Mock;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.Security;
using Gaziden_VTYS_Proje.Services;
using Gaziden_VTYS_Proje.UI.Theme;

namespace Gaziden_VTYS_Proje
{
    public partial class ListingDetailForm : Form
    {
        private const string UnspecifiedText = "Belirtilmemiş";
        private const string MaskedPhoneText = "05XX XXX ** **";
        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        private ListingDetailModel _detail;
        private InMemoryFavoriteStore _favoriteStore;
        private InMemoryUserStore _userStore;
        private SessionContext _viewerSession;
        private ListingService _listingService;
        private FavoriteService _favoriteService;
        private AdminListingService _adminListingService;
        private SessionManager _sessionManager;
        private bool _isPostgresMode;
        private bool _isOwnerDetailAccess;
        private bool _isAdminPostgresMode;
        private int _postgresListingId;
        private List<ModerationHistoryEntryModel> _moderationHistory;
        private bool _ownsGalleryImages;
        private bool _isFavoriteMutationBusy;
        private CancellationTokenSource _loadCts;
        private CancellationTokenSource _favoriteCts;
        private int _currentUserId;
        private int _currentImageIndex;
        private bool _isPhoneVisible;
        private Label _lblListingStatus;

        public event EventHandler<int> FavoriteStateChanged;

        public bool SessionInvalidated { get; private set; }
        public bool FavoriteChangedInSession { get; private set; }
        public bool? LatestFavoriteState { get; private set; }

        public int CurrentImageIndex
        {
            get { return _currentImageIndex; }
        }

        public ListingDetailForm()
        {
            InitializeComponent();
            ApplyTheme();

            BrandVisualHelper.EnableDoubleBuffering(pnlHeader);
            BrandVisualHelper.EnableDoubleBuffering(pnlContent);
            BrandVisualHelper.EnableDoubleBuffering(pnlGallery);
            BrandVisualHelper.EnableDoubleBuffering(picMainVehicle);
            BrandVisualHelper.EnableDoubleBuffering(pnlPriceInfo);
            BrandVisualHelper.EnableDoubleBuffering(pnlSeller);
            BrandVisualHelper.EnableDoubleBuffering(pnlSpecifications);
            BrandVisualHelper.EnableDoubleBuffering(pnlDescription);

            InitializeStatusBadge();
        }

        private void InitializeStatusBadge()
        {
            _lblListingStatus = new Label();
            _lblListingStatus.Name = "lblListingStatus";
            _lblListingStatus.AutoSize = true;
            _lblListingStatus.Font = new Font(AppTheme.FontFamilySemibold, 8.75F, FontStyle.Bold);
            _lblListingStatus.Margin = new Padding(18, 0, 0, 0);
            _lblListingStatus.Padding = new Padding(6, 1, 6, 1);
            _lblListingStatus.Visible = false;
            flpHeaderMeta.Controls.Add(_lblListingStatus);
        }

        public ListingDetailForm(ListingDetailModel detail)
            : this(detail, null, 0, null)
        {
        }

        public ListingDetailForm(ListingDetailModel detail, InMemoryFavoriteStore favoriteStore, int currentUserId)
            : this(detail, favoriteStore, currentUserId, null)
        {
        }

        public ListingDetailForm(
            ListingDetailModel detail,
            InMemoryFavoriteStore favoriteStore,
            int currentUserId,
            InMemoryUserStore userStore)
            : this(detail, favoriteStore, currentUserId, userStore, null)
        {
        }

        public ListingDetailForm(
            ListingDetailModel detail,
            InMemoryFavoriteStore favoriteStore,
            int currentUserId,
            InMemoryUserStore userStore,
            SessionContext viewerSession)
            : this()
        {
            _favoriteStore = favoriteStore;
            _currentUserId = currentUserId;
            _userStore = userStore;
            _viewerSession = viewerSession;

            if (detail != null)
            {
                BindDetail(detail);
            }
        }

        public ListingDetailForm(
            ListingService listingService,
            SessionManager sessionManager,
            int listingId)
            : this(listingService, null, sessionManager, listingId, false)
        {
        }

        public ListingDetailForm(
            ListingService listingService,
            SessionManager sessionManager,
            int listingId,
            bool ownerAccess)
            : this(listingService, null, sessionManager, listingId, ownerAccess)
        {
        }

        public ListingDetailForm(
            ListingService listingService,
            FavoriteService favoriteService,
            SessionManager sessionManager,
            int listingId,
            bool ownerAccess)
            : this()
        {
            if (listingService == null)
            {
                throw new ArgumentNullException("listingService");
            }

            if (sessionManager == null)
            {
                throw new ArgumentNullException("sessionManager");
            }

            _listingService = listingService;
            _favoriteService = favoriteService;
            _sessionManager = sessionManager;
            _isPostgresMode = true;
            _isOwnerDetailAccess = ownerAccess;
            _postgresListingId = listingId;
            _ownsGalleryImages = true;
            _viewerSession = sessionManager.CurrentSession;
            _currentUserId = _viewerSession != null ? _viewerSession.UserId : 0;

            lblListingTitle.Text = "İlan detayları yükleniyor...";
            Shown += ListingDetailForm_Shown;
            FormClosing += ListingDetailForm_FormClosing;
        }

        public ListingDetailForm(
            AdminListingService adminListingService,
            SessionManager sessionManager,
            int listingId)
            : this()
        {
            if (adminListingService == null)
            {
                throw new ArgumentNullException("adminListingService");
            }

            if (sessionManager == null)
            {
                throw new ArgumentNullException("sessionManager");
            }

            _adminListingService = adminListingService;
            _sessionManager = sessionManager;
            _isPostgresMode = true;
            _isAdminPostgresMode = true;
            _postgresListingId = listingId;
            _ownsGalleryImages = true;
            _viewerSession = sessionManager.CurrentSession;
            _currentUserId = _viewerSession != null ? _viewerSession.UserId : 0;

            lblListingTitle.Text = "İlan detayları yükleniyor...";
            Shown += ListingDetailForm_Shown;
            FormClosing += ListingDetailForm_FormClosing;
        }

        private async void ListingDetailForm_Shown(object sender, EventArgs e)
        {
            if (!_isPostgresMode || IsInDesignMode())
            {
                return;
            }

            await LoadPostgresDetailAsync();
        }

        private async Task LoadPostgresDetailAsync()
        {
            CancellationTokenSource cts = new CancellationTokenSource();
            _loadCts = cts;
            UseWaitCursor = true;

            if (_isAdminPostgresMode)
            {
                AdminListingDetailReadResult adminResult = null;
                try
                {
                    adminResult = await _adminListingService.GetListingDetailAsync(_postgresListingId, cts.Token);
                }
                catch (OperationCanceledException)
                {
                    return;
                }
                finally
                {
                    if (!IsDisposed)
                    {
                        UseWaitCursor = false;
                    }
                }

                if (IsDisposed || !IsHandleCreated)
                {
                    if (adminResult != null)
                    {
                        adminResult.DisposeOwnedImages();
                    }
                    return;
                }

                if (adminResult == null || adminResult.SessionInvalidated)
                {
                    if (adminResult != null)
                    {
                        adminResult.DisposeOwnedImages();
                    }

                    SessionInvalidated = true;
                    MessageBox.Show(
                        this,
                        adminResult != null && !string.IsNullOrWhiteSpace(adminResult.ErrorMessage)
                            ? adminResult.ErrorMessage
                            : "Yönetici oturumunuz geçersiz hale geldi. Lütfen tekrar giriş yapın.",
                        "Gaziden — Oturum",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    Close();
                    return;
                }

                if (!adminResult.IsSuccess || adminResult.Detail == null)
                {
                    adminResult.DisposeOwnedImages();
                    MessageBox.Show(
                        this,
                        string.IsNullOrWhiteSpace(adminResult.ErrorMessage)
                            ? "Seçilen ilan bulunamadı."
                            : adminResult.ErrorMessage,
                        "Gaziden",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    Close();
                    return;
                }

                _moderationHistory = adminResult.ModerationHistory;
                DisposeOwnedGalleryImages();
                BindDetail(adminResult.Detail);
                AppendModerationHistoryToDescription();
                return;
            }

            ListingDetailReadResult result = null;
            try
            {
                result = _isOwnerDetailAccess
                    ? await _listingService.GetMyListingDetailAsync(_postgresListingId, cts.Token)
                    : await _listingService.GetListingDetailAsync(_postgresListingId, cts.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            finally
            {
                if (!IsDisposed)
                {
                    UseWaitCursor = false;
                }
            }

            if (IsDisposed || !IsHandleCreated)
            {
                if (result != null)
                {
                    result.DisposeOwnedImages();
                }
                return;
            }

            if (result == null || result.SessionInvalidated)
            {
                if (result != null)
                {
                    result.DisposeOwnedImages();
                }

                SessionInvalidated = true;
                MessageBox.Show(
                    this,
                    result != null && !string.IsNullOrWhiteSpace(result.ErrorMessage)
                        ? result.ErrorMessage
                        : "Oturumunuz geçersiz hale geldi. Lütfen tekrar giriş yapın.",
                    "Gaziden — Oturum",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                Close();
                return;
            }

            if (!result.IsSuccess || result.Detail == null)
            {
                result.DisposeOwnedImages();
                MessageBox.Show(
                    this,
                    string.IsNullOrWhiteSpace(result.ErrorMessage)
                        ? "Seçilen ilan bulunamadı veya artık yayında değil."
                        : result.ErrorMessage,
                    "Gaziden",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                Close();
                return;
            }

            DisposeOwnedGalleryImages();
            BindDetail(result.Detail);
        }

        private void ListingDetailForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_loadCts != null)
            {
                try
                {
                    _loadCts.Cancel();
                }
                catch (ObjectDisposedException)
                {
                }
            }

            if (_favoriteCts != null)
            {
                try
                {
                    _favoriteCts.Cancel();
                }
                catch (ObjectDisposedException)
                {
                }
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);

            if (_loadCts != null)
            {
                _loadCts.Dispose();
                _loadCts = null;
            }

            if (_favoriteCts != null)
            {
                _favoriteCts.Dispose();
                _favoriteCts = null;
            }

            DisposeOwnedGalleryImages();
        }

        private void DisposeOwnedGalleryImages()
        {
            if (!_ownsGalleryImages || _detail == null || _detail.GalleryImages == null)
            {
                return;
            }

            for (int i = 0; i < _detail.GalleryImages.Count; i++)
            {
                ListingGalleryImageModel img = _detail.GalleryImages[i];
                if (img != null && img.LocalImage != null)
                {
                    img.LocalImage.Dispose();
                    img.LocalImage = null;
                }
            }
        }

        private void ApplyTheme()
        {
            BackColor = AppTheme.Background;
            pnlHeader.BackColor = AppTheme.Primary;
            lblHeaderTitle.ForeColor = AppTheme.Dark;
            lblBrand.ForeColor = AppTheme.Dark;

            btnBack.BackColor = AppTheme.Dark;
            btnBack.ForeColor = AppTheme.Surface;
            btnBack.FlatAppearance.MouseOverBackColor = AppTheme.DarkHover;
            btnBack.FlatAppearance.MouseDownBackColor = AppTheme.DarkPressed;

            pnlContent.BackColor = AppTheme.Background;
            pnlListingHeader.BackColor = AppTheme.Surface;
            lblListingTitle.ForeColor = AppTheme.TextPrimary;
            lblVehicleSubtitle.ForeColor = AppTheme.Dark;
            lblLocation.ForeColor = AppTheme.TextSecondary;
            lblListingId.ForeColor = AppTheme.TextSecondary;
            lblListingDate.ForeColor = AppTheme.TextSecondary;

            pnlGallery.BackColor = AppTheme.Surface;
            picMainVehicle.BackColor = AppTheme.Dark;
            lblImageCounter.ForeColor = AppTheme.Dark;
            flpThumbnails.BackColor = AppTheme.Surface;

            StyleSecondaryButton(btnPreviousImage);
            StyleSecondaryButton(btnNextImage);

            pnlPriceInfo.BackColor = AppTheme.Surface;
            lblPrice.ForeColor = AppTheme.Dark;
            pnlPriceDivider.BackColor = AppTheme.Divider;

            pnlSeller.BackColor = AppTheme.Surface;
            lblSellerHeader.ForeColor = AppTheme.TextPrimary;
            pnlSellerAvatar.BackColor = AppTheme.Background;
            lblSellerName.ForeColor = AppTheme.TextPrimary;
            lblSellerType.ForeColor = AppTheme.TextSecondary;
            lblMembershipDate.ForeColor = AppTheme.TextSecondary;
            lblSellerPhone.ForeColor = AppTheme.Dark;

            btnShowPhone.BackColor = AppTheme.Dark;
            btnShowPhone.ForeColor = AppTheme.Surface;
            btnShowPhone.FlatAppearance.MouseOverBackColor = AppTheme.DarkHover;
            btnShowPhone.FlatAppearance.MouseDownBackColor = AppTheme.DarkPressed;

            pnlSpecifications.BackColor = AppTheme.Surface;
            lblSpecsHeader.ForeColor = AppTheme.TextPrimary;

            pnlDescription.BackColor = AppTheme.Surface;
            lblDescHeader.ForeColor = AppTheme.TextPrimary;
            txtDescription.BackColor = AppTheme.Surface;
            txtDescription.ForeColor = AppTheme.TextPrimary;
        }

        private static void StyleSecondaryButton(Button button)
        {
            button.BackColor = AppTheme.Surface;
            button.ForeColor = AppTheme.Dark;
            button.FlatAppearance.BorderColor = AppTheme.Border;
            button.FlatAppearance.MouseOverBackColor = AppTheme.Background;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!IsInDesignMode())
            {
                ClampWindowToWorkingArea();
            }
        }

        private bool IsInDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode;
        }

        private void ClampWindowToWorkingArea()
        {
            Rectangle workingArea = Screen.FromControl(this).WorkingArea;

            int safeWidth = Math.Min(Width, workingArea.Width);
            int safeHeight = Math.Min(Height, workingArea.Height);

            if (safeWidth < MinimumSize.Width || safeHeight < MinimumSize.Height)
            {
                MinimumSize = new Size(
                    Math.Min(MinimumSize.Width, workingArea.Width),
                    Math.Min(MinimumSize.Height, workingArea.Height));
            }

            if (Width != safeWidth || Height != safeHeight)
            {
                Size = new Size(safeWidth, safeHeight);
                CenterToParent();
            }
        }

        public void BindDetail(ListingDetailModel detail)
        {
            _detail = detail;
            _currentImageIndex = 0;
            _isPhoneVisible = false;

            if (_detail == null || _detail.Preview == null)
            {
                return;
            }

            ListingPreviewModel preview = _detail.Preview;

            Text = string.Format(TrCulture, "Gaziden - {0} {1} (#{2})", preview.Brand, preview.Model, preview.Id);
            lblListingTitle.Text = FormatText(preview.Title);

            string subtitle = string.Format(
                TrCulture,
                "{0} • {1}{2}",
                FormatText(preview.Brand),
                FormatText(preview.Model),
                string.IsNullOrWhiteSpace(_detail.TrimLevel) ? string.Empty : " • " + _detail.TrimLevel);
            lblVehicleSubtitle.Text = subtitle;

            lblLocation.Text = string.Format(
                TrCulture,
                "{0} / {1}",
                FormatText(preview.City),
                FormatText(_detail.District));

            lblListingId.Text = string.Format(TrCulture, "İlan No: #{0}", preview.Id);
            lblListingDate.Text = string.Format(
                TrCulture,
                "İlan Tarihi: {0}",
                preview.ListingDate.ToString("dd.MM.yyyy", TrCulture));

            bool isAdminReview = _viewerSession != null && _viewerSession.IsAdmin;
            if (isAdminReview)
            {
                btnFavorite.Visible = false;
                lblHeaderTitle.Text = "İlan Detayları (Yönetici İnceleme)";
            }

            UpdateStatusBadge(preview);

            lblPrice.Text = string.Format(TrCulture, "{0:N0} TL", preview.Price);

            PopulateQuickInfoTable(preview);
            PopulateSellerSection();
            PopulateSpecificationsTable(preview);
            txtDescription.Text = string.IsNullOrWhiteSpace(_detail.Description)
                ? "Bu ilan için açıklama girilmemiştir."
                : _detail.Description;

            BuildGalleryThumbnails();
            UpdateGalleryDisplay();
            UpdateFavoriteButtonState();
        }

        private void AppendModerationHistoryToDescription()
        {
            if (!_isAdminPostgresMode || _moderationHistory == null || _moderationHistory.Count == 0)
            {
                return;
            }

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(txtDescription.Text ?? string.Empty);
            sb.AppendLine();
            sb.AppendLine();
            sb.AppendLine("— Moderasyon Geçmişi —");

            for (int i = 0; i < _moderationHistory.Count; i++)
            {
                ModerationHistoryEntryModel entry = _moderationHistory[i];
                string actionLabel = string.Equals(entry.ActionType, "Restrict", StringComparison.OrdinalIgnoreCase)
                    ? "Kısıtlama Uygulandı"
                    : "Kısıtlama Kaldırıldı";
                string dateText = entry.CreatedAt.ToLocalTime().ToString("dd.MM.yyyy HH:mm", TrCulture);
                string reasonPart = string.IsNullOrWhiteSpace(entry.Reason) ? string.Empty : (" | Neden: " + entry.Reason);
                string notePart = string.IsNullOrWhiteSpace(entry.Note) ? string.Empty : (" | Not: " + entry.Note);
                sb.AppendFormat(
                    TrCulture,
                    "• [{0}] {1} (Yönetici: {2} #{3}){4}{5}\r\n",
                    dateText,
                    actionLabel,
                    string.IsNullOrWhiteSpace(entry.AdminFullName) ? "Yönetici" : entry.AdminFullName,
                    entry.AdminId,
                    reasonPart,
                    notePart);
            }

            txtDescription.Text = sb.ToString().TrimEnd();
        }

        private void UpdateStatusBadge(ListingPreviewModel preview)
        {
            if (_lblListingStatus == null || preview == null)
            {
                return;
            }

            bool isAdminReview = _viewerSession != null && _viewerSession.IsAdmin;
            if (!isAdminReview && preview.Status == ListingStatus.Active && !preview.IsRestricted)
            {
                _lblListingStatus.Visible = false;
                return;
            }

            _lblListingStatus.Visible = true;

            if (preview.IsRestricted)
            {
                string reason = string.IsNullOrWhiteSpace(preview.ModerationReason) ? "Belirtilmemiş" : preview.ModerationReason;
                string datePart = preview.ModeratedAt.HasValue
                    ? " (" + preview.ModeratedAt.Value.ToString("dd.MM.yyyy", TrCulture) + ")"
                    : string.Empty;
                _lblListingStatus.Text = string.Format(TrCulture, "Yönetici Kısıtlaması: {0}{1}", reason, datePart);
                _lblListingStatus.BackColor = AppTheme.Error;
                _lblListingStatus.ForeColor = AppTheme.Surface;
                return;
            }

            if (isAdminReview)
            {
                string sellerStatus;
                if (_isAdminPostgresMode && _detail != null)
                {
                    sellerStatus = _detail.SellerStatus.ToTurkishText();
                }
                else
                {
                    UserPreviewModel seller = ResolveLiveSellerProfile();
                    sellerStatus = seller != null ? seller.Status.ToTurkishText() : "Bilinmiyor";
                }

                _lblListingStatus.Text = string.Format(
                    TrCulture,
                    "Durum: {0}  •  Satıcı #{1} ({2})  •  Moderasyon: Normal",
                    preview.Status.ToTurkishText(),
                    preview.OwnerId,
                    sellerStatus);
                _lblListingStatus.BackColor = AppTheme.Dark;
                _lblListingStatus.ForeColor = AppTheme.Primary;
                return;
            }

            ListingStatus status = preview.Status;
            _lblListingStatus.Text = "Durum: " + status.ToTurkishText();

            if (status == ListingStatus.Inactive)
            {
                _lblListingStatus.BackColor = AppTheme.Background;
                _lblListingStatus.ForeColor = AppTheme.TextSecondary;
            }
            else if (status == ListingStatus.Sold)
            {
                _lblListingStatus.BackColor = AppTheme.Dark;
                _lblListingStatus.ForeColor = AppTheme.Primary;
            }
        }

        private void PopulateQuickInfoTable(ListingPreviewModel preview)
        {
            tlpQuickInfo.SuspendLayout();
            try
            {
                tlpQuickInfo.Controls.Clear();
                tlpQuickInfo.RowStyles.Clear();

                List<KeyValuePair<string, string>> rows = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("İlan No", "#" + preview.Id.ToString(TrCulture)),
                    new KeyValuePair<string, string>("İlan Tarihi", preview.ListingDate.ToString("dd.MM.yyyy", TrCulture)),
                    new KeyValuePair<string, string>("Marka", FormatText(preview.Brand)),
                    new KeyValuePair<string, string>("Model", FormatText(preview.Model)),
                    new KeyValuePair<string, string>("Seri / Paket", FormatText(_detail.TrimLevel)),
                    new KeyValuePair<string, string>("Model Yılı", preview.ModelYear.ToString(TrCulture)),
                    new KeyValuePair<string, string>("Kilometre", string.Format(TrCulture, "{0:N0} km", preview.Mileage)),
                    new KeyValuePair<string, string>("Yakıt Tipi", FormatText(preview.FuelType)),
                    new KeyValuePair<string, string>("Vites Tipi", FormatText(preview.Transmission)),
                    new KeyValuePair<string, string>("Kasa Tipi", FormatText(_detail.BodyType)),
                    new KeyValuePair<string, string>("Araç Durumu", FormatText(_detail.VehicleCondition)),
                    new KeyValuePair<string, string>("Renk", FormatText(_detail.Color)),
                    new KeyValuePair<string, string>("Şehir", FormatText(preview.City)),
                    new KeyValuePair<string, string>("İlçe", FormatText(_detail.District))
                };

                tlpQuickInfo.RowCount = rows.Count;
                for (int i = 0; i < rows.Count; i++)
                {
                    tlpQuickInfo.RowStyles.Add(new RowStyle(SizeType.AutoSize));

                    Label lblKey = new Label();
                    lblKey.Text = rows[i].Key;
                    lblKey.AutoSize = true;
                    lblKey.Dock = DockStyle.Fill;
                    lblKey.Font = new Font(AppTheme.FontFamily, 8.75F, FontStyle.Regular);
                    lblKey.ForeColor = AppTheme.TextSecondary;
                    lblKey.Padding = new Padding(0, 4, 6, 4);
                    lblKey.UseMnemonic = false;

                    Label lblVal = new Label();
                    lblVal.Text = rows[i].Value;
                    lblVal.AutoSize = true;
                    lblVal.Dock = DockStyle.Fill;
                    lblVal.Font = new Font(AppTheme.FontFamilySemibold, 8.75F, FontStyle.Bold);
                    lblVal.ForeColor = AppTheme.TextPrimary;
                    lblVal.TextAlign = ContentAlignment.MiddleRight;
                    lblVal.Padding = new Padding(6, 4, 0, 4);
                    lblVal.UseMnemonic = false;

                    tlpQuickInfo.Controls.Add(lblKey, 0, i);
                    tlpQuickInfo.Controls.Add(lblVal, 1, i);
                }
            }
            finally
            {
                tlpQuickInfo.ResumeLayout(true);
            }
        }

        private UserPreviewModel ResolveLiveSellerProfile()
        {
            if (_userStore == null || _detail == null || _detail.Preview == null)
            {
                return null;
            }

            return _userStore.GetById(_detail.Preview.OwnerId);
        }

        private void PopulateSellerSection()
        {
            UserPreviewModel liveSeller = ResolveLiveSellerProfile();
            string sellerName = liveSeller != null ? liveSeller.FullName : _detail.SellerName;
            DateTime? membershipDate = liveSeller != null ? (DateTime?)liveSeller.CreatedAt : _detail.SellerMembershipDate;

            lblSellerName.Text = FormatText(sellerName);
            lblSellerType.Text = string.IsNullOrWhiteSpace(_detail.SellerType)
                ? "Bireysel Satıcı"
                : _detail.SellerType;

            lblMembershipDate.Text = membershipDate.HasValue
                ? string.Format(TrCulture, "Üyelik Tarihi: {0}", membershipDate.Value.ToString("dd.MM.yyyy", TrCulture))
                : "Üyelik Tarihi: " + UnspecifiedText;

            UpdatePhoneDisplay();
        }

        private void UpdatePhoneDisplay()
        {
            bool isAdminReview = _viewerSession != null && _viewerSession.IsAdmin;
            bool isOwnerViewing = _detail != null && _detail.Preview != null && _detail.Preview.OwnerId == _currentUserId;
            bool isListingActive = _detail != null && _detail.Preview != null && _detail.Preview.Status == ListingStatus.Active;
            bool isRestricted = _detail != null && _detail.Preview != null && _detail.Preview.IsRestricted;

            if (!isAdminReview && isRestricted && !isOwnerViewing)
            {
                btnShowPhone.Visible = false;
                lblSellerPhone.ForeColor = AppTheme.Error;
                lblSellerPhone.Text = "Bu ilan yönetici tarafından yayından kaldırılmıştır.";
                return;
            }

            if (!isAdminReview && !isListingActive)
            {
                btnShowPhone.Visible = false;
                lblSellerPhone.ForeColor = AppTheme.TextSecondary;
                lblSellerPhone.Text = "Bu ilan güncel olarak satışta değildir.";
                return;
            }

            UserPreviewModel liveSeller = ResolveLiveSellerProfile();
            bool isSellerActive = liveSeller == null || liveSeller.Status == UserStatus.Active;
            if (!isAdminReview && !isSellerActive && !isOwnerViewing)
            {
                btnShowPhone.Visible = false;
                lblSellerPhone.ForeColor = AppTheme.TextSecondary;
                lblSellerPhone.Text = "Satıcı hesabı pasif olduğu için iletişim bilgisi görüntülenemiyor.";
                return;
            }

            btnShowPhone.Visible = true;
            lblSellerPhone.ForeColor = AppTheme.Dark;

            if (_isPhoneVisible)
            {
                string phone = liveSeller != null ? liveSeller.Phone : (_detail != null ? _detail.SellerPhone : null);
                lblSellerPhone.Text = FormatText(phone);
                btnShowPhone.Text = "Telefonu Gizle";
            }
            else
            {
                lblSellerPhone.Text = MaskedPhoneText;
                btnShowPhone.Text = "Telefonu Göster";
            }
        }

        private void PopulateSpecificationsTable(ListingPreviewModel preview)
        {
            tlpSpecifications.SuspendLayout();
            try
            {
                tlpSpecifications.Controls.Clear();
                tlpSpecifications.RowStyles.Clear();
                tlpSpecifications.RowCount = 1;
                tlpSpecifications.RowStyles.Add(new RowStyle(SizeType.AutoSize));

                List<KeyValuePair<string, string>> generalItems = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Marka", FormatText(preview.Brand)),
                    new KeyValuePair<string, string>("Model", FormatText(preview.Model)),
                    new KeyValuePair<string, string>("Seri / Paket", FormatText(_detail.TrimLevel)),
                    new KeyValuePair<string, string>("Model Yılı", preview.ModelYear.ToString(TrCulture)),
                    new KeyValuePair<string, string>("Kilometre", string.Format(TrCulture, "{0:N0} km", preview.Mileage)),
                    new KeyValuePair<string, string>("Kasa Tipi", FormatText(_detail.BodyType)),
                    new KeyValuePair<string, string>("Renk", FormatText(_detail.Color)),
                    new KeyValuePair<string, string>("Araç Durumu", FormatText(_detail.VehicleCondition))
                };

                List<KeyValuePair<string, string>> performanceItems = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Yakıt Tipi", FormatText(preview.FuelType)),
                    new KeyValuePair<string, string>("Motor Hacmi", _detail.EngineDisplacementCc.HasValue ? string.Format(TrCulture, "{0:N0} cc", _detail.EngineDisplacementCc.Value) : UnspecifiedText),
                    new KeyValuePair<string, string>("Motor Gücü", _detail.EnginePowerHp.HasValue ? string.Format(TrCulture, "{0} HP", _detail.EnginePowerHp.Value) : UnspecifiedText),
                    new KeyValuePair<string, string>("Vites Tipi", FormatText(preview.Transmission)),
                    new KeyValuePair<string, string>("Çekiş Tipi", FormatText(_detail.DriveType))
                };

                List<KeyValuePair<string, string>> conditionItems = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Ağır Hasar Kaydı", FormatNullableBool(_detail.HasHeavyDamageRecord)),
                    new KeyValuePair<string, string>("Takas", FormatNullableBool(_detail.IsExchangeAvailable)),
                    new KeyValuePair<string, string>("Garanti", FormatNullableBool(_detail.HasWarranty))
                };

                tlpSpecifications.Controls.Add(CreateSpecGroupPanel("Genel Bilgiler", generalItems), 0, 0);
                tlpSpecifications.Controls.Add(CreateSpecGroupPanel("Motor ve Performans", performanceItems), 1, 0);
                tlpSpecifications.Controls.Add(CreateSpecGroupPanel("Araç Durumu", conditionItems), 2, 0);
            }
            finally
            {
                tlpSpecifications.ResumeLayout(true);
            }
        }

        private Panel CreateSpecGroupPanel(string groupTitle, List<KeyValuePair<string, string>> items)
        {
            Panel groupPanel = new Panel();
            groupPanel.AutoSize = true;
            groupPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            groupPanel.BackColor = AppTheme.Background;
            groupPanel.Dock = DockStyle.Fill;
            groupPanel.Margin = new Padding(0, 0, 12, 0);
            groupPanel.Padding = new Padding(14, 12, 14, 12);

            TableLayoutPanel table = new TableLayoutPanel();
            table.AutoSize = true;
            table.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            table.ColumnCount = 2;
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            table.Dock = DockStyle.Top;
            table.RowCount = items.Count;

            for (int i = 0; i < items.Count; i++)
            {
                table.RowStyles.Add(new RowStyle(SizeType.AutoSize));

                Label lblK = new Label();
                lblK.Text = items[i].Key;
                lblK.AutoSize = true;
                lblK.Dock = DockStyle.Fill;
                lblK.Font = new Font(AppTheme.FontFamily, 8.75F, FontStyle.Regular);
                lblK.ForeColor = AppTheme.TextSecondary;
                lblK.Padding = new Padding(0, 4, 4, 4);
                lblK.UseMnemonic = false;

                Label lblV = new Label();
                lblV.Text = items[i].Value;
                lblV.AutoSize = true;
                lblV.Dock = DockStyle.Fill;
                lblV.Font = new Font(AppTheme.FontFamilySemibold, 8.75F, FontStyle.Bold);
                lblV.ForeColor = AppTheme.TextPrimary;
                lblV.TextAlign = ContentAlignment.MiddleRight;
                lblV.Padding = new Padding(4, 4, 0, 4);
                lblV.UseMnemonic = false;

                table.Controls.Add(lblK, 0, i);
                table.Controls.Add(lblV, 1, i);
            }

            Label header = new Label();
            header.Text = groupTitle;
            header.AutoSize = true;
            header.Dock = DockStyle.Top;
            header.Font = new Font(AppTheme.FontFamilySemibold, 9.75F, FontStyle.Bold);
            header.ForeColor = AppTheme.Dark;
            header.Padding = new Padding(0, 0, 0, 8);

            groupPanel.Controls.Add(table);
            groupPanel.Controls.Add(header);
            return groupPanel;
        }

        private void BuildGalleryThumbnails()
        {
            flpThumbnails.SuspendLayout();
            try
            {
                ClearThumbnails();

                if (_detail == null || _detail.GalleryImages == null || _detail.GalleryImages.Count == 0)
                {
                    return;
                }

                for (int i = 0; i < _detail.GalleryImages.Count; i++)
                {
                    int index = i;
                    Panel thumb = new Panel();
                    thumb.Size = new Size(124, 72);
                    thumb.Margin = new Padding(0, 0, 10, 0);
                    thumb.Cursor = Cursors.Hand;
                    thumb.Tag = index;
                    thumb.Click += Thumbnail_Click;
                    thumb.Paint += Thumbnail_Paint;
                    BrandVisualHelper.EnableDoubleBuffering(thumb);
                    flpThumbnails.Controls.Add(thumb);
                }
            }
            finally
            {
                flpThumbnails.ResumeLayout(true);
            }
        }

        private void ClearThumbnails()
        {
            if (flpThumbnails == null)
            {
                return;
            }

            while (flpThumbnails.Controls.Count > 0)
            {
                Control ctrl = flpThumbnails.Controls[0];
                flpThumbnails.Controls.RemoveAt(0);
                ctrl.Click -= Thumbnail_Click;
                ctrl.Paint -= Thumbnail_Paint;
                ctrl.Dispose();
            }
        }

        private void UpdateGalleryDisplay()
        {
            int count = (_detail != null && _detail.GalleryImages != null) ? _detail.GalleryImages.Count : 0;

            if (count == 0)
            {
                _currentImageIndex = 0;
                lblImageCounter.Text = "0 / 0";
                btnPreviousImage.Enabled = false;
                btnNextImage.Enabled = false;
            }
            else
            {
                if (_currentImageIndex < 0)
                {
                    _currentImageIndex = 0;
                }
                else if (_currentImageIndex >= count)
                {
                    _currentImageIndex = count - 1;
                }

                lblImageCounter.Text = string.Format(TrCulture, "{0} / {1}", _currentImageIndex + 1, count);
                btnPreviousImage.Enabled = _currentImageIndex > 0;
                btnNextImage.Enabled = _currentImageIndex < count - 1;
            }

            picMainVehicle.Invalidate();
            foreach (Control ctrl in flpThumbnails.Controls)
            {
                ctrl.Invalidate();
            }
        }

        public void SelectImage(int index)
        {
            int count = (_detail != null && _detail.GalleryImages != null) ? _detail.GalleryImages.Count : 0;
            if (count == 0)
            {
                return;
            }

            if (index < 0 || index >= count)
            {
                return;
            }

            _currentImageIndex = index;
            UpdateGalleryDisplay();
        }

        private void UpdateFavoriteButtonState()
        {
            bool isFavorite = _detail != null && _detail.Preview != null && _detail.Preview.IsFavorite;
            btnFavorite.Text = isFavorite ? "Favorilerden Çıkar" : "Favoriye Ekle";
            btnFavorite.BackColor = isFavorite ? AppTheme.Background : AppTheme.Surface;
            btnFavorite.FlatAppearance.BorderColor = isFavorite ? AppTheme.Error : AppTheme.Border;
            btnFavorite.Invalidate();
        }

        private static string FormatText(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? UnspecifiedText : value.Trim();
        }

        private static string FormatNullableBool(bool? value)
        {
            if (!value.HasValue)
            {
                return UnspecifiedText;
            }

            return value.Value ? "Evet" : "Hayır";
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void BtnPreviousImage_Click(object sender, EventArgs e)
        {
            SelectImage(_currentImageIndex - 1);
        }

        private void BtnNextImage_Click(object sender, EventArgs e)
        {
            SelectImage(_currentImageIndex + 1);
        }

        private void Thumbnail_Click(object sender, EventArgs e)
        {
            Control ctrl = sender as Control;
            if (ctrl != null && ctrl.Tag is int)
            {
                SelectImage((int)ctrl.Tag);
            }
        }

        private void BtnShowPhone_Click(object sender, EventArgs e)
        {
            _isPhoneVisible = !_isPhoneVisible;
            UpdatePhoneDisplay();
        }

        private async void BtnFavorite_Click(object sender, EventArgs e)
        {
            if (_detail == null || _detail.Preview == null)
            {
                return;
            }

            if (_isPostgresMode)
            {
                await TogglePostgresFavoriteAsync();
                return;
            }

            if (_favoriteStore != null && _currentUserId > 0)
            {
                bool isNowFav;
                _favoriteStore.ToggleFavorite(_currentUserId, _detail.Preview.Id, out isNowFav);
            }
            else
            {
                _detail.Preview.IsFavorite = !_detail.Preview.IsFavorite;
            }

            UpdateFavoriteButtonState();

            EventHandler<int> handler = FavoriteStateChanged;
            if (handler != null)
            {
                handler(this, _detail.Preview.Id);
            }
        }

        private async Task TogglePostgresFavoriteAsync()
        {
            if (!_isPostgresMode || _favoriteService == null || _detail == null || _detail.Preview == null || _isFavoriteMutationBusy)
            {
                return;
            }

            int listingId = _detail.Preview.Id;
            bool desiredFavoriteState = !_detail.Preview.IsFavorite;
            SessionContext activeSession = _sessionManager != null ? _sessionManager.CurrentSession : null;

            _isFavoriteMutationBusy = true;
            btnFavorite.Enabled = false;

            if (_favoriteCts == null || _favoriteCts.IsCancellationRequested)
            {
                _favoriteCts = new CancellationTokenSource();
            }

            FavoriteMutationResult result = null;
            try
            {
                result = await _favoriteService.SetFavoriteAsync(listingId, desiredFavoriteState, _favoriteCts.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            finally
            {
                _isFavoriteMutationBusy = false;
                if (!IsDisposed)
                {
                    btnFavorite.Enabled = true;
                }
            }

            if (IsDisposed || !IsHandleCreated ||
                _sessionManager == null || !_sessionManager.IsSessionActive(activeSession))
            {
                return;
            }

            if (result == null || result.SessionInvalidated)
            {
                SessionInvalidated = true;
                MessageBox.Show(
                    this,
                    result != null && !string.IsNullOrWhiteSpace(result.ErrorMessage)
                        ? result.ErrorMessage
                        : "Oturumunuz geçersiz hale geldi. Lütfen tekrar giriş yapın.",
                    "Gaziden — Oturum",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                Close();
                return;
            }

            _detail.Preview.IsFavorite = result.IsFavorite;
            UpdateFavoriteButtonState();

            if (!result.IsSuccess)
            {
                MessageBox.Show(
                    this,
                    string.IsNullOrWhiteSpace(result.ErrorMessage)
                        ? "Favori durumu güncellenemedi."
                        : result.ErrorMessage,
                    "Gaziden",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            FavoriteChangedInSession = true;
            LatestFavoriteState = result.IsFavorite;

            EventHandler<int> handler = FavoriteStateChanged;
            if (handler != null)
            {
                handler(this, listingId);
            }
        }

        private void BtnFavorite_Paint(object sender, PaintEventArgs e)
        {
            bool isFavorite = _detail != null && _detail.Preview != null && _detail.Preview.IsFavorite;
            Rectangle heartRect = new Rectangle(10, (btnFavorite.Height - 20) / 2, 20, 20);
            BrandVisualHelper.DrawHeartIcon(e.Graphics, heartRect, isFavorite);
        }

        private void PicMainVehicle_Paint(object sender, PaintEventArgs e)
        {
            int count = (_detail != null && _detail.GalleryImages != null) ? _detail.GalleryImages.Count : 0;
            if (count == 0)
            {
                using (SolidBrush bg = new SolidBrush(AppTheme.Dark))
                using (Font font = new Font(AppTheme.FontFamilySemibold, 11F, FontStyle.Bold))
                using (SolidBrush fg = new SolidBrush(AppTheme.BrandSlogan))
                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    e.Graphics.FillRectangle(bg, picMainVehicle.ClientRectangle);
                    e.Graphics.DrawString("Bu ilan için görsel bulunmamaktadır.", font, fg, picMainVehicle.ClientRectangle, sf);
                }
                return;
            }

            ListingGalleryImageModel img = _detail.GalleryImages[_currentImageIndex];
            if (img.LocalImage != null)
            {
                BrandVisualHelper.DrawAspectFitImage(e.Graphics, picMainVehicle.ClientRectangle, img.LocalImage);
                return;
            }

            string brand = _detail.Preview != null ? _detail.Preview.Brand : string.Empty;
            string model = _detail.Preview != null ? _detail.Preview.Model : string.Empty;
            int seed = _detail.Preview != null ? _detail.Preview.Id : 0;

            BrandVisualHelper.DrawGalleryVehiclePerspective(
                e.Graphics,
                picMainVehicle.ClientSize,
                brand,
                model,
                img.PerspectiveKey,
                img.Caption,
                seed,
                isThumbnail: false);
        }

        private void Thumbnail_Paint(object sender, PaintEventArgs e)
        {
            Panel thumb = sender as Panel;
            if (thumb == null || !(thumb.Tag is int) || _detail == null || _detail.GalleryImages == null)
            {
                return;
            }

            int idx = (int)thumb.Tag;
            if (idx < 0 || idx >= _detail.GalleryImages.Count)
            {
                return;
            }

            ListingGalleryImageModel img = _detail.GalleryImages[idx];
            if (img.LocalImage != null)
            {
                BrandVisualHelper.DrawAspectFitImage(e.Graphics, thumb.ClientRectangle, img.LocalImage);
            }
            else
            {
                string brand = _detail.Preview != null ? _detail.Preview.Brand : string.Empty;
                string model = _detail.Preview != null ? _detail.Preview.Model : string.Empty;
                int seed = _detail.Preview != null ? _detail.Preview.Id : 0;

                BrandVisualHelper.DrawGalleryVehiclePerspective(
                    e.Graphics,
                    thumb.ClientSize,
                    brand,
                    model,
                    img.PerspectiveKey,
                    img.Caption,
                    seed,
                    isThumbnail: true);
            }

            bool isSelected = idx == _currentImageIndex;
            Color borderColor = isSelected ? AppTheme.Primary : AppTheme.Border;
            int thickness = isSelected ? 3 : 1;
            using (Pen pen = new Pen(borderColor, thickness))
            {
                int offset = thickness / 2;
                e.Graphics.DrawRectangle(
                    pen,
                    offset,
                    offset,
                    Math.Max(1, thumb.Width - thickness),
                    Math.Max(1, thumb.Height - thickness));
            }
        }

        private void PnlBrandIcon_Paint(object sender, PaintEventArgs e)
        {
            Rectangle iconRect = new Rectangle(2, (pnlBrandIcon.Height - 24) / 2, 30, 24);
            BrandVisualHelper.DrawMiniCarIcon(e.Graphics, iconRect, AppTheme.Dark);
        }

        private void PnlSellerAvatar_Paint(object sender, PaintEventArgs e)
        {
            BrandVisualHelper.DrawRoundedCardBorder(e.Graphics, pnlSellerAvatar.Size, AppTheme.Border, 6, 1);
            Rectangle iconRect = new Rectangle(10, 10, 22, 22);
            BrandVisualHelper.DrawNavigationIcon(e.Graphics, iconRect, "profile", AppTheme.Dark);
        }

        private void CardPanel_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            if (panel != null)
            {
                BrandVisualHelper.DrawRoundedCardBorder(e.Graphics, panel.Size, AppTheme.CardBorder, 6, 1);
            }
        }
    }
}
