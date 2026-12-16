using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.Data.Mock;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.Services;
using Gaziden_VTYS_Proje.UI.Controls.Admin;
using Gaziden_VTYS_Proje.UI.Theme;

namespace Gaziden_VTYS_Proje
{
    public partial class AdminForm : Form
    {
        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        private readonly bool _isPostgresMode;
        private readonly AppServiceContainer _serviceContainer;
        private readonly PreviewAppContext _appContext;
        private readonly bool _ownsAppContext;
        private SessionContext _sessionContext;
        private readonly Font _navFontActive = new Font(AppTheme.FontFamilySemibold, 9.75F, FontStyle.Bold);
        private readonly Font _navFontRegular = new Font(AppTheme.FontFamily, 9.75F, FontStyle.Regular);

        private AdminDashboardControl _dashboardControl;
        private UserManagementControl _userManagementControl;
        private ListingManagementControl _listingManagementControl;
        private VehicleManagementControl _vehicleManagementControl;
        private ReportsControl _reportsControl;
        private UserControl _activeControl;
        private Button _activeNavButton;
        private bool _resourcesCleaned;

        public bool ClosedByLogout { get; private set; }
        public bool ClosedBySessionInvalidation { get; private set; }

        public bool IsPostgresMode
        {
            get { return _isPostgresMode; }
        }

        public PreviewAppContext AppContext
        {
            get { return _appContext; }
        }

        public SessionContext Session
        {
            get { return _sessionContext; }
        }

        public static bool CanOpenForSession(SessionContext session)
        {
            return session != null && session.IsAdmin;
        }

        public AdminForm()
            : this(null, SessionContext.CreatePreviewAdminSession(InMemoryUserStore.PreviewAdminUserId))
        {
        }

        public AdminForm(AppServiceContainer serviceContainer)
        {
            if (serviceContainer == null)
            {
                throw new ArgumentNullException("serviceContainer");
            }

            SessionContext session = serviceContainer.SessionManager.RequireAdminSession();

            _serviceContainer = serviceContainer;
            _isPostgresMode = true;
            _appContext = null;
            _ownsAppContext = false;
            _sessionContext = session;

            InitializeComponent();
            ApplyTheme();
            ConfigureAdminSessionDisplay();

            BrandVisualHelper.EnableDoubleBuffering(pnlHeader);
            BrandVisualHelper.EnableDoubleBuffering(pnlSidebar);
            BrandVisualHelper.EnableDoubleBuffering(pnlContent);

            _serviceContainer.SessionManager.SessionChanged += SessionManager_SessionChanged;
            FormClosing += AdminForm_FormClosing;
        }

        public AdminForm(PreviewAppContext appContext, SessionContext sessionContext)
        {
            if (!CanOpenForSession(sessionContext))
            {
                throw new UnauthorizedAccessException("Yönetici paneline yalnızca Admin rolüne sahip oturumlar erişebilir.");
            }

            _sessionContext = sessionContext;

            if (appContext != null)
            {
                _appContext = appContext;
                _ownsAppContext = false;
            }
            else if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                _appContext = new PreviewAppContext();
                _ownsAppContext = true;
            }

            InitializeComponent();
            ApplyTheme();
            ConfigureAdminSessionDisplay();

            BrandVisualHelper.EnableDoubleBuffering(pnlHeader);
            BrandVisualHelper.EnableDoubleBuffering(pnlSidebar);
            BrandVisualHelper.EnableDoubleBuffering(pnlContent);

            if (_appContext != null)
            {
                _appContext.ListingStore.ListingsChanged += AppContext_DataChanged;
                _appContext.FavoriteStore.FavoriteChanged += AppContext_FavoriteChanged;
                _appContext.UserStore.UserProfileUpdated += AppContext_UserProfileUpdated;
                _appContext.UserStore.UsersChanged += AppContext_DataChanged;
                _appContext.CatalogStore.CatalogChanged += AppContext_DataChanged;
            }
        }

