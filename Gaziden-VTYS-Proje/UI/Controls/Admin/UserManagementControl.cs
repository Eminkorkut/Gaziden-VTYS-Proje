using System;
using System.Collections.Generic;
using System.ComponentModel;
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

namespace Gaziden_VTYS_Proje.UI.Controls.Admin
{
    public partial class UserManagementControl : UserControl
    {
        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        private readonly List<AdminUserListItemModel> _postgresUsers = new List<AdminUserListItemModel>();

        private PreviewAppContext _appContext;
        private SessionContext _sessionContext;
        private AdminUserService _adminUserService;
        private SessionManager _sessionManager;
        private bool _isPostgresMode;
        private int _contextUserId;
        private bool _isInitializing;
        private bool _isModalOpen;
        private bool _isMutationBusy;
        private long _requestSequence;
        private CancellationTokenSource _loadCts;
        private CancellationTokenSource _mutationCts;

        public event EventHandler SessionInvalidated;

        public UserManagementControl()
        {
            InitializeComponent();
            ApplyTheme();

            BrandVisualHelper.EnableDoubleBuffering(dgvUsers);
            BrandVisualHelper.EnableDoubleBuffering(pnlFilterCard);

            PopulateFilterSelectors();
            Disposed += UserManagementControl_Disposed;
        }

        private void ApplyTheme()
        {
            BackColor = AppTheme.Background;
            pnlRoot.BackColor = AppTheme.Background;
            lblTitle.ForeColor = AppTheme.TextPrimary;
            lblDescription.ForeColor = AppTheme.TextSecondary;

            AppTheme.ApplyPrimaryButton(btnCreateUser);
            AppTheme.ApplyPrimaryButton(btnEmptyClear);

            btnRefresh.BackColor = AppTheme.Surface;
            btnRefresh.ForeColor = AppTheme.Dark;
            btnRefresh.FlatAppearance.BorderColor = AppTheme.Border;

            btnFilter.BackColor = AppTheme.Dark;
            btnFilter.ForeColor = AppTheme.Surface;
            btnFilter.FlatAppearance.MouseOverBackColor = AppTheme.DarkHover;

            btnClearFilters.BackColor = AppTheme.Surface;
            btnClearFilters.ForeColor = AppTheme.Dark;
            btnClearFilters.FlatAppearance.BorderColor = AppTheme.Border;

            lblTotalUsers.ForeColor = AppTheme.TextPrimary;
            lblStandardUsers.ForeColor = AppTheme.Dark;
            lblAdminUsers.ForeColor = AppTheme.Success;
            lblInactiveUsers.ForeColor = AppTheme.TextSecondary;

            lblFilterError.ForeColor = AppTheme.Error;
            lblResultCount.ForeColor = AppTheme.Dark;
            miDelete.ForeColor = AppTheme.Error;
        }

        private void PopulateFilterSelectors()
        {
            _isInitializing = true;
            try
            {
                cmbRole.Items.Clear();
                cmbRole.Items.Add("Tümü");
                cmbRole.Items.Add("Standart Kullanıcı");
                cmbRole.Items.Add("Yönetici");
                cmbRole.SelectedIndex = 0;

                cmbStatus.Items.Clear();
                cmbStatus.Items.Add("Tümü");
                cmbStatus.Items.Add("Aktif");
                cmbStatus.Items.Add("Pasif");
                cmbStatus.SelectedIndex = 0;

                cmbSort.Items.Clear();
                cmbSort.Items.Add("En Yeni Kullanıcılar");
                cmbSort.Items.Add("En Eski Kullanıcılar");
                cmbSort.Items.Add("Ad Soyad A–Z");
                cmbSort.Items.Add("Ad Soyad Z–A");
                cmbSort.Items.Add("İlan Sayısı Artan");
                cmbSort.Items.Add("İlan Sayısı Azalan");
                cmbSort.SelectedIndex = 0;
            }
            finally
            {
                _isInitializing = false;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            BrandVisualHelper.ApplyPlaceholder(txtSearch, "Kullanıcı no, ad soyad, e-posta veya telefon ara...");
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
            else if (_appContext != null)
            {
                RefreshData();
            }
        }

        private bool IsInDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode;
        }

