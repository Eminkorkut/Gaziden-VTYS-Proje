using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.Services;
using Gaziden_VTYS_Proje.UI.Controls.Admin;
using Gaziden_VTYS_Proje.UI.Theme;

namespace Gaziden_VTYS_Proje
{
    public partial class AdminForm : Form
    {
        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        private readonly AppServiceContainer _serviceContainer;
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

        public SessionContext Session
        {
            get { return _sessionContext; }
        }

        public static bool CanOpenForSession(SessionContext session)
        {
            return session != null && session.IsAdmin;
        }

        public AdminForm()
        {
            InitializeComponent();
            ApplyTheme();
            lblPreviewMode.Visible = false;
        }

        public AdminForm(AppServiceContainer serviceContainer)
            : this()
        {
            if (serviceContainer == null)
            {
                throw new ArgumentNullException("serviceContainer");
            }

            SessionContext session = serviceContainer.SessionManager.RequireAdminSession();

            _serviceContainer = serviceContainer;
            _sessionContext = session;

            ConfigureAdminSessionDisplay();

            BrandVisualHelper.EnableDoubleBuffering(pnlHeader);
            BrandVisualHelper.EnableDoubleBuffering(pnlSidebar);
            BrandVisualHelper.EnableDoubleBuffering(pnlContent);

            _serviceContainer.SessionManager.SessionChanged += SessionManager_SessionChanged;
            FormClosing += AdminForm_FormClosing;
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
            SessionContext active = _serviceContainer != null ? _serviceContainer.SessionManager.CurrentSession : _sessionContext;
            string fullName = active != null && !string.IsNullOrWhiteSpace(active.FullName)
                ? active.FullName
                : "Yönetici";

            lblAdminName.Text = fullName;
            Text = "Gaziden - Yönetim Paneli";
            lblAdminRole.Text = active != null ? active.Role.ToTurkishText() : UserRole.Admin.ToTurkishText();
            lblPreviewMode.Visible = false;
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
            if (_serviceContainer == null) return;
            bool createdNow = false;
            if (_dashboardControl == null || _dashboardControl.IsDisposed)
            {
                _dashboardControl = new AdminDashboardControl();
                _dashboardControl.Dock = DockStyle.Fill;
                _dashboardControl.SetPostgresServices(
                    _serviceContainer.AdminDashboardService,
                    _serviceContainer.SessionManager);
                _dashboardControl.SessionInvalidated += Dashboard_SessionInvalidated;
                _dashboardControl.NavigateToUserManagementRequested += Dashboard_NavigateToUserManagement;
                _dashboardControl.NavigateToListingManagementRequested += Dashboard_NavigateToListingManagement;
                _dashboardControl.NavigateToVehicleManagementRequested += Dashboard_NavigateToVehicleManagement;
                _dashboardControl.NavigateToReportsRequested += Dashboard_NavigateToReports;
                createdNow = true;
            }

            ShowContentControl(_dashboardControl);
            SetActiveNavigationButton(btnDashboard);

            if (!createdNow)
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
            if (_serviceContainer == null) return;
            bool createdNow = false;
            if (_userManagementControl == null || _userManagementControl.IsDisposed)
            {
                _userManagementControl = new UserManagementControl();
                _userManagementControl.Dock = DockStyle.Fill;
                _userManagementControl.SetPostgresServices(
                    _serviceContainer.AdminUserService,
                    _serviceContainer.SessionManager);
                _userManagementControl.SessionInvalidated += UserManagement_SessionInvalidated;
                createdNow = true;
            }

            ShowContentControl(_userManagementControl);
            SetActiveNavigationButton(btnUserManagement);

            if (!createdNow)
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
            if (_serviceContainer == null) return;
            bool createdNow = false;
            if (_listingManagementControl == null || _listingManagementControl.IsDisposed)
            {
                _listingManagementControl = new ListingManagementControl();
                _listingManagementControl.Dock = DockStyle.Fill;
                _listingManagementControl.SetPostgresServices(
                    _serviceContainer.AdminListingService,
                    _serviceContainer.CatalogService,
                    _serviceContainer.AdminUserService,
                    _serviceContainer.SessionManager);
                _listingManagementControl.SessionInvalidated += ListingManagement_SessionInvalidated;
                createdNow = true;
            }

            ShowContentControl(_listingManagementControl);
            SetActiveNavigationButton(btnListingManagement);

            if (!createdNow)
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
            if (_serviceContainer == null) return;
            bool createdNow = false;
            if (_vehicleManagementControl == null || _vehicleManagementControl.IsDisposed)
            {
                _vehicleManagementControl = new VehicleManagementControl();
                _vehicleManagementControl.Dock = DockStyle.Fill;
                _vehicleManagementControl.SetPostgresServices(
                    _serviceContainer.AdminCatalogService,
                    _serviceContainer.SessionManager);
                _vehicleManagementControl.SessionInvalidated += VehicleManagement_SessionInvalidated;
                createdNow = true;
            }

            ShowContentControl(_vehicleManagementControl);
            SetActiveNavigationButton(btnVehicleManagement);

            if (!createdNow)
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
            if (_serviceContainer == null) return;
            bool createdNow = false;
            if (_reportsControl == null || _reportsControl.IsDisposed)
            {
                _reportsControl = new ReportsControl();
                _reportsControl.Dock = DockStyle.Fill;
                _reportsControl.SetPostgresServices(
                    _serviceContainer.AdminReportService,
                    _serviceContainer.SessionManager);
                _reportsControl.SessionInvalidated += ReportsControl_SessionInvalidated;
                createdNow = true;
            }

            ShowContentControl(_reportsControl);
            SetActiveNavigationButton(btnReports);

            if (!createdNow)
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
                _listingManagementControl.CancelPendingOperations();
                _listingManagementControl.SessionInvalidated -= ListingManagement_SessionInvalidated;
                if (!_listingManagementControl.IsDisposed)
                {
                    _listingManagementControl.Dispose();
                }
                _listingManagementControl = null;
            }

            if (_vehicleManagementControl != null)
            {
                _vehicleManagementControl.CancelPendingOperations();
                _vehicleManagementControl.SessionInvalidated -= VehicleManagement_SessionInvalidated;
                if (!_vehicleManagementControl.IsDisposed)
                {
                    _vehicleManagementControl.Dispose();
                }
                _vehicleManagementControl = null;
            }

            if (_reportsControl != null)
            {
                _reportsControl.CancelPendingOperations();
                _reportsControl.SessionInvalidated -= ReportsControl_SessionInvalidated;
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

            if (_serviceContainer != null && _serviceContainer.AuthService != null)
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
