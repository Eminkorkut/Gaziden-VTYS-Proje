using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.Data.Mock;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.Services;
using Gaziden_VTYS_Proje.UI.Controls;
using Gaziden_VTYS_Proje.UI.Theme;

namespace Gaziden_VTYS_Proje
{
    public partial class MainForm : Form
    {
        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        private readonly bool _isPreviewMode;
        private readonly bool _isPostgresMode;
        private readonly AppServiceContainer _serviceContainer;
        private readonly PreviewAppContext _appContext;
        private readonly bool _ownsAppContext;
        private SessionContext _sessionContext;
        private readonly InMemoryUserStore _userStore;
        private readonly InMemoryListingStore _listingStore;
        private readonly InMemoryFavoriteStore _favoriteStore;
        private readonly Font _navFontActive = new Font(AppTheme.FontFamilySemibold, 10F, FontStyle.Bold);
        private readonly Font _navFontRegular = new Font(AppTheme.FontFamily, 10F, FontStyle.Regular);
        private HomeControl _homeControl;
        private MyListingsControl _myListingsControl;
        private FavoritesControl _favoritesControl;
        private ProfileControl _profileControl;
        private UserControl _activeControl;
        private Button _activeNavButton;
        private bool _isDetailOpen;
        private bool _isCreateOpen;
        private bool _isEditOpen;
        private bool _bypassCloseGuard;

        public bool ClosedByLogout { get; private set; }
        public bool ClosedBySessionInvalidation { get; private set; }

        public SessionContext Session
        {
            get { return _sessionContext; }
        }

        public InMemoryUserStore UserStore
        {
            get { return _userStore; }
        }

        public InMemoryListingStore ListingStore
        {
            get { return _listingStore; }
        }

        public InMemoryFavoriteStore FavoriteStore
        {
            get { return _favoriteStore; }
        }

        public MainForm()
            : this(isPreviewMode: true)
        {
        }

        public MainForm(bool isPreviewMode)
            : this(null, new SessionContext(MockListingDataProvider.PreviewUserId, UserRole.User, isPreviewMode))
        {
        }

        public MainForm(AppServiceContainer serviceContainer)
        {
            if (serviceContainer == null)
            {
                throw new ArgumentNullException("serviceContainer");
            }

            SessionContext session = serviceContainer.SessionManager.RequireAuthenticatedSession();
            if (session.Role != UserRole.User)
            {
                throw new UnauthorizedAccessException("Standart kullanıcı paneli yalnızca User rolündeki oturumlar için açılabilir.");
            }

            _serviceContainer = serviceContainer;
            _isPostgresMode = true;
            _isPreviewMode = false;
            _sessionContext = session;

            InitializeComponent();
            ApplyTheme();
            ConfigureSessionDisplay();

            BrandVisualHelper.EnableDoubleBuffering(pnlHeader);
            BrandVisualHelper.EnableDoubleBuffering(pnlSidebar);
            BrandVisualHelper.EnableDoubleBuffering(pnlContent);

            _serviceContainer.SessionManager.SessionChanged += SessionManager_SessionChanged;
            FormClosing += MainForm_FormClosing;
        }

        public MainForm(PreviewAppContext appContext, SessionContext sessionContext)
        {
            _sessionContext = sessionContext ?? SessionContext.CreatePreviewUserSession(MockListingDataProvider.PreviewUserId);
            _isPreviewMode = _sessionContext.IsPreviewSession;

            if (appContext != null)
            {
                _appContext = appContext;
                _ownsAppContext = false;
            }
            else
            {
                _appContext = new PreviewAppContext();
                _ownsAppContext = true;
            }

            _userStore = _appContext.UserStore;
            _listingStore = _appContext.ListingStore;
            _favoriteStore = _appContext.FavoriteStore;

            InitializeComponent();
            ApplyTheme();
            ConfigureSessionDisplay();

            BrandVisualHelper.EnableDoubleBuffering(pnlHeader);
            BrandVisualHelper.EnableDoubleBuffering(pnlSidebar);
            BrandVisualHelper.EnableDoubleBuffering(pnlContent);

            _listingStore.ListingsChanged += ListingStore_ListingsChanged;
            _favoriteStore.FavoriteChanged += FavoriteStore_FavoriteChanged;
            _userStore.UserProfileUpdated += UserStore_UserProfileUpdated;
            _userStore.UsersChanged += UserStore_UsersChanged;
            FormClosing += MainForm_FormClosing;
        }