        private void ApplyTheme()
        {
            BackColor = AppTheme.Background;
            pnlHeader.BackColor = AppTheme.Primary;
            lblBrand.ForeColor = AppTheme.Dark;
            lblAdminTitle.BackColor = AppTheme.Dark;
            lblAdminTitle.ForeColor = AppTheme.Primary;

            pnlHeaderRight.BackColor = AppTheme.PrimaryHover;
            lblAdminName.ForeColor = AppTheme.Dark;
            lblAdminRole.ForeColor = AppTheme.Dark;
            btnAccount.ForeColor = AppTheme.Dark;

            pnlSidebar.BackColor = AppTheme.Dark;
            pnlSidebarDivider.BackColor = AppTheme.DarkPressed;
            lblPreviewMode.BackColor = AppTheme.DarkHover;
            lblPreviewMode.ForeColor = AppTheme.Primary;
            lblVersion.ForeColor = AppTheme.BrandFooter;

            btnLogout.BackColor = AppTheme.Dark;
            btnLogout.ForeColor = AppTheme.SidebarText;
            btnLogout.FlatAppearance.MouseOverBackColor = AppTheme.DarkHover;

            pnlContent.BackColor = AppTheme.Background;
        }

        private void ConfigureAdminSessionDisplay()
        {
            if (_isPostgresMode)
            {
                SessionContext active = _serviceContainer != null ? _serviceContainer.SessionManager.CurrentSession : _sessionContext;
                string fullName = active != null && !string.IsNullOrWhiteSpace(active.FullName)
                    ? active.FullName
                    : "Yönetici";

                lblAdminName.Text = fullName;
                Text = "Gaziden - Yönetim Paneli";
                lblAdminRole.Text = active != null ? active.Role.ToTurkishText() : UserRole.Admin.ToTurkishText();
                lblPreviewMode.Visible = false;
                pnlAdminAvatar.Invalidate();
                return;
            }

            UserPreviewModel adminUser = _appContext != null
                ? _appContext.UserStore.GetById(_sessionContext.UserId)
                : null;

            string adminFullName = (adminUser != null && !string.IsNullOrWhiteSpace(adminUser.FullName))
                ? adminUser.FullName
                : "Önizleme Yöneticisi";

            lblAdminName.Text = adminFullName;

            if (_sessionContext.IsPreviewSession)
            {
                Text = "Gaziden - Yönetim Paneli (Önizleme Modu)";
                lblAdminRole.Text = _sessionContext.Role.ToTurkishText() + " (Önizleme)";
                lblPreviewMode.Visible = true;
            }
            else
            {
                Text = "Gaziden - Yönetim Paneli";
                lblAdminRole.Text = _sessionContext.Role.ToTurkishText();
                lblPreviewMode.Visible = false;
            }

            pnlAdminAvatar.Invalidate();
        }

