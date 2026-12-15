using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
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
    public partial class UserDetailForm : Form
    {
        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        private readonly AdminUserService _adminUserService;
        private readonly SessionManager _sessionManager;
        private readonly bool _isPostgresMode;
        private readonly int _targetUserId;
        private CancellationTokenSource _loadCts;

        public bool LoadedSuccessfully { get; private set; }
        public bool SessionInvalidated { get; private set; }

        public UserDetailForm()
            : this(null, 0)
        {
        }

        public UserDetailForm(PreviewAppContext appContext, int userId)
        {
            InitializeComponent();
            ApplyTheme();

            if (appContext != null && userId > 0)
            {
                LoadDetails(appContext, userId);
            }
        }

        public UserDetailForm(AdminUserService adminUserService, SessionManager sessionManager, int userId)
        {
            if (adminUserService == null) throw new ArgumentNullException("adminUserService");
            if (sessionManager == null) throw new ArgumentNullException("sessionManager");

            _adminUserService = adminUserService;
            _sessionManager = sessionManager;
            _targetUserId = userId;
            _isPostgresMode = true;

            InitializeComponent();
            ApplyTheme();
            lblTitle.Text = "Kullanıcı bilgileri yükleniyor...";
            lblSubtitle.Text = string.Empty;
            Shown += UserDetailForm_Shown;
            FormClosing += UserDetailForm_FormClosing;
        }

        private async void UserDetailForm_Shown(object sender, EventArgs e)
        {
            if (!_isPostgresMode)
            {
                return;
            }

            await LoadPostgresDetailsAsync();
        }

        private async Task LoadPostgresDetailsAsync()
        {
            SessionContext activeSession = _sessionManager != null ? _sessionManager.CurrentSession : null;
            _loadCts = new CancellationTokenSource();
            UseWaitCursor = true;

            AdminUserDetailReadResult result = null;
            try
            {
                result = await _adminUserService.GetUserDetailAsync(_targetUserId, _loadCts.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            finally
            {
                if (!IsDisposed) UseWaitCursor = false;
            }

            if (IsDisposed || !IsHandleCreated) return;

            if (result == null || result.SessionInvalidated ||
                _sessionManager == null || !_sessionManager.IsSessionActive(activeSession))
            {
                SessionInvalidated = true;
                Close();
                return;
            }

            if (!result.IsSuccess || result.Detail == null || result.Detail.User == null)
            {
                MessageBox.Show(
                    this,
                    string.IsNullOrWhiteSpace(result.ErrorMessage) ? "Kullanıcı bulunamadı." : result.ErrorMessage,
                    "Gaziden",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                Close();
                return;
            }

            BindPostgresDetail(result.Detail);
        }

        private void BindPostgresDetail(AdminUserDetailModel detail)
        {
            AdminUserListItemModel user = detail.User;

            Text = string.Format(TrCulture, "Gaziden - Kullanıcı Detayı (#{0})", user.UserId);
            lblTitle.Text = user.FullName;
            lblSubtitle.Text = string.Format(TrCulture, "#{0} • {1} • {2}", user.UserId, user.Role.ToTurkishText(), user.Status.ToTurkishText());

            tlpPersonal.Controls.Clear();
            AddPersonalPair(0, 0, "Kullanıcı No:", "#" + user.UserId.ToString(TrCulture));
            AddPersonalPair(2, 0, "Ad Soyad:", user.FullName);
            AddPersonalPair(0, 1, "E-posta:", user.Email ?? "Belirtilmemiş");
            AddPersonalPair(2, 1, "Telefon:", user.Phone ?? "Belirtilmemiş");
            AddPersonalPair(0, 2, "Rol:", user.Role.ToTurkishText());
            AddPersonalPair(2, 2, "Hesap Durumu:", user.Status.ToTurkishText());
            AddPersonalPair(0, 3, "Üyelik Tarihi:", user.CreatedAt.ToLocalTime().ToString("dd.MM.yyyy", TrCulture));
            AddPersonalPair(2, 3, "Son Güncelleme:", user.UpdatedAt.HasValue ? user.UpdatedAt.Value.ToLocalTime().ToString("dd.MM.yyyy HH:mm", TrCulture) : "Güncellenmedi");

            tlpStats.Controls.Clear();
            AddMiniStatCard(0, "Toplam İlan", user.TotalListings, AppTheme.TextPrimary);
            AddMiniStatCard(1, "Aktif İlan", user.ActiveListings, AppTheme.Success);
            AddMiniStatCard(2, "Pasif İlan", user.InactiveListings, AppTheme.TextSecondary);
            AddMiniStatCard(3, "Satılan İlan", user.SoldListings, AppTheme.Dark);
            AddMiniStatCard(4, "Favori Sayısı", user.FavoriteCount, AppTheme.Error);

            dgvUserListings.Rows.Clear();
            if (detail.Listings == null || detail.Listings.Count == 0)
            {
                dgvUserListings.Visible = false;
                lblEmptyListings.Visible = true;
            }
            else
            {
                lblEmptyListings.Visible = false;
                dgvUserListings.Visible = true;

                for (int i = 0; i < detail.Listings.Count; i++)
                {
                    AdminUserListingSummaryItem item = detail.Listings[i];
                    dgvUserListings.Rows.Add(
                        "#" + item.ListingId.ToString(TrCulture),
                        item.Title ?? string.Empty,
                        string.Format(TrCulture, "{0} {1}", item.BrandName, item.ModelName).Trim(),
                        string.Format(TrCulture, "{0:N0} TL", item.Price),
                        item.CreatedAt.ToLocalTime().ToString("dd.MM.yyyy", TrCulture),
                        item.Status.ToTurkishText());
                }

                dgvUserListings.ClearSelection();
            }

            LoadedSuccessfully = true;
        }

        private void UserDetailForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_loadCts != null)
            {
                try { _loadCts.Cancel(); } catch (ObjectDisposedException) { }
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
        }

        private void ApplyTheme()
        {
            BackColor = AppTheme.Background;
            pnlHeader.BackColor = AppTheme.Primary;
            lblTitle.ForeColor = AppTheme.Dark;
            lblSubtitle.ForeColor = AppTheme.Dark;
            btnClose.BackColor = AppTheme.Dark;
            btnClose.ForeColor = AppTheme.Surface;
            btnClose.FlatAppearance.MouseOverBackColor = AppTheme.DarkHover;
            pnlBody.BackColor = AppTheme.Background;
            pnlPersonalCard.BackColor = AppTheme.Surface;
            pnlListingsCard.BackColor = AppTheme.Surface;
        }

        private void LoadDetails(PreviewAppContext appContext, int userId)
        {
            UserPreviewModel user = appContext.UserStore.GetById(userId);
            if (user == null)
            {
                LoadedSuccessfully = false;
                return;
            }

            Text = string.Format(TrCulture, "Gaziden - Kullanıcı Detayı (#{0})", user.Id);
            lblTitle.Text = user.FullName;
            lblSubtitle.Text = string.Format(TrCulture, "#{0} • {1} • {2}", user.Id, user.Role.ToTurkishText(), user.Status.ToTurkishText());

            tlpPersonal.Controls.Clear();
            AddPersonalPair(0, 0, "Kullanıcı No:", "#" + user.Id.ToString(TrCulture));
            AddPersonalPair(2, 0, "Ad Soyad:", user.FullName);
            AddPersonalPair(0, 1, "E-posta:", user.Email ?? "Belirtilmemiş");
            AddPersonalPair(2, 1, "Telefon:", user.Phone ?? "Belirtilmemiş");
            AddPersonalPair(0, 2, "Rol:", user.Role.ToTurkishText());
            AddPersonalPair(2, 2, "Hesap Durumu:", user.Status.ToTurkishText());
            AddPersonalPair(0, 3, "Üyelik Tarihi:", user.CreatedAt.ToString("dd.MM.yyyy", TrCulture));
            AddPersonalPair(2, 3, "Son Güncelleme:", user.UpdatedAt.HasValue ? user.UpdatedAt.Value.ToString("dd.MM.yyyy HH:mm", TrCulture) : "Güncellenmedi");

            IReadOnlyList<ListingPreviewModel> listings = appContext.ListingStore.GetByOwnerId(userId);
            int total = listings.Count;
            int active = listings.Count(x => x.Status == ListingStatus.Active);
            int inactive = listings.Count(x => x.Status == ListingStatus.Inactive);
            int sold = listings.Count(x => x.Status == ListingStatus.Sold);
            int favorites = appContext.FavoriteStore.GetFavoritesByUserId(userId).Count;

            tlpStats.Controls.Clear();
            AddMiniStatCard(0, "Toplam İlan", total, AppTheme.TextPrimary);
            AddMiniStatCard(1, "Aktif İlan", active, AppTheme.Success);
            AddMiniStatCard(2, "Pasif İlan", inactive, AppTheme.TextSecondary);
            AddMiniStatCard(3, "Satılan İlan", sold, AppTheme.Dark);
            AddMiniStatCard(4, "Favori Sayısı", favorites, AppTheme.Error);

            dgvUserListings.Rows.Clear();
            if (listings.Count == 0)
            {
                dgvUserListings.Visible = false;
                lblEmptyListings.Visible = true;
            }
            else
            {
                lblEmptyListings.Visible = false;
                dgvUserListings.Visible = true;

                foreach (ListingPreviewModel item in listings.OrderByDescending(x => x.ListingDate).ThenByDescending(x => x.Id))
                {
                    dgvUserListings.Rows.Add(
                        "#" + item.Id.ToString(TrCulture),
                        item.Title ?? string.Empty,
                        string.Format(TrCulture, "{0} {1}", item.Brand, item.Model).Trim(),
                        string.Format(TrCulture, "{0:N0} TL", item.Price),
                        item.ListingDate.ToString("dd.MM.yyyy", TrCulture),
                        item.Status.ToTurkishText());
                }

                dgvUserListings.ClearSelection();
            }

            LoadedSuccessfully = true;
        }

        private void AddPersonalPair(int col, int row, string caption, string value)
        {
            Label lblCap = new Label();
            lblCap.Dock = DockStyle.Fill;
            lblCap.Font = new Font(AppTheme.FontFamilySemibold, 9F, FontStyle.Bold);
            lblCap.ForeColor = AppTheme.TextSecondary;
            lblCap.Text = caption;
            lblCap.TextAlign = ContentAlignment.MiddleLeft;

            Label lblVal = new Label();
            lblVal.AutoEllipsis = true;
            lblVal.Dock = DockStyle.Fill;
            lblVal.Font = new Font(AppTheme.FontFamily, 9.25F, FontStyle.Regular);
            lblVal.ForeColor = AppTheme.TextPrimary;
            lblVal.Text = value;
            lblVal.TextAlign = ContentAlignment.MiddleLeft;

            tlpPersonal.Controls.Add(lblCap, col, row);
            tlpPersonal.Controls.Add(lblVal, col + 1, row);
        }

        private void AddMiniStatCard(int col, string caption, long value, Color valueColor)
        {
            Panel card = new Panel();
            card.BackColor = AppTheme.Surface;
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(col == 0 ? 0 : 6, 0, col == 4 ? 0 : 6, 0);
            card.Paint += (s, e) => BrandVisualHelper.DrawRoundedCardBorder(e.Graphics, card.Size, AppTheme.CardBorder, 6, 1);

            Label lblCap = new Label();
            lblCap.AutoSize = true;
            lblCap.Font = new Font(AppTheme.FontFamily, 8.25F);
            lblCap.ForeColor = AppTheme.TextSecondary;
            lblCap.Location = new Point(12, 8);
            lblCap.Text = caption;

            Label lblVal = new Label();
            lblVal.AutoSize = true;
            lblVal.Font = new Font(AppTheme.FontFamily, 15F, FontStyle.Bold);
            lblVal.ForeColor = valueColor;
            lblVal.Location = new Point(10, 28);
            lblVal.Text = value.ToString("N0", TrCulture);

            card.Controls.Add(lblCap);
            card.Controls.Add(lblVal);
            tlpStats.Controls.Add(card, col, 0);
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