        public void SetPostgresServices(AdminUserService adminUserService, SessionManager sessionManager)
        {
            if (adminUserService == null) throw new ArgumentNullException("adminUserService");
            if (sessionManager == null) throw new ArgumentNullException("sessionManager");

            _adminUserService = adminUserService;
            _sessionManager = sessionManager;
            _isPostgresMode = true;
            _appContext = null;
            _sessionContext = sessionManager.CurrentSession;
        }

        public void CancelPendingOperations()
        {
            CancelTokenSourceSafely(_loadCts);
            CancelTokenSourceSafely(_mutationCts);
        }

        public async Task RefreshPostgresAsync()
        {
            if (!_isPostgresMode || _adminUserService == null || IsDisposed)
            {
                return;
            }

            lblFilterError.Text = string.Empty;
            AdminUserFilterCriteria criteria = BuildPostgresFilterCriteria();
            string validationError = criteria.Validate();
            if (validationError != null)
            {
                lblFilterError.Text = validationError;
                return;
            }

            long mySeq = ++_requestSequence;
            CancellationTokenSource cts = ReplaceCancellationSource(ref _loadCts);
            SessionContext activeSession = _sessionManager != null ? _sessionManager.CurrentSession : null;
            lblResultCount.Text = "Kullanıcılar yükleniyor...";

            AdminUserListReadResult result = null;
            try
            {
                result = await _adminUserService.GetUsersAsync(criteria, cts.Token);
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

            if (!result.IsSuccess)
            {
                lblResultCount.Text = "Kullanıcılar yüklenemedi";
                lblFilterError.Text = string.IsNullOrWhiteSpace(result.ErrorMessage)
                    ? "Kullanıcı listesi yüklenirken bir hata oluştu."
                    : result.ErrorMessage;
                return;
            }

            _postgresUsers.Clear();
            if (result.Users != null)
            {
                _postgresUsers.AddRange(result.Users);
            }

            AdminUserListSummary summary = result.Summary ?? new AdminUserListSummary();
            lblTotalUsers.Text = summary.TotalUsers.ToString("N0", TrCulture);
            lblStandardUsers.Text = summary.StandardUsers.ToString("N0", TrCulture);
            lblAdminUsers.Text = summary.AdminUsers.ToString("N0", TrCulture);
            lblInactiveUsers.Text = summary.InactiveUsers.ToString("N0", TrCulture);

            lblResultCount.Text = string.Format(TrCulture, "{0} kullanıcı bulundu", _postgresUsers.Count);

            if (_postgresUsers.Count == 0)
            {
                dgvUsers.Rows.Clear();
                dgvUsers.Visible = false;
                pnlEmptyState.Visible = true;
                btnEmptyClear.Left = Math.Max(16, (pnlEmptyState.Width - btnEmptyClear.Width) / 2);
                return;
            }

            pnlEmptyState.Visible = false;
            dgvUsers.Visible = true;
            PopulatePostgresGrid(_postgresUsers);
        }

        private async void TriggerPostgresRefresh()
        {
            await RefreshPostgresAsync();
        }

        private AdminUserFilterCriteria BuildPostgresFilterCriteria()
        {
            UserRole? role = null;
            if (cmbRole.SelectedIndex == 1) role = UserRole.User;
            else if (cmbRole.SelectedIndex == 2) role = UserRole.Admin;

            UserStatus? status = null;
            if (cmbStatus.SelectedIndex == 1) status = UserStatus.Active;
            else if (cmbStatus.SelectedIndex == 2) status = UserStatus.Inactive;

            AdminUserSortOption sort = AdminUserSortOption.Newest;
            string selectedSort = cmbSort.SelectedItem as string;
            switch (selectedSort)
            {
                case "En Eski Kullanıcılar": sort = AdminUserSortOption.Oldest; break;
                case "Ad Soyad A–Z": sort = AdminUserSortOption.FullNameAsc; break;
                case "Ad Soyad Z–A": sort = AdminUserSortOption.FullNameDesc; break;
                case "İlan Sayısı Artan": sort = AdminUserSortOption.ListingCountAsc; break;
                case "İlan Sayısı Azalan": sort = AdminUserSortOption.ListingCountDesc; break;
            }

            return new AdminUserFilterCriteria
            {
                SearchQuery = txtSearch.Text,
                Role = role,
                Status = status,
                CreatedFrom = dtpStartDate.Checked ? dtpStartDate.Value.Date : (DateTime?)null,
                CreatedTo = dtpEndDate.Checked ? dtpEndDate.Value.Date : (DateTime?)null,
                SortBy = sort
            };
        }

        private void PopulatePostgresGrid(List<AdminUserListItemModel> users)
        {
            dgvUsers.Rows.Clear();

            for (int i = 0; i < users.Count; i++)
            {
                AdminUserListItemModel user = users[i];
                int rowIndex = dgvUsers.Rows.Add(
                    user.Initials,
                    "#" + user.UserId.ToString(TrCulture),
                    user.FullName,
                    user.Email ?? string.Empty,
                    user.Phone ?? string.Empty,
                    user.Role.ToTurkishText(),
                    user.Status.ToTurkishText(),
                    user.TotalListings.ToString("N0", TrCulture),
                    user.CreatedAt.ToLocalTime().ToString("dd.MM.yyyy", TrCulture));

                dgvUsers.Rows[rowIndex].Tag = user.UserId;
            }

            dgvUsers.ClearSelection();
        }

        public void SetContext(PreviewAppContext appContext, SessionContext sessionContext)
        {
            _appContext = appContext;
            _sessionContext = sessionContext;
            _isPostgresMode = false;

            if (!IsInDesignMode() && _appContext != null)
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

            if (_appContext == null || _appContext.UserStore == null)
            {
                return;
            }

            IReadOnlyList<UserPreviewModel> allUsers = _appContext.UserStore.GetAllUsers();

            lblTotalUsers.Text = allUsers.Count.ToString("N0", TrCulture);
            lblStandardUsers.Text = allUsers.Count(u => u.Role == UserRole.User).ToString("N0", TrCulture);
            lblAdminUsers.Text = allUsers.Count(u => u.Role == UserRole.Admin).ToString("N0", TrCulture);
            lblInactiveUsers.Text = allUsers.Count(u => u.Status == UserStatus.Inactive).ToString("N0", TrCulture);

            ApplyFiltersAndRender(allUsers);
        }

        public void ClearFilters()
        {
            _isInitializing = true;
            try
            {
                txtSearch.Text = string.Empty;
                cmbRole.SelectedIndex = 0;
                cmbStatus.SelectedIndex = 0;
                cmbSort.SelectedIndex = 0;
                dtpStartDate.Checked = false;
                dtpEndDate.Checked = false;
                lblFilterError.Text = string.Empty;
            }
            finally
            {
                _isInitializing = false;
            }

            RefreshData();
        }

        private void ApplyFiltersAndRender(IReadOnlyList<UserPreviewModel> allUsers)
        {
            lblFilterError.Text = string.Empty;

            if (dtpStartDate.Checked && dtpEndDate.Checked && dtpStartDate.Value.Date > dtpEndDate.Value.Date)
            {
                lblFilterError.Text = "Başlangıç tarihi bitiş tarihinden sonra olamaz.";
                return;
            }

            IEnumerable<UserPreviewModel> query = allUsers;

            string search = (txtSearch.Text ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(search))
            {
                CompareInfo compare = TrCulture.CompareInfo;
                string cleanIdSearch = search.TrimStart('#');

                query = query.Where(u =>
                    u.Id.ToString(TrCulture).IndexOf(cleanIdSearch, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    compare.IndexOf(u.FirstName ?? string.Empty, search, CompareOptions.IgnoreCase) >= 0 ||
                    compare.IndexOf(u.LastName ?? string.Empty, search, CompareOptions.IgnoreCase) >= 0 ||
                    compare.IndexOf(u.FullName ?? string.Empty, search, CompareOptions.IgnoreCase) >= 0 ||
                    compare.IndexOf(u.Email ?? string.Empty, search, CompareOptions.IgnoreCase) >= 0 ||
                    (u.Phone ?? string.Empty).Replace(" ", string.Empty).IndexOf(search.Replace(" ", string.Empty), StringComparison.OrdinalIgnoreCase) >= 0);
            }

            if (cmbRole.SelectedIndex == 1) query = query.Where(u => u.Role == UserRole.User);
            else if (cmbRole.SelectedIndex == 2) query = query.Where(u => u.Role == UserRole.Admin);

            if (cmbStatus.SelectedIndex == 1) query = query.Where(u => u.Status == UserStatus.Active);
            else if (cmbStatus.SelectedIndex == 2) query = query.Where(u => u.Status == UserStatus.Inactive);

            if (dtpStartDate.Checked)
            {
                DateTime start = dtpStartDate.Value.Date;
                query = query.Where(u => u.CreatedAt.Date >= start);
            }

            if (dtpEndDate.Checked)
            {
                DateTime end = dtpEndDate.Value.Date;
                query = query.Where(u => u.CreatedAt.Date <= end);
            }

            List<UserPreviewModel> sorted = ApplySorting(query).ToList();

            lblResultCount.Text = string.Format(TrCulture, "{0} kullanıcı bulundu", sorted.Count);

            if (sorted.Count == 0)
            {
                dgvUsers.Rows.Clear();
                dgvUsers.Visible = false;
                pnlEmptyState.Visible = true;
                btnEmptyClear.Left = Math.Max(16, (pnlEmptyState.Width - btnEmptyClear.Width) / 2);
                return;
            }

            pnlEmptyState.Visible = false;
            dgvUsers.Visible = true;
            PopulateGrid(sorted);
        }

        private IEnumerable<UserPreviewModel> ApplySorting(IEnumerable<UserPreviewModel> source)
        {
            StringComparer trCmp = StringComparer.Create(TrCulture, true);
            string selectedSort = cmbSort.SelectedItem as string;

            switch (selectedSort)
            {
                case "En Eski Kullanıcılar":
                    return source.OrderBy(u => u.CreatedAt).ThenBy(u => u.Id);
                case "Ad Soyad A–Z":
                    return source.OrderBy(u => u.FullName, trCmp).ThenBy(u => u.Id);
                case "Ad Soyad Z–A":
                    return source.OrderByDescending(u => u.FullName, trCmp).ThenBy(u => u.Id);
                case "İlan Sayısı Artan":
                    return source.OrderBy(u => GetListingCount(u.Id)).ThenBy(u => u.FullName, trCmp);
                case "İlan Sayısı Azalan":
                    return source.OrderByDescending(u => GetListingCount(u.Id)).ThenBy(u => u.FullName, trCmp);
                default:
                    return source.OrderByDescending(u => u.CreatedAt).ThenByDescending(u => u.Id);
            }
        }

        private int GetListingCount(int userId)
        {
            if (_appContext == null || _appContext.ListingStore == null)
            {
                return 0;
            }

            return _appContext.ListingStore.GetByOwnerId(userId).Count;
        }

        private void PopulateGrid(List<UserPreviewModel> users)
        {
            dgvUsers.Rows.Clear();

            foreach (UserPreviewModel user in users)
            {
                int listingCount = GetListingCount(user.Id);
                int rowIndex = dgvUsers.Rows.Add(
                    user.Initials,
                    "#" + user.Id.ToString(TrCulture),
                    user.FullName,
                    user.Email ?? string.Empty,
                    user.Phone ?? string.Empty,
                    user.Role.ToTurkishText(),
                    user.Status.ToTurkishText(),
                    listingCount.ToString("N0", TrCulture),
                    user.CreatedAt.ToString("dd.MM.yyyy", TrCulture));

                dgvUsers.Rows[rowIndex].Tag = user.Id;
            }

            dgvUsers.ClearSelection();
        }

        private bool TryGetRowUserId(int rowIndex, out int userId)
        {
            userId = 0;
            if (rowIndex < 0 || rowIndex >= dgvUsers.Rows.Count)
            {
                return false;
            }

            object tag = dgvUsers.Rows[rowIndex].Tag;
            if (tag is int)
            {
                userId = (int)tag;
                return true;
            }

            return false;
        }

        private void ShowActionsMenuForUser(int userId, Point location)
        {
            if (_isPostgresMode)
            {
                AdminUserListItemModel pgUser = _postgresUsers.FirstOrDefault(x => x.UserId == userId);
                if (pgUser == null)
                {
                    return;
                }

                SessionContext active = _sessionManager != null ? _sessionManager.CurrentSession : null;
                _contextUserId = userId;
                bool isSelfPg = active != null && active.UserId == userId;
                bool isActivePg = pgUser.Status == UserStatus.Active;

                miChangeRole.Text = pgUser.Role == UserRole.Admin
                    ? "Rolü Değiştir (Standart Kullanıcı Yap)"
                    : "Rolü Değiştir (Yönetici Yap)";
                miChangeRole.Enabled = !isSelfPg && !_isMutationBusy;

                miDeactivate.Visible = isActivePg;
                miDeactivate.Enabled = !isSelfPg && !_isMutationBusy;

                miActivate.Visible = !isActivePg;
                miActivate.Enabled = !_isMutationBusy;

                miDelete.Enabled = !isSelfPg && !_isMutationBusy;

                cmsUserActions.Show(dgvUsers, location);
                return;
            }

            if (_appContext == null)
            {
                return;
            }

            UserPreviewModel user = _appContext.UserStore.GetById(userId);
            if (user == null)
            {
                return;
            }

            _contextUserId = userId;
            bool isSelf = _sessionContext != null && _sessionContext.UserId == userId;
            bool isActive = user.Status == UserStatus.Active;

            miChangeRole.Text = user.Role == UserRole.Admin
                ? "Rolü Değiştir (Standart Kullanıcı Yap)"
                : "Rolü Değiştir (Yönetici Yap)";
            miChangeRole.Enabled = !isSelf;

            miDeactivate.Visible = isActive;
            miDeactivate.Enabled = !isSelf;

            miActivate.Visible = !isActive;
            miActivate.Enabled = true;

            miDelete.Enabled = !isSelf;

            cmsUserActions.Show(dgvUsers, location);
        }

        public void OpenCreateUserDialog()
        {
            if (_isModalOpen)
            {
                return;
            }

            if (_isPostgresMode)
            {
                if (_adminUserService == null || _sessionManager == null) return;
                _isModalOpen = true;
                bool invalidated = false;
                bool created = false;
                try
                {
                    using (CreateUserForm form = new CreateUserForm(_adminUserService, _sessionManager))
                    {
                        DialogResult dr = form.ShowDialog(FindForm());
                        invalidated = form.SessionInvalidated;
                        created = dr == DialogResult.OK && form.CreatedUserId > 0;
                    }
                }
                finally
                {
                    _isModalOpen = false;
                }

                if (invalidated)
                {
                    RaiseSessionInvalidated();
                    return;
                }

                if (created)
                {
                    TriggerPostgresRefresh();
                }
                return;
            }

            if (_appContext == null)
            {
                return;
            }

            _isModalOpen = true;
            try
            {
                using (CreateUserForm form = new CreateUserForm(_appContext.UserStore, _sessionContext))
                {
                    if (form.ShowDialog(FindForm()) == DialogResult.OK)
                    {
                        RefreshData();
                    }
                }
            }
            finally
            {
                _isModalOpen = false;
            }
        }

        public void OpenEditUserDialog(int userId)
        {
            if (_isModalOpen)
            {
                return;
            }

            if (_isPostgresMode)
            {
                if (_adminUserService == null || _sessionManager == null) return;
                _isModalOpen = true;
                bool invalidated = false;
                bool saved = false;
                try
                {
                    using (EditUserForm form = new EditUserForm(_adminUserService, _sessionManager, userId))
                    {
                        DialogResult dr = form.ShowDialog(FindForm());
                        invalidated = form.SessionInvalidated;
                        saved = dr == DialogResult.OK && form.WasSaved;
                    }
                }
                finally
                {
                    _isModalOpen = false;
                }

                if (invalidated)
                {
                    RaiseSessionInvalidated();
                    return;
                }

                if (saved)
                {
                    TriggerPostgresRefresh();
                }
                return;
            }

            if (_appContext == null)
            {
                return;
            }

            _isModalOpen = true;
            try
            {
                using (EditUserForm form = new EditUserForm(_appContext.UserStore, _sessionContext, userId))
                {
                    if (!form.LoadedSuccessfully)
                    {
                        MessageBox.Show("Kullanıcı bulunamadı.", "Gaziden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (form.ShowDialog(FindForm()) == DialogResult.OK)
                    {
                        RefreshData();
                    }
                }
            }
            finally
            {
                _isModalOpen = false;
            }
        }

        public void OpenUserDetailDialog(int userId)
        {
            if (_isModalOpen)
            {
                return;
            }

            if (_isPostgresMode)
            {
                if (_adminUserService == null || _sessionManager == null) return;
                _isModalOpen = true;
                bool invalidated = false;
                try
                {
                    using (UserDetailForm form = new UserDetailForm(_adminUserService, _sessionManager, userId))
                    {
                        form.ShowDialog(FindForm());
                        invalidated = form.SessionInvalidated;
                    }
                }
                finally
                {
                    _isModalOpen = false;
                }

                if (invalidated)
                {
                    RaiseSessionInvalidated();
                }
                return;
            }

            if (_appContext == null)
            {
                return;
            }

            _isModalOpen = true;
            try
            {
                using (UserDetailForm form = new UserDetailForm(_appContext, userId))
                {
                    if (!form.LoadedSuccessfully)
                    {
                        MessageBox.Show("Kullanıcı bulunamadı.", "Gaziden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    form.ShowDialog(FindForm());
                }
            }
            finally
            {
                _isModalOpen = false;
            }
        }

        private async Task ExecutePostgresMutationAsync(Func<CancellationToken, Task<AdminUserMutationResult>> action, string fallbackError)
        {
            if (_isMutationBusy || _adminUserService == null)
            {
                return;
            }

            SessionContext activeSession = _sessionManager != null ? _sessionManager.CurrentSession : null;
            _isMutationBusy = true;
            UseWaitCursor = true;
            if (_mutationCts == null || _mutationCts.IsCancellationRequested)
            {
                _mutationCts = new CancellationTokenSource();
            }

            AdminUserMutationResult result = null;
            try
            {
                result = await action(_mutationCts.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            finally
            {
                _isMutationBusy = false;
                if (!IsDisposed) UseWaitCursor = false;
            }

            if (IsDisposed || !IsHandleCreated) return;

            if (result == null || result.SessionInvalidated ||
                _sessionManager == null || !_sessionManager.IsSessionActive(activeSession))
            {
                RaiseSessionInvalidated();
                return;
            }

            if (!result.IsSuccess)
            {
                MessageBox.Show(
                    this,
                    string.IsNullOrWhiteSpace(result.ErrorMessage) ? fallbackError : result.ErrorMessage,
                    "Gaziden",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            await RefreshPostgresAsync();
        }

        private void BtnCreateUser_Click(object sender, EventArgs e)
        {
            OpenCreateUserDialog();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void BtnFilter_Click(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void BtnClearFilters_Click(object sender, EventArgs e)
        {
            ClearFilters();
        }

        private void FilterControl_Changed(object sender, EventArgs e)
        {
            if (!_isInitializing)
            {
                RefreshData();
            }
        }

        private void TxtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                RefreshData();
            }
        }

        private void DgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (dgvUsers.Columns[e.ColumnIndex].Name == "colActions")
            {
                int userId;
                if (TryGetRowUserId(e.RowIndex, out userId))
                {
                    Rectangle rect = dgvUsers.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true);
                    ShowActionsMenuForUser(userId, new Point(rect.Left, rect.Bottom));
                }
            }
        }

        private void DgvUsers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int userId;
            if (TryGetRowUserId(e.RowIndex, out userId))
            {
                OpenUserDetailDialog(userId);
            }
        }

        private void DgvUsers_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvUsers.ClearSelection();
                dgvUsers.Rows[e.RowIndex].Selected = true;

                int userId;
                if (TryGetRowUserId(e.RowIndex, out userId))
                {
                    Point pt = dgvUsers.PointToClient(Cursor.Position);
                    ShowActionsMenuForUser(userId, pt);
                }
            }
        }

        private void DgvUsers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null) return;

            string colName = dgvUsers.Columns[e.ColumnIndex].Name;
            string val = e.Value.ToString();

            if (colName == "colAvatar")
            {
                e.CellStyle.BackColor = AppTheme.Dark;
                e.CellStyle.ForeColor = AppTheme.Primary;
            }
            else if (colName == "colRole")
            {
                if (val == "Yönetici")
                {
                    e.CellStyle.ForeColor = AppTheme.Dark;
                    e.CellStyle.BackColor = Color.FromArgb(255, 247, 204);
                }
                else
                {
                    e.CellStyle.ForeColor = AppTheme.TextSecondary;
                }
            }
            else if (colName == "colStatus")
            {
                e.CellStyle.ForeColor = val == "Aktif" ? AppTheme.Success : AppTheme.TextSecondary;
            }
        }

        private void MiView_Click(object sender, EventArgs e)
        {
            OpenUserDetailDialog(_contextUserId);
        }

        private void MiEdit_Click(object sender, EventArgs e)
        {
            OpenEditUserDialog(_contextUserId);
        }

        private async void MiChangeRole_Click(object sender, EventArgs e)
        {
            if (_isPostgresMode)
            {
                AdminUserListItemModel pgUser = _postgresUsers.FirstOrDefault(x => x.UserId == _contextUserId);
                if (pgUser == null) return;

                UserRole targetRolePg = pgUser.Role == UserRole.Admin ? UserRole.User : UserRole.Admin;
                string promptPg = string.Format(
                    TrCulture,
                    "{0} (#{1}) kullanıcısının rolünü '{2}' konumundan '{3}' konumuna değiştirmek istediğinizden emin misiniz?",
                    pgUser.FullName,
                    pgUser.UserId,
                    pgUser.Role.ToTurkishText(),
                    targetRolePg.ToTurkishText());

                if (MessageBox.Show(this, promptPg, "Gaziden - Rol Değişikliği Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                {
                    return;
                }

                await ExecutePostgresMutationAsync(ct => _adminUserService.ChangeRoleAsync(_contextUserId, targetRolePg, ct), "Rol değiştirilemedi.");
                return;
            }

            if (_appContext == null) return;
            UserPreviewModel user = _appContext.UserStore.GetById(_contextUserId);
            if (user == null) return;

            UserRole targetRole = user.Role == UserRole.Admin ? UserRole.User : UserRole.Admin;
            string prompt = string.Format(
                TrCulture,
                "{0} (#{1}) kullanıcısının rolünü '{2}' konumundan '{3}' konumuna değiştirmek istediğinizden emin misiniz?",
                user.FullName,
                user.Id,
                user.Role.ToTurkishText(),
                targetRole.ToTurkishText());

            if (MessageBox.Show(prompt, "Gaziden - Rol Değişikliği Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            string errorMessage;
            if (!_appContext.UserStore.ChangeRole(_sessionContext, _contextUserId, targetRole, out errorMessage))
            {
                MessageBox.Show(errorMessage ?? "Rol değiştirilemedi.", "Gaziden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RefreshData();
        }

        private async void MiDeactivate_Click(object sender, EventArgs e)
        {
            if (_isPostgresMode)
            {
                AdminUserListItemModel pgUser = _postgresUsers.FirstOrDefault(x => x.UserId == _contextUserId);
                if (pgUser == null) return;

                if (MessageBox.Show(
                    this,
                    string.Format(TrCulture, "{0} (#{1}) hesabını pasifleştirmek istediğinizden emin misiniz?\n\nPasifleştirilen kullanıcının ilanları silinmez ancak aktif satış listesinde gizlenir.", pgUser.FullName, pgUser.UserId),
                    "Gaziden - Hesap Pasifleştirme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                {
                    return;
                }

                await ExecutePostgresMutationAsync(ct => _adminUserService.ChangeStatusAsync(_contextUserId, UserStatus.Inactive, ct), "Hesap pasifleştirilemedi.");
                return;
            }

            if (_appContext == null) return;
            UserPreviewModel user = _appContext.UserStore.GetById(_contextUserId);
            if (user == null) return;

            if (MessageBox.Show(
                string.Format(TrCulture, "{0} (#{1}) hesabını pasifleştirmek istediğinizden emin misiniz?\n\nPasifleştirilen kullanıcının ilanları silinmez ancak aktif satış listesinde gizlenir.", user.FullName, user.Id),
                "Gaziden - Hesap Pasifleştirme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            string errorMessage;
            if (!_appContext.UserStore.ChangeStatus(_sessionContext, _contextUserId, UserStatus.Inactive, out errorMessage))
            {
                MessageBox.Show(errorMessage ?? "Hesap pasifleştirilemedi.", "Gaziden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RefreshData();
        }

        private async void MiActivate_Click(object sender, EventArgs e)
        {
            if (_isPostgresMode)
            {
                await ExecutePostgresMutationAsync(ct => _adminUserService.ChangeStatusAsync(_contextUserId, UserStatus.Active, ct), "Hesap etkinleştirilemedi.");
                return;
            }

            if (_appContext == null) return;

            string errorMessage;
            if (!_appContext.UserStore.ChangeStatus(_sessionContext, _contextUserId, UserStatus.Active, out errorMessage))
            {
                MessageBox.Show(errorMessage ?? "Hesap etkinleştirilemedi.", "Gaziden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RefreshData();
        }

        private async void MiDelete_Click(object sender, EventArgs e)
        {
            if (_isPostgresMode)
            {
                AdminUserListItemModel pgUser = _postgresUsers.FirstOrDefault(x => x.UserId == _contextUserId);
                if (pgUser == null) return;

                if (MessageBox.Show(
                    this,
                    string.Format(TrCulture, "{0} (#{1}) kullanıcısını kalıcı olarak silmek istediğinizden emin misiniz?\n\nNot: İlanı veya moderasyon geçmişi bulunan kullanıcılar veri bütünlüğü gereği silinemez.", pgUser.FullName, pgUser.UserId),
                    "Gaziden - Kullanıcı Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                {
                    return;
                }

                await ExecutePostgresMutationAsync(ct => _adminUserService.DeleteUserAsync(_contextUserId, ct), "Kullanıcı silinemedi.");
                return;
            }

            if (_appContext == null) return;
            UserPreviewModel user = _appContext.UserStore.GetById(_contextUserId);
            if (user == null) return;

            if (MessageBox.Show(
                string.Format(TrCulture, "{0} (#{1}) kullanıcısını kalıcı olarak silmek istediğinizden emin misiniz?\n\nBu işlem geri alınamaz.", user.FullName, user.Id),
                "Gaziden - Kullanıcı Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            string errorMessage;
            if (!_appContext.UserStore.DeleteUser(_sessionContext, _contextUserId, _appContext.ListingStore, _appContext.FavoriteStore, out errorMessage))
            {
                MessageBox.Show(errorMessage ?? "Kullanıcı silinemedi.", "Gaziden", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RefreshData();
        }

        private void RaiseSessionInvalidated()
        {
            EventHandler handler = SessionInvalidated;
            if (handler != null) handler(this, EventArgs.Empty);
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
            if (cts == null) return;
            try
            {
                if (!cts.IsCancellationRequested) cts.Cancel();
            }
            catch (ObjectDisposedException) { }
        }

        private void UserManagementControl_Disposed(object sender, EventArgs e)
        {
            CancelPendingOperations();
            if (_loadCts != null) { _loadCts.Dispose(); _loadCts = null; }
            if (_mutationCts != null) { _mutationCts.Dispose(); _mutationCts = null; }
        }

        private void StatIcon_Paint(object sender, PaintEventArgs e)
        {
            Panel p = sender as Panel;
            if (p == null) return;
            string key = p.Tag as string;
            if (string.IsNullOrEmpty(key)) return;

            Color color = AppTheme.Dark;
            if (key == "shield") color = AppTheme.Success;
            else if (key == "dashboard") color = AppTheme.TextSecondary;

            BrandVisualHelper.DrawNavigationIcon(e.Graphics, new Rectangle(2, 2, p.Width - 4, p.Height - 4), key, color);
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