        private void ApplyTheme()
        {
            BackColor = AppTheme.Background;
            pnlHeader.BackColor = AppTheme.Primary;
            lblBrand.ForeColor = AppTheme.Dark;

            pnlSearchBox.BackColor = AppTheme.Surface;
            txtSearch.BackColor = AppTheme.Surface;
            txtSearch.ForeColor = AppTheme.TextPrimary;

            btnSearch.BackColor = AppTheme.Dark;
            btnSearch.ForeColor = AppTheme.Surface;
            btnSearch.FlatAppearance.MouseOverBackColor = AppTheme.DarkHover;
            btnSearch.FlatAppearance.MouseDownBackColor = AppTheme.DarkPressed;

            btnCreateListing.BackColor = AppTheme.Dark;
            btnCreateListing.ForeColor = AppTheme.Surface;
            btnCreateListing.FlatAppearance.MouseOverBackColor = AppTheme.DarkHover;
            btnCreateListing.FlatAppearance.MouseDownBackColor = AppTheme.DarkPressed;

            pnlAccountHost.BackColor = AppTheme.PrimaryHover;
            lblUserName.ForeColor = AppTheme.Dark;
            btnAccount.ForeColor = AppTheme.Dark;

            pnlSidebar.BackColor = AppTheme.Dark;
            pnlSidebarDivider.BackColor = AppTheme.DarkPressed;
            lblPreviewBadge.BackColor = AppTheme.DarkHover;
            lblPreviewBadge.ForeColor = AppTheme.Primary;
            lblVersion.ForeColor = AppTheme.BrandFooter;

            btnLogout.BackColor = AppTheme.Dark;
            btnLogout.ForeColor = AppTheme.SidebarText;
            btnLogout.FlatAppearance.MouseOverBackColor = AppTheme.DarkHover;

            pnlContent.BackColor = AppTheme.Background;
        }

        private void ConfigureSessionDisplay()
        {
            if (_isPreviewMode)
            {
                Text = "Gaziden - Taşıt Alım Satım Platformu (Önizleme Modu)";
                lblPreviewBadge.Visible = true;
            }
            else
            {
                Text = "Gaziden - Taşıt Alım Satım Platformu";
                lblPreviewBadge.Visible = false;
            }

            UpdateHeaderUserDisplay();
        }

        private void UpdateHeaderUserDisplay()
        {
            if (_isPostgresMode)
            {
                SessionContext active = _serviceContainer != null ? _serviceContainer.SessionManager.CurrentSession : _sessionContext;
                string fullName = active != null && !string.IsNullOrWhiteSpace(active.FullName)
                    ? active.FullName
                    : "Kullanıcı";
                lblUserName.Text = fullName;
                return;
            }

            UserPreviewModel currentUser = _userStore != null ? _userStore.GetCurrentUser() : null;
            string displayName = (currentUser != null && !string.IsNullOrWhiteSpace(currentUser.FullName))
                ? currentUser.FullName
                : "Misafir Kullanıcı";

            lblUserName.Text = _isPreviewMode
                ? displayName + " (Önizleme)"
                : displayName;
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
            if (updatedSession == null || !updatedSession.IsAuthenticated)
            {
                if (!ClosedByLogout && !ClosedBySessionInvalidation)
                {
                    HandleSessionInvalidated();
                }
                return;
            }

            UpdateHeaderUserDisplay();
        }