        private void SessionManager_SessionChanged(object sender, SessionContext updatedSession)
        {
            if (IsDisposed)
            {
                return;
            }

            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke(new Action(() => SessionManager_SessionChanged(sender, updatedSession)));
                }
                catch (ObjectDisposedException)
                {
                }
                return;
            }

            _sessionContext = updatedSession;
            if (updatedSession == null || !updatedSession.IsAuthenticated || !updatedSession.IsAdmin)
            {
                if (!ClosedByLogout && !ClosedBySessionInvalidation)
                {
                    HandleSessionInvalidated();
                }
                return;
            }

            ConfigureAdminSessionDisplay();
        }

        private void HandleSessionInvalidated()
        {
            if (ClosedBySessionInvalidation || ClosedByLogout || IsDisposed)
            {
                return;
            }

            ClosedBySessionInvalidation = true;
            CancelPendingControlOperations();

            if (_serviceContainer != null && _serviceContainer.AuthService != null)
            {
                _serviceContainer.AuthService.Logout();
            }

            Close();
        }

        private void CancelPendingControlOperations()
        {
            if (_dashboardControl != null && !_dashboardControl.IsDisposed)
            {
                _dashboardControl.CancelPendingOperations();
            }

            if (_userManagementControl != null && !_userManagementControl.IsDisposed)
            {
                _userManagementControl.CancelPendingOperations();
            }

            if (_listingManagementControl != null && !_listingManagementControl.IsDisposed)
            {
                _listingManagementControl.CancelPendingOperations();
            }

            if (_vehicleManagementControl != null && !_vehicleManagementControl.IsDisposed)
            {
                _vehicleManagementControl.CancelPendingOperations();
            }

            if (_reportsControl != null && !_reportsControl.IsDisposed)
            {
                _reportsControl.CancelPendingOperations();
            }
        }

        private void AdminForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            CancelPendingControlOperations();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (IsInDesignMode())
            {
                return;
            }

            ClampWindowToWorkingArea();
            NavigateToDashboard();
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
                CenterToScreen();
            }
        }

        public void NavigateToDashboard()
        {
            bool createdNow = false;
            if (_dashboardControl == null || _dashboardControl.IsDisposed)
            {
                _dashboardControl = new AdminDashboardControl();
                _dashboardControl.Dock = DockStyle.Fill;
                if (_isPostgresMode)
                {
                    _dashboardControl.SetPostgresServices(
                        _serviceContainer.AdminDashboardService,
                        _serviceContainer.SessionManager);
                    _dashboardControl.SessionInvalidated += Dashboard_SessionInvalidated;
                }
                else
                {
                    _dashboardControl.SetContext(_appContext);
                }
                _dashboardControl.NavigateToUserManagementRequested += Dashboard_NavigateToUserManagement;
                _dashboardControl.NavigateToListingManagementRequested += Dashboard_NavigateToListingManagement;
                _dashboardControl.NavigateToVehicleManagementRequested += Dashboard_NavigateToVehicleManagement;
                _dashboardControl.NavigateToReportsRequested += Dashboard_NavigateToReports;
                createdNow = true;
            }
            else if (!_isPostgresMode)
            {
                _dashboardControl.RefreshData();
            }

            ShowContentControl(_dashboardControl);
            SetActiveNavigationButton(btnDashboard);

            if (_isPostgresMode && !createdNow)
            {
                TriggerDashboardRefreshAsync();
            }
        }

        private async void TriggerDashboardRefreshAsync()
        {
            if (_dashboardControl != null && !_dashboardControl.IsDisposed)
            {
                await _dashboardControl.RefreshPostgresAsync();
            }
        }

        private void Dashboard_SessionInvalidated(object sender, EventArgs e)
        {
            HandleSessionInvalidated();
        }

        public void NavigateToUserManagement()
        {
            bool createdNow = false;
            if (_userManagementControl == null || _userManagementControl.IsDisposed)
            {
                _userManagementControl = new UserManagementControl();
                _userManagementControl.Dock = DockStyle.Fill;
                if (_isPostgresMode)
                {
                    _userManagementControl.SetPostgresServices(
                        _serviceContainer.AdminUserService,
                        _serviceContainer.SessionManager);
                    _userManagementControl.SessionInvalidated += UserManagement_SessionInvalidated;
                }
                else
                {
                    _userManagementControl.SetContext(_appContext, _sessionContext);
                }
                createdNow = true;
            }
            else if (!_isPostgresMode)
            {
                _userManagementControl.RefreshData();
            }

            ShowContentControl(_userManagementControl);
            SetActiveNavigationButton(btnUserManagement);

            if (_isPostgresMode && !createdNow)
            {
                TriggerUserManagementRefreshAsync();
            }
        }

        private async void TriggerUserManagementRefreshAsync()
        {
            if (_userManagementControl != null && !_userManagementControl.IsDisposed)
            {
                await _userManagementControl.RefreshPostgresAsync();
            }
        }

        private void UserManagement_SessionInvalidated(object sender, EventArgs e)
        {
            HandleSessionInvalidated();
        }

        public void NavigateToListingManagement()
        {
            bool createdNow = false;
            if (_listingManagementControl == null || _listingManagementControl.IsDisposed)
            {
                _listingManagementControl = new ListingManagementControl();
                _listingManagementControl.Dock = DockStyle.Fill;
                if (_isPostgresMode)
                {
                    _listingManagementControl.SetPostgresServices(
                        _serviceContainer.AdminListingService,
                        _serviceContainer.CatalogService,
                        _serviceContainer.AdminUserService,
                        _serviceContainer.SessionManager);
                    _listingManagementControl.SessionInvalidated += ListingManagement_SessionInvalidated;
                }
                else
                {
                    _listingManagementControl.SetContext(_appContext, _sessionContext);
                }
                createdNow = true;
            }
            else if (!_isPostgresMode)
            {
                _listingManagementControl.RefreshData();
            }

            ShowContentControl(_listingManagementControl);
            SetActiveNavigationButton(btnListingManagement);

            if (_isPostgresMode && !createdNow)
            {
                TriggerListingManagementRefreshAsync();
            }
        }

        private async void TriggerListingManagementRefreshAsync()
        {
            if (_listingManagementControl != null && !_listingManagementControl.IsDisposed)
            {
                await _listingManagementControl.RefreshPostgresAsync();
            }
        }

        private void ListingManagement_SessionInvalidated(object sender, EventArgs e)
        {
            HandleSessionInvalidated();
        }

        public void NavigateToVehicleManagement()
        {
            bool createdNow = false;
            if (_vehicleManagementControl == null || _vehicleManagementControl.IsDisposed)
            {
                _vehicleManagementControl = new VehicleManagementControl();
                _vehicleManagementControl.Dock = DockStyle.Fill;
                if (_isPostgresMode)
                {
                    _vehicleManagementControl.SetPostgresServices(
                        _serviceContainer.AdminCatalogService,
                        _serviceContainer.SessionManager);
                    _vehicleManagementControl.SessionInvalidated += VehicleManagement_SessionInvalidated;
                }
                else
                {
                    _vehicleManagementControl.SetContext(_appContext, _sessionContext);
                }
                createdNow = true;
            }
            else if (!_isPostgresMode)
            {
                _vehicleManagementControl.RefreshData();
            }

            ShowContentControl(_vehicleManagementControl);
            SetActiveNavigationButton(btnVehicleManagement);

            if (_isPostgresMode && !createdNow)
            {
                TriggerVehicleManagementRefreshAsync();
            }
        }

        private async void TriggerVehicleManagementRefreshAsync()
        {
            if (_vehicleManagementControl != null && !_vehicleManagementControl.IsDisposed)
            {
                await _vehicleManagementControl.RefreshPostgresAsync();
            }
        }

        private void VehicleManagement_SessionInvalidated(object sender, EventArgs e)
        {
            HandleSessionInvalidated();
        }

        public void NavigateToReports()
        {
            bool createdNow = false;
            if (_reportsControl == null || _reportsControl.IsDisposed)
            {
                _reportsControl = new ReportsControl();
                _reportsControl.Dock = DockStyle.Fill;
                if (_isPostgresMode)
                {
                    _reportsControl.SetPostgresServices(
                        _serviceContainer.AdminReportService,
                        _serviceContainer.SessionManager);
                    _reportsControl.SessionInvalidated += ReportsControl_SessionInvalidated;
                }
                else
                {
                    _reportsControl.SetContext(_appContext, _sessionContext);
                }
                createdNow = true;
            }
            else if (!_isPostgresMode)
            {
                _reportsControl.RefreshOverviewStatistics();
            }

            ShowContentControl(_reportsControl);
            SetActiveNavigationButton(btnReports);

            if (_isPostgresMode && !createdNow)
            {
                TriggerReportsRefreshAsync();
            }
        }

        private async void TriggerReportsRefreshAsync()
        {
            if (_reportsControl != null && !_reportsControl.IsDisposed)
            {
                await _reportsControl.RefreshPostgresAsync();
            }
        }

        private void ReportsControl_SessionInvalidated(object sender, EventArgs e)
        {
            HandleSessionInvalidated();
        }

        private void ShowPlannedModuleMessage(string message)
        {
            MessageBox.Show(
                message,
                "Gaziden - Yönetim Paneli",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void ShowContentControl(UserControl targetControl)
        {
            if (targetControl == null || _activeControl == targetControl)
            {
                return;
            }

            pnlContent.SuspendLayout();
            try
            {
                if (_activeControl != null)
                {
                    pnlContent.Controls.Remove(_activeControl);
                    if (_activeControl != _dashboardControl &&
                        _activeControl != _userManagementControl &&
                        _activeControl != _listingManagementControl &&
                        _activeControl != _vehicleManagementControl &&
                        _activeControl != _reportsControl)
                    {
                        _activeControl.Dispose();
                    }
                }

                _activeControl = targetControl;
                _activeControl.Dock = DockStyle.Fill;
                pnlContent.Controls.Add(_activeControl);
            }
            finally
            {
                pnlContent.ResumeLayout(true);
            }
        }

        private void SetActiveNavigationButton(Button activeButton)
        {
            if (_activeNavButton == activeButton)
            {
                return;
            }

            _activeNavButton = activeButton;
            Button[] navButtons = { btnDashboard, btnUserManagement, btnListingManagement, btnVehicleManagement, btnReports };

            foreach (Button btn in navButtons)
            {
                bool isActive = btn == activeButton;
                btn.BackColor = isActive ? AppTheme.Primary : AppTheme.Dark;
                btn.ForeColor = isActive ? AppTheme.Dark : AppTheme.SidebarText;
                btn.Font = isActive ? _navFontActive : _navFontRegular;
                btn.FlatAppearance.MouseOverBackColor = isActive ? AppTheme.PrimaryHover : AppTheme.DarkHover;
                btn.Invalidate();
            }
        }

        private void AppContext_DataChanged(object sender, EventArgs e)
        {
            RefreshDashboardIfLoaded();
        }

        private void AppContext_FavoriteChanged(object sender, int listingId)
        {
            RefreshDashboardIfLoaded();
        }

        private void AppContext_UserProfileUpdated(object sender, UserPreviewModel updatedUser)
        {
            ConfigureAdminSessionDisplay();
            RefreshDashboardIfLoaded();
        }

        private void RefreshDashboardIfLoaded()
        {
            if (_dashboardControl != null && !_dashboardControl.IsDisposed)
            {
                _dashboardControl.RefreshData();
            }

            if (_userManagementControl != null && !_userManagementControl.IsDisposed)
            {
                _userManagementControl.RefreshData();
            }

            if (_listingManagementControl != null && !_listingManagementControl.IsDisposed)
            {
                _listingManagementControl.RefreshData();
            }

            if (_vehicleManagementControl != null && !_vehicleManagementControl.IsDisposed)
            {
                _vehicleManagementControl.RefreshData();
            }

            if (_reportsControl != null && !_reportsControl.IsDisposed)
            {
                _reportsControl.NotifyPlatformDataChanged();
            }
        }

        private void CleanupAdminResources()
        {
            if (_resourcesCleaned)
            {
                return;
            }

            _resourcesCleaned = true;

            FormClosing -= AdminForm_FormClosing;
            if (_serviceContainer != null && _serviceContainer.SessionManager != null)
            {
                _serviceContainer.SessionManager.SessionChanged -= SessionManager_SessionChanged;
            }

            if (_appContext != null)
            {
                _appContext.ListingStore.ListingsChanged -= AppContext_DataChanged;
                _appContext.FavoriteStore.FavoriteChanged -= AppContext_FavoriteChanged;
                _appContext.UserStore.UserProfileUpdated -= AppContext_UserProfileUpdated;
                _appContext.UserStore.UsersChanged -= AppContext_DataChanged;
                _appContext.CatalogStore.CatalogChanged -= AppContext_DataChanged;
            }

            if (_userManagementControl != null)
            {
                _userManagementControl.CancelPendingOperations();
                _userManagementControl.SessionInvalidated -= UserManagement_SessionInvalidated;
                if (!_userManagementControl.IsDisposed)
                {
                    _userManagementControl.Dispose();
                }
                _userManagementControl = null;
            }

            if (_listingManagementControl != null)
            {
                if (!_listingManagementControl.IsDisposed)
                {
                    _listingManagementControl.Dispose();
                }
                _listingManagementControl = null;
            }

            if (_vehicleManagementControl != null)
            {
                if (!_vehicleManagementControl.IsDisposed)
                {
                    _vehicleManagementControl.Dispose();
                }
                _vehicleManagementControl = null;
            }

            if (_reportsControl != null)
            {
                if (!_reportsControl.IsDisposed)
                {
                    _reportsControl.Dispose();
                }
                _reportsControl = null;
            }

            if (_dashboardControl != null)
            {
                _dashboardControl.CancelPendingOperations();
                _dashboardControl.SessionInvalidated -= Dashboard_SessionInvalidated;
                _dashboardControl.NavigateToUserManagementRequested -= Dashboard_NavigateToUserManagement;
                _dashboardControl.NavigateToListingManagementRequested -= Dashboard_NavigateToListingManagement;
                _dashboardControl.NavigateToVehicleManagementRequested -= Dashboard_NavigateToVehicleManagement;
                _dashboardControl.NavigateToReportsRequested -= Dashboard_NavigateToReports;
                if (!_dashboardControl.IsDisposed)
                {
                    _dashboardControl.Dispose();
                }
                _dashboardControl = null;
            }

            if (_activeControl != null && !_activeControl.IsDisposed)
            {
                _activeControl.Dispose();
            }
            _activeControl = null;

            _navFontActive.Dispose();
            _navFontRegular.Dispose();

            if (_ownsAppContext && _appContext != null)
            {
                _appContext.Dispose();
            }
        }

        private void Dashboard_NavigateToUserManagement(object sender, EventArgs e)
        {
            NavigateToUserManagement();
        }

        private void Dashboard_NavigateToListingManagement(object sender, EventArgs e)
        {
            NavigateToListingManagement();
        }

        private void Dashboard_NavigateToVehicleManagement(object sender, EventArgs e)
        {
            NavigateToVehicleManagement();
        }

        private void Dashboard_NavigateToReports(object sender, EventArgs e)
        {
            NavigateToReports();
        }

        private void BtnDashboard_Click(object sender, EventArgs e)
        {
            NavigateToDashboard();
        }

        private void BtnUserManagement_Click(object sender, EventArgs e)
        {
            NavigateToUserManagement();
        }

        private void BtnListingManagement_Click(object sender, EventArgs e)
        {
            NavigateToListingManagement();
        }

        private void BtnVehicleManagement_Click(object sender, EventArgs e)
        {
            NavigateToVehicleManagement();
        }

        private void BtnReports_Click(object sender, EventArgs e)
        {
            NavigateToReports();
        }

        private void BtnAccount_Click(object sender, EventArgs e)
        {
            Point loc = new Point(0, pnlHeaderRight.Height);
            cmsAccount.Show(pnlHeaderRight, loc);
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            CancelPendingControlOperations();
            ClosedByLogout = true;

            if (_isPostgresMode && _serviceContainer != null && _serviceContainer.AuthService != null)
            {
                _serviceContainer.AuthService.Logout();
            }

            Close();
        }

        private void PnlAdminShieldIcon_Paint(object sender, PaintEventArgs e)
        {
            BrandVisualHelper.DrawNavigationIcon(e.Graphics, new Rectangle(2, 2, 24, 24), "shield", AppTheme.Dark);
        }

        private void PnlAdminAvatar_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(1, 1, pnlAdminAvatar.Width - 3, pnlAdminAvatar.Height - 3);
            using (SolidBrush bg = new SolidBrush(AppTheme.Dark))
            {
                g.FillEllipse(bg, rect);
            }

            string initials = "AY";
            if (_isPostgresMode)
            {
                SessionContext active = _serviceContainer != null ? _serviceContainer.SessionManager.CurrentSession : _sessionContext;
                if (active != null)
                {
                    string f = string.IsNullOrWhiteSpace(active.FirstName) ? string.Empty : active.FirstName.Trim().Substring(0, 1).ToUpperInvariant();
                    string l = string.IsNullOrWhiteSpace(active.LastName) ? string.Empty : active.LastName.Trim().Substring(0, 1).ToUpperInvariant();
                    string combined = f + l;
                    if (!string.IsNullOrEmpty(combined))
                    {
                        initials = combined;
                    }
                }
            }
            else if (_appContext != null)
            {
                UserPreviewModel adminUser = _appContext.UserStore.GetById(_sessionContext.UserId);
                if (adminUser != null && !string.IsNullOrWhiteSpace(adminUser.Initials))
                {
                    initials = adminUser.Initials;
                }
            }

            using (Font f = new Font(AppTheme.FontFamilySemibold, 10F, FontStyle.Bold))
            using (SolidBrush fg = new SolidBrush(AppTheme.Primary))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.DrawString(initials, f, fg, rect, sf);
            }
        }

        private void SidebarNavButton_Paint(object sender, PaintEventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null)
            {
                return;
            }

            string iconKey = btn.Tag as string;
            if (string.IsNullOrEmpty(iconKey))
            {
                return;
            }

            Rectangle iconRect = new Rectangle(14, (btn.Height - 18) / 2, 18, 18);
            BrandVisualHelper.DrawNavigationIcon(e.Graphics, iconRect, iconKey, btn.ForeColor);
        }
    }
}