        private void HandleSessionInvalidated()
        {
            if (ClosedBySessionInvalidation || ClosedByLogout || IsDisposed)
            {
                return;
            }

            ClosedBySessionInvalidation = true;
            _bypassCloseGuard = true;

            if (_homeControl != null && !_homeControl.IsDisposed)
            {
                _homeControl.CancelPendingOperations();
            }

            if (_favoritesControl != null && !_favoritesControl.IsDisposed)
            {
                _favoritesControl.CancelPendingOperations();
            }

            if (_myListingsControl != null && !_myListingsControl.IsDisposed)
            {
                _myListingsControl.CancelPendingOperations();
            }

            if (_profileControl != null && !_profileControl.IsDisposed)
            {
                _profileControl.CancelPendingOperations();
            }

            if (_serviceContainer != null && _serviceContainer.AuthService != null)
            {
                _serviceContainer.AuthService.Logout();
            }

            Close();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            BrandVisualHelper.ApplyPlaceholder(txtSearch, "Marka, model veya ilan ara...");
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (IsInDesignMode())
            {
                return;
            }

            ClampWindowToWorkingArea();
            NavigateToHome();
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

        public bool CanLeaveActiveControl()
        {
            if (_activeControl == _profileControl && _profileControl != null && !_profileControl.IsDisposed)
            {
                if (_profileControl.HasUnsavedProfileChanges())
                {
                    DialogResult result = MessageBox.Show(
                        "Kaydedilmemiş profil değişiklikleriniz bulunuyor. Bu ekrandan ayrılmak istediğinizden emin misiniz?",
                        "Gaziden - Kaydedilmemiş Değişiklikler",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning,
                        MessageBoxDefaultButton.Button2);

                    if (result != DialogResult.Yes)
                    {
                        return false;
                    }

                    _profileControl.DiscardUnsavedChanges();
                }

                _profileControl.ClearPasswordFields();
            }

            return true;
        }

        public void NavigateToHome()
        {
            if (_activeControl != _homeControl && !CanLeaveActiveControl())
            {
                return;
            }

            bool createdNow = false;
            if (_homeControl == null || _homeControl.IsDisposed)
            {
                _homeControl = new HomeControl();
                _homeControl.Dock = DockStyle.Fill;
                if (_isPostgresMode)
                {
                    _homeControl.SetPostgresServices(
                        _serviceContainer.ListingService,
                        _serviceContainer.CatalogService,
                        _serviceContainer.FavoriteService,
                        _serviceContainer.SessionManager);
                    _homeControl.SessionInvalidated += HomeControl_SessionInvalidated;
                }
                else
                {
                    _homeControl.SetListingStore(_listingStore);
                    _homeControl.SetFavoriteStore(_favoriteStore);
                    _homeControl.SetUserStore(_userStore);
                }
                _homeControl.ListingSelected += HomeControl_ListingSelected;
                _homeControl.SearchResetRequested += HomeControl_SearchResetRequested;
                createdNow = true;
            }

            ShowContentControl(_homeControl);
            SetActiveNavigationButton(btnHome);

            if (_isPostgresMode && !createdNow)
            {
                TriggerHomeRefreshAsync();
            }
        }

        private async void TriggerHomeRefreshAsync()
        {
            if (_homeControl != null && !_homeControl.IsDisposed)
            {
                await _homeControl.RefreshPostgresAsync();
            }
        }

        private void HomeControl_SessionInvalidated(object sender, EventArgs e)
        {
            HandleSessionInvalidated();
        }

        public void NavigateToFavorites()
        {
            if (_activeControl != _favoritesControl && !CanLeaveActiveControl())
            {
                return;
            }

            bool createdNow = false;
            if (_favoritesControl == null || _favoritesControl.IsDisposed)
            {
                _favoritesControl = new FavoritesControl();
                _favoritesControl.Dock = DockStyle.Fill;
                if (_isPostgresMode)
                {
                    _favoritesControl.SetPostgresServices(
                        _serviceContainer.FavoriteService,
                        _serviceContainer.SessionManager);
                    _favoritesControl.SessionInvalidated += FavoritesControl_SessionInvalidated;
                    _favoritesControl.FavoriteRemoved += FavoritesControl_FavoriteRemoved;
                }
                else
                {
                    _favoritesControl.SetStores(_listingStore, _favoriteStore);
                    _favoritesControl.SetUserStore(_userStore);
                }
                _favoritesControl.ExploreListingsRequested += FavoritesControl_ExploreListingsRequested;
                _favoritesControl.ListingSelected += FavoritesControl_ListingSelected;
                createdNow = true;
            }
            else if (!_isPostgresMode)
            {
                _favoritesControl.RefreshData();
            }

            ShowContentControl(_favoritesControl);
            SetActiveNavigationButton(btnFavorites);

            if (_isPostgresMode && !createdNow)
            {
                TriggerFavoritesRefreshAsync();
            }
        }

        private async void TriggerFavoritesRefreshAsync()
        {
            if (_favoritesControl != null && !_favoritesControl.IsDisposed)
            {
                await _favoritesControl.RefreshPostgresAsync();
            }
        }

        private void FavoritesControl_SessionInvalidated(object sender, EventArgs e)
        {
            HandleSessionInvalidated();
        }

        private void FavoritesControl_FavoriteRemoved(object sender, int listingId)
        {
            if (_homeControl != null && !_homeControl.IsDisposed)
            {
                _homeControl.UpdateListingFavoriteState(listingId, false);
            }
        }

        public void NavigateToMyListings()
        {
            if (_activeControl != _myListingsControl && !CanLeaveActiveControl())
            {
                return;
            }

            bool createdNow = false;
            if (_myListingsControl == null || _myListingsControl.IsDisposed)
            {
                _myListingsControl = new MyListingsControl();
                _myListingsControl.Dock = DockStyle.Fill;
                if (_isPostgresMode)
                {
                    _myListingsControl.SetPostgresServices(
                        _serviceContainer.ListingService,
                        _serviceContainer.SessionManager);
                    _myListingsControl.SessionInvalidated += MyListingsControl_SessionInvalidated;
                }
                else
                {
                    _myListingsControl.SetListingStore(_listingStore);
                }
                _myListingsControl.CreateListingRequested += MyListingsControl_CreateListingRequested;
                _myListingsControl.ViewListingRequested += MyListingsControl_ViewListingRequested;
                _myListingsControl.EditListingRequested += MyListingsControl_EditListingRequested;
                createdNow = true;
            }
            else if (!_isPostgresMode)
            {
                _myListingsControl.RefreshData();
            }

            ShowContentControl(_myListingsControl);
            SetActiveNavigationButton(btnMyListings);

            if (_isPostgresMode && !createdNow)
            {
                TriggerMyListingsRefreshAsync(null);
            }
        }

        private async void TriggerMyListingsRefreshAsync(int? selectListingId)
        {
            if (_myListingsControl != null && !_myListingsControl.IsDisposed)
            {
                await _myListingsControl.RefreshPostgresAsync(selectListingId);
            }
        }

        private void MyListingsControl_SessionInvalidated(object sender, EventArgs e)
        {
            HandleSessionInvalidated();
        }

        public void NavigateToProfile()
        {
            if (_activeControl != _profileControl && !CanLeaveActiveControl())
            {
                return;
            }

            bool createdNow = false;
            if (_profileControl == null || _profileControl.IsDisposed)
            {
                _profileControl = new ProfileControl();
                _profileControl.Dock = DockStyle.Fill;
                if (_isPostgresMode)
                {
                    _profileControl.SetPostgresServices(
                        _serviceContainer.ProfileService,
                        _serviceContainer.SessionManager);
                    _profileControl.SessionInvalidated += ProfileControl_SessionInvalidated;
                }
                else
                {
                    _profileControl.SetStores(_userStore, _listingStore, _favoriteStore);
                }
                _profileControl.NavigateToMyListingsRequested += ProfileControl_NavigateToMyListingsRequested;
                _profileControl.NavigateToFavoritesRequested += ProfileControl_NavigateToFavoritesRequested;
                createdNow = true;
            }
            else if (!_isPostgresMode)
            {
                _profileControl.RefreshData();
            }

            ShowContentControl(_profileControl);
            SetActiveNavigationButton(btnProfile);

            if (_isPostgresMode && !createdNow)
            {
                TriggerProfileRefreshAsync();
            }
        }

        private async void TriggerProfileRefreshAsync()
        {
            if (_profileControl != null && !_profileControl.IsDisposed)
            {
                await _profileControl.RefreshPostgresAsync();
            }
        }

        private void ProfileControl_SessionInvalidated(object sender, EventArgs e)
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
                    if (_activeControl != _homeControl &&
                        _activeControl != _myListingsControl &&
                        _activeControl != _favoritesControl &&
                        _activeControl != _profileControl)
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
            Button[] navButtons = { btnHome, btnMyListings, btnFavorites, btnProfile };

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

        private void CleanupActiveControls()
        {
            FormClosing -= MainForm_FormClosing;
            if (_serviceContainer != null && _serviceContainer.SessionManager != null)
            {
                _serviceContainer.SessionManager.SessionChanged -= SessionManager_SessionChanged;
            }

            if (_listingStore != null)
            {
                _listingStore.ListingsChanged -= ListingStore_ListingsChanged;
            }

            if (_favoriteStore != null)
            {
                _favoriteStore.FavoriteChanged -= FavoriteStore_FavoriteChanged;
            }

            if (_userStore != null)
            {
                _userStore.UserProfileUpdated -= UserStore_UserProfileUpdated;
                _userStore.UsersChanged -= UserStore_UsersChanged;
            }

            if (_homeControl != null)
            {
                _homeControl.CancelPendingOperations();
                _homeControl.ListingSelected -= HomeControl_ListingSelected;
                _homeControl.SearchResetRequested -= HomeControl_SearchResetRequested;
                _homeControl.SessionInvalidated -= HomeControl_SessionInvalidated;
                if (!_homeControl.IsDisposed)
                {
                    _homeControl.Dispose();
                }
                _homeControl = null;
            }

            if (_myListingsControl != null)
            {
                _myListingsControl.CancelPendingOperations();
                _myListingsControl.CreateListingRequested -= MyListingsControl_CreateListingRequested;
                _myListingsControl.ViewListingRequested -= MyListingsControl_ViewListingRequested;
                _myListingsControl.EditListingRequested -= MyListingsControl_EditListingRequested;
                _myListingsControl.SessionInvalidated -= MyListingsControl_SessionInvalidated;
                if (!_myListingsControl.IsDisposed)
                {
                    _myListingsControl.Dispose();
                }
                _myListingsControl = null;
            }

            if (_favoritesControl != null)
            {
                _favoritesControl.CancelPendingOperations();
                _favoritesControl.ExploreListingsRequested -= FavoritesControl_ExploreListingsRequested;
                _favoritesControl.ListingSelected -= FavoritesControl_ListingSelected;
                _favoritesControl.SessionInvalidated -= FavoritesControl_SessionInvalidated;
                _favoritesControl.FavoriteRemoved -= FavoritesControl_FavoriteRemoved;
                if (!_favoritesControl.IsDisposed)
                {
                    _favoritesControl.Dispose();
                }
                _favoritesControl = null;
            }

            if (_profileControl != null)
            {
                _profileControl.CancelPendingOperations();
                _profileControl.NavigateToMyListingsRequested -= ProfileControl_NavigateToMyListingsRequested;
                _profileControl.NavigateToFavoritesRequested -= ProfileControl_NavigateToFavoritesRequested;
                _profileControl.SessionInvalidated -= ProfileControl_SessionInvalidated;
                if (!_profileControl.IsDisposed)
                {
                    _profileControl.Dispose();
                }
                _profileControl = null;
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

        private void ListingStore_ListingsChanged(object sender, EventArgs e)
        {
            if (_homeControl != null && !_homeControl.IsDisposed)
            {
                _homeControl.RefreshFromStore(null);
            }

            if (_myListingsControl != null && !_myListingsControl.IsDisposed)
            {
                _myListingsControl.RefreshData();
            }

            if (_favoritesControl != null && !_favoritesControl.IsDisposed)
            {
                _favoritesControl.RefreshData();
            }

            if (_profileControl != null && !_profileControl.IsDisposed)
            {
                _profileControl.RefreshStatistics();
            }
        }

        private void FavoriteStore_FavoriteChanged(object sender, int listingId)
        {
            if (_homeControl != null && !_homeControl.IsDisposed)
            {
                _homeControl.RefreshListingFavoriteVisual(listingId);
            }

            if (_favoritesControl != null && !_favoritesControl.IsDisposed)
            {
                _favoritesControl.RefreshData();
            }

            if (_profileControl != null && !_profileControl.IsDisposed)
            {
                _profileControl.RefreshStatistics();
            }
        }

        private void UserStore_UserProfileUpdated(object sender, UserPreviewModel updatedUser)
        {
            UpdateHeaderUserDisplay();

            if (_profileControl != null && !_profileControl.IsDisposed)
            {
                _profileControl.RefreshData();
            }
        }

        private void UserStore_UsersChanged(object sender, EventArgs e)
        {
            if (_homeControl != null && !_homeControl.IsDisposed)
            {
                _homeControl.RefreshFromStore(null);
            }

            if (_favoritesControl != null && !_favoritesControl.IsDisposed)
            {
                _favoritesControl.RefreshData();
            }
        }

        private void ProfileControl_NavigateToMyListingsRequested(object sender, ListingStatus? statusFilter)
        {
            NavigateToMyListings();
            if (_activeControl == _myListingsControl && _myListingsControl != null && !_myListingsControl.IsDisposed)
            {
                _myListingsControl.SelectStatusTab(statusFilter);
            }
        }

        private void ProfileControl_NavigateToFavoritesRequested(object sender, EventArgs e)
        {
            NavigateToFavorites();
        }

        private void FavoritesControl_ExploreListingsRequested(object sender, EventArgs e)
        {
            NavigateToHome();
        }

        private void FavoritesControl_ListingSelected(object sender, int listingId)
        {
            OpenListingDetailById(listingId);
        }

        private void MyListingsControl_CreateListingRequested(object sender, EventArgs e)
        {
            OpenCreateListingForm();
        }

        private void MyListingsControl_ViewListingRequested(object sender, int listingId)
        {
            OpenListingDetailById(listingId, ownerAccess: true);
        }

        private void MyListingsControl_EditListingRequested(object sender, int listingId)
        {
            OpenEditListingForm(listingId);
        }

        public void OpenEditListingForm(int listingId)
        {
            if (_isEditOpen || _isCreateOpen || _isDetailOpen)
            {
                return;
            }

            if (_isPostgresMode)
            {
                _isEditOpen = true;
                bool invalidated = false;
                bool saved = false;
                try
                {
                    using (EditListingForm editForm = new EditListingForm(
                        _serviceContainer.CatalogService,
                        _serviceContainer.ListingService,
                        _serviceContainer.SessionManager,
                        listingId))
                    {
                        DialogResult dr = editForm.ShowDialog(this);
                        invalidated = editForm.SessionInvalidated;
                        saved = dr == DialogResult.OK && editForm.WasSaved;
                    }
                }
                finally
                {
                    _isEditOpen = false;
                }

                if (invalidated)
                {
                    HandleSessionInvalidated();
                    return;
                }

                if (saved && _myListingsControl != null && !_myListingsControl.IsDisposed)
                {
                    TriggerMyListingsRefreshAsync(listingId);
                }
                return;
            }

            string errorMessage;
            if (!_listingStore.CanEdit(listingId, _listingStore.CurrentUserId, out errorMessage))
            {
                MessageBox.Show(
                    errorMessage ?? "Bu ilan düzenlenemez.",
                    "Gaziden",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            _isEditOpen = true;
            try
            {
                using (EditListingForm editForm = new EditListingForm(_listingStore, listingId))
                {
                    if (!editForm.LoadedSuccessfully)
                    {
                        return;
                    }

                    if (editForm.ShowDialog(this) == DialogResult.OK &&
                        _myListingsControl != null &&
                        !_myListingsControl.IsDisposed)
                    {
                        _myListingsControl.SelectRowByListingId(listingId);
                    }
                }
            }
            finally
            {
                _isEditOpen = false;
            }
        }

        private void ExecuteGlobalSearch()
        {
            if (!CanLeaveActiveControl())
            {
                return;
            }

            NavigateToHome();
            if (_homeControl != null)
            {
                _homeControl.SetSearchQuery(txtSearch.Text);
            }
        }

        private void HomeControl_SearchResetRequested(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                txtSearch.Text = string.Empty;
            }
        }

        private void HomeControl_ListingSelected(object sender, ListingPreviewModel listing)
        {
            if (listing == null)
            {
                return;
            }

            OpenListingDetail(listing);
        }

        public void OpenListingDetailById(int listingId, ListingPreviewModel previewOverride = null, bool ownerAccess = false)
        {
            if (_isDetailOpen)
            {
                return;
            }

            if (_isPostgresMode)
            {
                _isDetailOpen = true;
                bool detailInvalidatedSession = false;
                bool favoriteChanged = false;
                bool? latestFavoriteState = null;
                try
                {
                    using (ListingDetailForm detailForm = new ListingDetailForm(
                        _serviceContainer.ListingService,
                        _serviceContainer.FavoriteService,
                        _serviceContainer.SessionManager,
                        listingId,
                        ownerAccess))
                    {
                        detailForm.ShowDialog(this);
                        detailInvalidatedSession = detailForm.SessionInvalidated;
                        favoriteChanged = detailForm.FavoriteChangedInSession;
                        latestFavoriteState = detailForm.LatestFavoriteState;
                    }
                }
                finally
                {
                    _isDetailOpen = false;
                }

                if (detailInvalidatedSession)
                {
                    HandleSessionInvalidated();
                    return;
                }

                if (favoriteChanged && latestFavoriteState.HasValue)
                {
                    if (_homeControl != null && !_homeControl.IsDisposed)
                    {
                        _homeControl.UpdateListingFavoriteState(listingId, latestFavoriteState.Value);
                    }

                    if (_favoritesControl != null && !_favoritesControl.IsDisposed && _activeControl == _favoritesControl)
                    {
                        TriggerFavoritesRefreshAsync();
                    }
                }
                return;
            }

            ListingDetailModel detail = _listingStore.GetDetailById(listingId);
            if (detail == null)
            {
                MessageBox.Show(
                    "Seçilen ilan bulunamadı veya artık mevcut değil.",
                    "Gaziden",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            _isDetailOpen = true;
            try
            {
                using (ListingDetailForm detailForm = new ListingDetailForm(detail, _favoriteStore, _listingStore.CurrentUserId, _userStore))
                {
                    EventHandler<int> favHandler = (s, changedId) =>
                    {
                        if (_homeControl != null && !_homeControl.IsDisposed)
                        {
                            _homeControl.RefreshListingFavoriteVisual(changedId);
                        }
                    };

                    detailForm.FavoriteStateChanged += favHandler;
                    try
                    {
                        detailForm.ShowDialog(this);
                    }
                    finally
                    {
                        detailForm.FavoriteStateChanged -= favHandler;
                    }
                }
            }
            finally
            {
                _isDetailOpen = false;
            }
        }

        private void OpenListingDetail(ListingPreviewModel listing)
        {
            OpenListingDetailById(listing.Id, listing);
        }

        private void ShowPlannedFeatureInfo(string screenName)
        {
            MessageBox.Show(
                string.Format(TrCulture, "{0} ekranı sonraki geliştirme aşamasında eklenecektir.", screenName),
                "Gaziden",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void PnlHeaderBrand_Click(object sender, EventArgs e)
        {
            NavigateToHome();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            ExecuteGlobalSearch();
        }

        private void TxtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ExecuteGlobalSearch();
            }
        }

        private void BtnCreateListing_Click(object sender, EventArgs e)
        {
            OpenCreateListingForm();
        }

        public void OpenCreateListingForm()
        {
            if (_isCreateOpen || _isDetailOpen || _isEditOpen)
            {
                return;
            }

            if (!CanLeaveActiveControl())
            {
                return;
            }

            if (_isPostgresMode)
            {
                _isCreateOpen = true;
                bool invalidated = false;
                int createdId = 0;
                bool created = false;
                try
                {
                    using (CreateListingForm createForm = new CreateListingForm(
                        _serviceContainer.CatalogService,
                        _serviceContainer.ListingService,
                        _serviceContainer.SessionManager))
                    {
                        DialogResult dr = createForm.ShowDialog(this);
                        invalidated = createForm.SessionInvalidated;
                        if (dr == DialogResult.OK && createForm.PublishedListingId > 0)
                        {
                            created = true;
                            createdId = createForm.PublishedListingId;
                        }
                    }
                }
                finally
                {
                    _isCreateOpen = false;
                }

                if (invalidated)
                {
                    HandleSessionInvalidated();
                    return;
                }

                if (created)
                {
                    if (_activeControl == _myListingsControl)
                    {
                        TriggerMyListingsRefreshAsync(createdId);
                    }
                    else
                    {
                        NavigateToHome();
                    }
                }
                return;
            }

            _isCreateOpen = true;
            try
            {
                using (CreateListingForm createForm = new CreateListingForm(_listingStore, _userStore))
                {
                    if (createForm.ShowDialog(this) == DialogResult.OK &&
                        createForm.PublishedListing != null &&
                        createForm.PublishedListing.Preview != null)
                    {
                        NavigateToHome();
                        if (_homeControl != null && !_homeControl.IsDisposed)
                        {
                            _homeControl.RefreshFromStore(createForm.PublishedListing.Preview.Id);
                        }
                    }
                }
            }
            finally
            {
                _isCreateOpen = false;
            }
        }

        private void BtnAccount_Click(object sender, EventArgs e)
        {
            Point menuLocation = new Point(0, pnlAccountHost.Height);
            cmsAccount.Show(pnlAccountHost, menuLocation);
        }

        private void BtnHome_Click(object sender, EventArgs e)
        {
            NavigateToHome();
        }

        private void BtnMyListings_Click(object sender, EventArgs e)
        {
            NavigateToMyListings();
        }

        private void BtnFavorites_Click(object sender, EventArgs e)
        {
            NavigateToFavorites();
        }

        private void BtnProfile_Click(object sender, EventArgs e)
        {
            NavigateToProfile();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            if (!CanLeaveActiveControl())
            {
                return;
            }

            if (_homeControl != null && !_homeControl.IsDisposed)
            {
                _homeControl.CancelPendingOperations();
            }

            if (_favoritesControl != null && !_favoritesControl.IsDisposed)
            {
                _favoritesControl.CancelPendingOperations();
            }

            if (_myListingsControl != null && !_myListingsControl.IsDisposed)
            {
                _myListingsControl.CancelPendingOperations();
            }

            if (_profileControl != null && !_profileControl.IsDisposed)
            {
                _profileControl.CancelPendingOperations();
            }

            ClosedByLogout = true;
            _bypassCloseGuard = true;

            if (_isPostgresMode && _serviceContainer != null && _serviceContainer.AuthService != null)
            {
                _serviceContainer.AuthService.Logout();
            }

            Close();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_homeControl != null && !_homeControl.IsDisposed)
            {
                _homeControl.CancelPendingOperations();
            }

            if (_favoritesControl != null && !_favoritesControl.IsDisposed)
            {
                _favoritesControl.CancelPendingOperations();
            }

            if (_myListingsControl != null && !_myListingsControl.IsDisposed)
            {
                _myListingsControl.CancelPendingOperations();
            }

            if (_profileControl != null && !_profileControl.IsDisposed)
            {
                _profileControl.CancelPendingOperations();
            }

            if (_bypassCloseGuard)
            {
                return;
            }

            if (!CanLeaveActiveControl())
            {
                e.Cancel = true;
            }
        }

        private void PnlBrandIcon_Paint(object sender, PaintEventArgs e)
        {
            Rectangle iconRect = new Rectangle(2, (pnlBrandIcon.Height - 24) / 2, 30, 24);
            BrandVisualHelper.DrawMiniCarIcon(e.Graphics, iconRect, AppTheme.Dark);
        }

        private void PnlSearchBox_Paint(object sender, PaintEventArgs e)
        {
            BrandVisualHelper.DrawRoundedCardBorder(e.Graphics, pnlSearchBox.Size, AppTheme.Border, 4, 1);
        }

        private void PnlSearchIcon_Paint(object sender, PaintEventArgs e)
        {
            Rectangle iconRect = new Rectangle(6, (pnlSearchIcon.Height - 16) / 2, 16, 16);
            BrandVisualHelper.DrawNavigationIcon(e.Graphics, iconRect, "search", AppTheme.TextSecondary);
        }

        private void BtnAccount_Paint(object sender, PaintEventArgs e)
        {
            Rectangle iconRect = new Rectangle(4, (btnAccount.Height - 16) / 2, 16, 16);
            BrandVisualHelper.DrawNavigationIcon(e.Graphics, iconRect, "profile", AppTheme.Dark);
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
