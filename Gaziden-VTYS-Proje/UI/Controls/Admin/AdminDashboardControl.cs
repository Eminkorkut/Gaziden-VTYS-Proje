using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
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
    public partial class AdminDashboardControl : UserControl
    {
        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        private PreviewAppContext _appContext;
        private AdminDashboardStatistics _currentStats;
        private AdminDashboardService _dashboardService;
        private SessionManager _sessionManager;
        private AdminDashboardData _postgresData;
        private bool _isPostgresMode;
        private long _requestSequence;
        private CancellationTokenSource _loadCts;
        private ToolTip _statToolTip;

        public event EventHandler NavigateToUserManagementRequested;
        public event EventHandler NavigateToListingManagementRequested;
        public event EventHandler NavigateToVehicleManagementRequested;
        public event EventHandler NavigateToReportsRequested;
        public event EventHandler SessionInvalidated;

        public AdminDashboardStatistics CurrentStatistics
        {
            get { return _currentStats; }
        }

        public AdminDashboardData CurrentPostgresData
        {
            get { return _postgresData; }
        }

        public AdminDashboardControl()
        {
            InitializeComponent();
            ApplyTheme();

            _statToolTip = new ToolTip();

            BrandVisualHelper.EnableDoubleBuffering(pnlScrollHost);
            BrandVisualHelper.EnableDoubleBuffering(pnlListingStatusChart);
            BrandVisualHelper.EnableDoubleBuffering(pnlBrandDistribution);
            BrandVisualHelper.EnableDoubleBuffering(dgvRecentListings);
            BrandVisualHelper.EnableDoubleBuffering(dgvRecentUsers);

            pnlScrollHost.AutoScroll = false;
            pnlScrollHost.HorizontalScroll.Enabled = false;
            pnlScrollHost.HorizontalScroll.Visible = false;
            pnlScrollHost.HorizontalScroll.Maximum = 0;
            pnlScrollHost.AutoScroll = true;

            lblCurrentDate.Text = DateTime.Today.ToString("dd MMMM yyyy", TrCulture);
            Disposed += AdminDashboardControl_Disposed;
        }

        private void ApplyTheme()
        {
            BackColor = AppTheme.Background;
            pnlScrollHost.BackColor = AppTheme.Background;

            lblTitle.ForeColor = AppTheme.TextPrimary;
            lblDescription.ForeColor = AppTheme.TextSecondary;
            lblPreviewDisclaimer.ForeColor = AppTheme.TextSecondary;
            lblCurrentDate.ForeColor = AppTheme.TextSecondary;

            AppTheme.ApplyPrimaryButton(btnRefresh);

            lblTotalUsers.ForeColor = AppTheme.TextPrimary;
            lblTotalListings.ForeColor = AppTheme.TextPrimary;
            lblActiveListings.ForeColor = AppTheme.Success;
            lblInactiveListings.ForeColor = AppTheme.TextSecondary;
            lblSoldListings.ForeColor = AppTheme.Dark;
            lblTotalFavorites.ForeColor = AppTheme.Error;

            btnViewAllListings.BackColor = AppTheme.Surface;
            btnViewAllListings.ForeColor = AppTheme.Dark;
            btnViewAllListings.FlatAppearance.BorderColor = AppTheme.Border;

            btnViewAllUsers.BackColor = AppTheme.Surface;
            btnViewAllUsers.ForeColor = AppTheme.Dark;
            btnViewAllUsers.FlatAppearance.BorderColor = AppTheme.Border;

            Button[] quickButtons = { btnQuickUsers, btnQuickListings, btnQuickVehicles, btnQuickReports };
            foreach (Button btn in quickButtons)
            {
                btn.BackColor = AppTheme.Dark;
                btn.ForeColor = AppTheme.Surface;
                btn.FlatAppearance.MouseOverBackColor = AppTheme.DarkHover;
                btn.FlatAppearance.MouseDownBackColor = AppTheme.DarkPressed;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (IsInDesignMode())
            {
                return;
            }

            SyncContentWidth();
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

        public void SetPostgresServices(AdminDashboardService dashboardService, SessionManager sessionManager)
        {
            if (dashboardService == null)
            {
                throw new ArgumentNullException("dashboardService");
            }

            if (sessionManager == null)
            {
                throw new ArgumentNullException("sessionManager");
            }

            _dashboardService = dashboardService;
            _sessionManager = sessionManager;
            _isPostgresMode = true;
            _appContext = null;
            _currentStats = null;
            lblPreviewDisclaimer.Text = "Canlı PostgreSQL verileri yükleniyor...";
        }

        public void CancelPendingOperations()
        {
            CancelTokenSourceSafely(_loadCts);
        }

        public async Task RefreshPostgresAsync()
        {
            if (!_isPostgresMode || _dashboardService == null || IsDisposed)
            {
                return;
            }

            long mySeq = ++_requestSequence;
            CancellationTokenSource cts = ReplaceCancellationSource(ref _loadCts);
            SessionContext activeSession = _sessionManager != null ? _sessionManager.CurrentSession : null;

            lblCurrentDate.Text = DateTime.Today.ToString("dd MMMM yyyy", TrCulture);
            lblPreviewDisclaimer.ForeColor = AppTheme.TextSecondary;
            lblPreviewDisclaimer.Text = "Canlı PostgreSQL verileri yükleniyor...";
            btnRefresh.Enabled = false;

            AdminDashboardReadResult result = null;
            try
            {
                result = await _dashboardService.GetDashboardDataAsync(cts.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            finally
            {
                if (!IsDisposed)
                {
                    btnRefresh.Enabled = true;
                }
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

            if (!result.IsSuccess || result.Data == null)
            {
                lblPreviewDisclaimer.ForeColor = AppTheme.Error;
                lblPreviewDisclaimer.Text = string.IsNullOrWhiteSpace(result.ErrorMessage)
                    ? "Dashboard verileri yüklenemedi."
                    : result.ErrorMessage;
                return;
            }

            _postgresData = result.Data;
            BindPostgresDashboard(result.Data);
        }

        private async void TriggerPostgresRefresh()
        {
            await RefreshPostgresAsync();
        }

        private void BindPostgresDashboard(AdminDashboardData data)
        {
            pnlScrollHost.AutoScroll = false;
            pnlScrollHost.HorizontalScroll.Enabled = false;
            pnlScrollHost.HorizontalScroll.Visible = false;
            pnlScrollHost.HorizontalScroll.Maximum = 0;
            pnlScrollHost.AutoScroll = true;

            lblTotalUsers.Text = data.TotalUsers.ToString("N0", TrCulture);
            lblTotalListings.Text = data.TotalListings.ToString("N0", TrCulture);
            lblActiveListings.Text = data.ActiveListings.ToString("N0", TrCulture);
            lblInactiveListings.Text = data.InactiveListings.ToString("N0", TrCulture);
            lblSoldListings.Text = data.SoldListings.ToString("N0", TrCulture);
            lblTotalFavorites.Text = data.TotalFavorites.ToString("N0", TrCulture);

            lblPreviewDisclaimer.ForeColor = AppTheme.TextSecondary;
            lblPreviewDisclaimer.Text = string.Format(
                TrCulture,
                "Canlı PostgreSQL verileri  •  Herkese görünür aktif ilan: {0:N0} / {1:N0}",
                data.VisibleListings,
                data.ActiveListings);

            if (_statToolTip != null)
            {
                string tip = string.Format(
                    TrCulture,
                    "Aktif durumdaki toplam ilan: {0:N0} | Herkese görünür (Active + Unrestricted + aktif satıcı): {1:N0}",
                    data.ActiveListings,
                    data.VisibleListings);
                _statToolTip.SetToolTip(lblActiveListings, tip);
            }

            BindPostgresRecentListings(data.RecentListings);
            BindPostgresRecentUsers(data.RecentUsers);

            pnlListingStatusChart.Invalidate();
            pnlBrandDistribution.Invalidate();
        }

        private void BindPostgresRecentListings(List<AdminDashboardRecentListingItem> listings)
        {
            dgvRecentListings.Rows.Clear();

            if (listings == null || listings.Count == 0)
            {
                return;
            }

            for (int i = 0; i < listings.Count; i++)
            {
                AdminDashboardRecentListingItem item = listings[i];
                string formattedPrice = string.Format(TrCulture, "{0:N0} TL", item.Price);
                string formattedDate = item.CreatedAt.ToLocalTime().ToString("dd.MM.yyyy", TrCulture);
                string statusText = item.Status.ToTurkishText();

                dgvRecentListings.Rows.Add(
                    "#" + item.ListingId.ToString(TrCulture),
                    item.Title ?? string.Empty,
                    string.IsNullOrWhiteSpace(item.SellerFullName) ? "Belirtilmemiş" : item.SellerFullName,
                    formattedPrice,
                    formattedDate,
                    statusText);
            }

            dgvRecentListings.ClearSelection();
        }

        private void BindPostgresRecentUsers(List<AdminDashboardRecentUserItem> users)
        {
            dgvRecentUsers.Rows.Clear();

            if (users == null || users.Count == 0)
            {
                return;
            }

            for (int i = 0; i < users.Count; i++)
            {
                AdminDashboardRecentUserItem user = users[i];
                dgvRecentUsers.Rows.Add(
                    "#" + user.UserId.ToString(TrCulture),
                    user.FullName,
                    user.Email ?? string.Empty,
                    user.Role.ToTurkishText(),
                    user.CreatedAt.ToLocalTime().ToString("dd.MM.yyyy", TrCulture));
            }

            dgvRecentUsers.ClearSelection();
        }

        public void SetContext(PreviewAppContext appContext)
        {
            _appContext = appContext;
            _isPostgresMode = false;
            _postgresData = null;
            if (!IsInDesignMode())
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

            pnlScrollHost.AutoScroll = false;
            pnlScrollHost.HorizontalScroll.Enabled = false;
            pnlScrollHost.HorizontalScroll.Visible = false;
            pnlScrollHost.HorizontalScroll.Maximum = 0;
            pnlScrollHost.AutoScroll = true;

            lblCurrentDate.Text = DateTime.Today.ToString("dd MMMM yyyy", TrCulture);

            InMemoryUserStore userStore = _appContext != null ? _appContext.UserStore : null;
            InMemoryListingStore listingStore = _appContext != null ? _appContext.ListingStore : null;
            InMemoryFavoriteStore favoriteStore = _appContext != null ? _appContext.FavoriteStore : null;

            _currentStats = AdminDashboardStatistics.Compute(userStore, listingStore, favoriteStore);
            BindStatistics(_currentStats);
            BindRecentListings(_currentStats.RecentListings, userStore, listingStore);
            BindRecentUsers(_currentStats.RecentUsers);

            pnlListingStatusChart.Invalidate();
            pnlBrandDistribution.Invalidate();
        }

        private void BindStatistics(AdminDashboardStatistics stats)
        {
            if (stats == null)
            {
                return;
            }

            lblTotalUsers.Text = stats.TotalUsers.ToString("N0", TrCulture);
            lblTotalListings.Text = stats.TotalListings.ToString("N0", TrCulture);
            lblActiveListings.Text = stats.ActiveListings.ToString("N0", TrCulture);
            lblInactiveListings.Text = stats.InactiveListings.ToString("N0", TrCulture);
            lblSoldListings.Text = stats.SoldListings.ToString("N0", TrCulture);
            lblTotalFavorites.Text = stats.TotalFavorites.ToString("N0", TrCulture);
        }

        private void BindRecentListings(
            IReadOnlyList<ListingPreviewModel> listings,
            InMemoryUserStore userStore,
            InMemoryListingStore listingStore)
        {
            dgvRecentListings.Rows.Clear();

            if (listings == null || listings.Count == 0)
            {
                return;
            }

            foreach (ListingPreviewModel item in listings)
            {
                string sellerName = ResolveSellerName(item, userStore, listingStore);
                string formattedPrice = string.Format(TrCulture, "{0:N0} TL", item.Price);
                string formattedDate = item.ListingDate.ToString("dd.MM.yyyy", TrCulture);
                string statusText = item.Status.ToTurkishText();

                dgvRecentListings.Rows.Add(
                    "#" + item.Id.ToString(TrCulture),
                    item.Title ?? string.Empty,
                    sellerName,
                    formattedPrice,
                    formattedDate,
                    statusText);
            }

            dgvRecentListings.ClearSelection();
        }

        private static string ResolveSellerName(
            ListingPreviewModel listing,
            InMemoryUserStore userStore,
            InMemoryListingStore listingStore)
        {
            if (listing == null)
            {
                return "Belirtilmemiş";
            }

            if (userStore != null && listing.OwnerId > 0)
            {
                UserPreviewModel owner = userStore.GetById(listing.OwnerId);
                if (owner != null && !string.IsNullOrWhiteSpace(owner.FullName))
                {
                    return owner.FullName;
                }
            }

            if (listingStore != null)
            {
                ListingDetailModel detail = listingStore.GetDetailById(listing.Id);
                if (detail != null && !string.IsNullOrWhiteSpace(detail.SellerName))
                {
                    return detail.SellerName;
                }
            }

            return "Belirtilmemiş";
        }

        private void BindRecentUsers(IReadOnlyList<UserPreviewModel> users)
        {
            dgvRecentUsers.Rows.Clear();

            if (users == null || users.Count == 0)
            {
                return;
            }

            foreach (UserPreviewModel user in users)
            {
                dgvRecentUsers.Rows.Add(
                    "#" + user.Id.ToString(TrCulture),
                    user.FullName,
                    user.Email ?? string.Empty,
                    user.Role.ToTurkishText(),
                    user.CreatedAt.ToString("dd.MM.yyyy", TrCulture));
            }

            dgvRecentUsers.ClearSelection();
        }

        private void PnlScrollHost_Resize(object sender, EventArgs e)
        {
            SyncContentWidth();
        }

        private void SyncContentWidth()
        {
            int available = Math.Max(580, pnlScrollHost.ClientSize.Width - pnlScrollHost.Padding.Horizontal - 6);

            tlpRoot.MaximumSize = new Size(available, 0);
            if (tlpRoot.Width != available)
            {
                tlpRoot.Width = available;
            }

            int headerTextWidth = Math.Max(220, available - pnlHeaderRight.Width - 12);
            lblDescription.MaximumSize = new Size(headerTextWidth, 0);
            lblPreviewDisclaimer.MaximumSize = new Size(headerTextWidth, 0);

            pnlScrollHost.HorizontalScroll.Visible = false;
            pnlScrollHost.PerformLayout();

            pnlListingStatusChart.Invalidate();
            pnlBrandDistribution.Invalidate();
        }

        private void PnlListingStatusChart_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = pnlListingStatusChart.Width;
            int h = pnlListingStatusChart.Height;

            long total;
            long active;
            long inactive;
            long sold;

            if (_isPostgresMode)
            {
                if (_postgresData == null || _postgresData.TotalListings <= 0)
                {
                    DrawEmptyChartMessage(g, w, h, "Henüz ilan bulunmuyor.");
                    return;
                }

                total = _postgresData.TotalListings;
                active = _postgresData.ActiveListings;
                inactive = _postgresData.InactiveListings;
                sold = _postgresData.SoldListings;
            }
            else
            {
                if (_currentStats == null || _currentStats.TotalListings <= 0)
                {
                    DrawEmptyChartMessage(g, w, h, "Henüz ilan bulunmuyor.");
                    return;
                }

                total = _currentStats.TotalListings;
                active = _currentStats.ActiveListings;
                inactive = _currentStats.InactiveListings;
                sold = _currentStats.SoldListings;
            }

            // Sol tarafta halka grafik, sağ tarafta sayısal ve yüzdelik açıklamalar
            int donutSize = Math.Min(138, Math.Min(h - 24, (w / 2) - 24));
            if (donutSize < 70)
            {
                donutSize = 70;
            }

            int donutX = 16;
            int donutY = (h - donutSize) / 2;
            Rectangle donutRect = new Rectangle(donutX, donutY, donutSize, donutSize);

            float startAngle = -90f;
            DrawPieSlice(g, donutRect, ref startAngle, active, total, AppTheme.Success);
            DrawPieSlice(g, donutRect, ref startAngle, inactive, total, AppTheme.TextSecondary);
            DrawPieSlice(g, donutRect, ref startAngle, sold, total, AppTheme.Dark);

            // İç beyaz daire (donut boşluğu)
            int holeMargin = (int)(donutSize * 0.28f);
            Rectangle holeRect = new Rectangle(
                donutRect.X + holeMargin,
                donutRect.Y + holeMargin,
                donutRect.Width - (holeMargin * 2),
                donutRect.Height - (holeMargin * 2));

            using (SolidBrush holeBrush = new SolidBrush(AppTheme.Surface))
            {
                g.FillEllipse(holeBrush, holeRect);
            }

            using (Font centerNumFont = new Font(AppTheme.FontFamily, 14F, FontStyle.Bold))
            using (Font centerSubFont = new Font(AppTheme.FontFamily, 7.5F, FontStyle.Regular))
            using (SolidBrush textBrush = new SolidBrush(AppTheme.TextPrimary))
            using (SolidBrush subBrush = new SolidBrush(AppTheme.TextSecondary))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                Rectangle numRect = new Rectangle(holeRect.X, holeRect.Y + 4, holeRect.Width, holeRect.Height / 2);
                Rectangle subRect = new Rectangle(holeRect.X, holeRect.Y + (holeRect.Height / 2), holeRect.Width, holeRect.Height / 3);
                g.DrawString(total.ToString("N0", TrCulture), centerNumFont, textBrush, numRect, sf);
                g.DrawString("İlan", centerSubFont, subBrush, subRect, sf);
            }

            int legendX = donutRect.Right + 28;
            int legendW = Math.Max(120, w - legendX - 12);
            int rowY = Math.Max(16, (h - 144) / 2);

            DrawStatusLegendRow(g, legendX, rowY, legendW, "Aktif", active, total, AppTheme.Success);
            DrawStatusLegendRow(g, legendX, rowY + 48, legendW, "Pasif", inactive, total, AppTheme.TextSecondary);
            DrawStatusLegendRow(g, legendX, rowY + 96, legendW, "Satıldı", sold, total, AppTheme.Dark);
        }

        private static void DrawPieSlice(Graphics g, Rectangle rect, ref float startAngle, long value, long total, Color color)
        {
            if (value <= 0 || total <= 0)
            {
                return;
            }

            float sweep = (float)((value * 360.0) / total);
            using (SolidBrush brush = new SolidBrush(color))
            {
                g.FillPie(brush, rect, startAngle, sweep);
            }
            startAngle += sweep;
        }

        private static void DrawStatusLegendRow(Graphics g, int x, int y, int width, string label, long count, long total, Color color)
        {
            double pct = total > 0 ? (count * 100.0) / total : 0.0;
            string rightText = string.Format(TrCulture, "{0:N0} ilan (%{1:0.0})", count, pct);

            using (SolidBrush dotBrush = new SolidBrush(color))
            using (Font labelFont = new Font(AppTheme.FontFamilySemibold, 9.25F, FontStyle.Bold))
            using (Font valueFont = new Font(AppTheme.FontFamily, 9F, FontStyle.Regular))
            using (SolidBrush primaryBrush = new SolidBrush(AppTheme.TextPrimary))
            using (SolidBrush secondaryBrush = new SolidBrush(AppTheme.TextSecondary))
            using (SolidBrush trackBrush = new SolidBrush(AppTheme.Background))
            using (StringFormat rightAlign = new StringFormat { Alignment = StringAlignment.Far })
            {
                g.FillEllipse(dotBrush, x, y + 4, 10, 10);
                g.DrawString(label, labelFont, primaryBrush, new PointF(x + 16, y));
                g.DrawString(rightText, valueFont, secondaryBrush, new RectangleF(x + 70, y, Math.Max(50, width - 70), 20), rightAlign);

                int barY = y + 22;
                int barHeight = 8;
                g.FillRectangle(trackBrush, x, barY, width, barHeight);

                int fillWidth = total > 0 ? (int)Math.Round((width * (double)count) / total) : 0;
                if (fillWidth > 0)
                {
                    g.FillRectangle(dotBrush, x, barY, Math.Max(4, fillWidth), barHeight);
                }
            }
        }

        private void PnlBrandDistribution_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = pnlBrandDistribution.Width;
            int h = pnlBrandDistribution.Height;

            List<KeyValuePair<string, long>> brandRows = new List<KeyValuePair<string, long>>();
            if (_isPostgresMode)
            {
                if (_postgresData != null && _postgresData.TopActiveBrands != null)
                {
                    for (int i = 0; i < _postgresData.TopActiveBrands.Count; i++)
                    {
                        AdminDashboardBrandItem b = _postgresData.TopActiveBrands[i];
                        brandRows.Add(new KeyValuePair<string, long>(b.BrandName, b.ActiveListingCount));
                    }
                }
            }
            else if (_currentStats != null && _currentStats.TopActiveBrands != null)
            {
                for (int i = 0; i < _currentStats.TopActiveBrands.Count; i++)
                {
                    BrandListingCount b = _currentStats.TopActiveBrands[i];
                    brandRows.Add(new KeyValuePair<string, long>(b.Brand, b.Count));
                }
            }

            if (brandRows.Count == 0)
            {
                DrawEmptyChartMessage(g, w, h, "Aktif ilan bulunmuyor.");
                return;
            }

            long maxCount = 1;
            for (int i = 0; i < brandRows.Count; i++)
            {
                if (brandRows[i].Value > maxCount)
                {
                    maxCount = brandRows[i].Value;
                }
            }

            int rowCount = brandRows.Count;
            int topPad = 10;
            int rowHeight = Math.Min(36, Math.Max(28, (h - topPad - 8) / Math.Max(1, rowCount)));
            int labelColW = 104;
            int countColW = 64;
            int barX = labelColW + 8;
            int barMaxW = Math.Max(60, w - barX - countColW - 12);

            using (Font brandFont = new Font(AppTheme.FontFamilySemibold, 9.25F, FontStyle.Bold))
            using (Font countFont = new Font(AppTheme.FontFamily, 9F, FontStyle.Regular))
            using (SolidBrush textBrush = new SolidBrush(AppTheme.TextPrimary))
            using (SolidBrush subBrush = new SolidBrush(AppTheme.TextSecondary))
            using (SolidBrush trackBrush = new SolidBrush(AppTheme.Background))
            using (SolidBrush primaryBrush = new SolidBrush(AppTheme.Primary))
            using (SolidBrush darkBrush = new SolidBrush(AppTheme.Dark))
            using (StringFormat rightAlign = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
            using (StringFormat leftAlign = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
            {
                for (int i = 0; i < rowCount; i++)
                {
                    KeyValuePair<string, long> item = brandRows[i];
                    int y = topPad + (i * rowHeight);
                    int barY = y + ((rowHeight - 16) / 2);

                    RectangleF brandRect = new RectangleF(4, y, labelColW, rowHeight);
                    g.DrawString(item.Key, brandFont, textBrush, brandRect, leftAlign);

                    g.FillRectangle(trackBrush, barX, barY, barMaxW, 16);

                    int fillW = (int)Math.Round((barMaxW * (double)item.Value) / maxCount);
                    SolidBrush barBrush = (i == 0) ? primaryBrush : darkBrush;
                    g.FillRectangle(barBrush, barX, barY, Math.Max(8, fillW), 16);

                    RectangleF countRect = new RectangleF(barX + barMaxW + 6, y, countColW, rowHeight);
                    string countText = string.Format(TrCulture, "{0:N0} ilan", item.Value);
                    g.DrawString(countText, countFont, subBrush, countRect, rightAlign);
                }
            }
        }

        private static void DrawEmptyChartMessage(Graphics g, int width, int height, string message)
        {
            using (Font font = new Font(AppTheme.FontFamily, 9.5F, FontStyle.Regular))
            using (SolidBrush brush = new SolidBrush(AppTheme.TextSecondary))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.DrawString(message, font, brush, new RectangleF(0, 0, width, height), sf);
            }
        }

        private void DgvRecentListings_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (dgvRecentListings.Columns[e.ColumnIndex].Name == "colListingStatus" && e.Value != null)
            {
                string val = e.Value.ToString();
                if (val == "Aktif")
                {
                    e.CellStyle.ForeColor = AppTheme.Success;
                }
                else if (val == "Pasif")
                {
                    e.CellStyle.ForeColor = AppTheme.TextSecondary;
                }
                else if (val == "Satıldı")
                {
                    e.CellStyle.ForeColor = AppTheme.Dark;
                }
            }
        }

        private void StatIcon_Paint(object sender, PaintEventArgs e)
        {
            Panel p = sender as Panel;
            if (p == null)
            {
                return;
            }

            string key = p.Tag as string;
            if (string.IsNullOrEmpty(key))
            {
                return;
            }

            Color color = AppTheme.Dark;
            if (key == "shield")
            {
                color = AppTheme.Success;
            }
            else if (key == "favorites")
            {
                color = AppTheme.Error;
            }
            else if (key == "dashboard")
            {
                color = AppTheme.TextSecondary;
            }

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

        private async void BtnRefresh_Click(object sender, EventArgs e)
        {
            if (_isPostgresMode)
            {
                await RefreshPostgresAsync();
                return;
            }

            RefreshData();
        }

        private void BtnViewAllListings_Click(object sender, EventArgs e)
        {
            RaiseEvent(NavigateToListingManagementRequested);
        }

        private void BtnViewAllUsers_Click(object sender, EventArgs e)
        {
            RaiseEvent(NavigateToUserManagementRequested);
        }

        private void BtnQuickUsers_Click(object sender, EventArgs e)
        {
            RaiseEvent(NavigateToUserManagementRequested);
        }

        private void BtnQuickListings_Click(object sender, EventArgs e)
        {
            RaiseEvent(NavigateToListingManagementRequested);
        }

        private void BtnQuickVehicles_Click(object sender, EventArgs e)
        {
            RaiseEvent(NavigateToVehicleManagementRequested);
        }

        private void BtnQuickReports_Click(object sender, EventArgs e)
        {
            RaiseEvent(NavigateToReportsRequested);
        }

        private void RaiseEvent(EventHandler handler)
        {
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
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

        private void AdminDashboardControl_Disposed(object sender, EventArgs e)
        {
            CancelPendingOperations();
            if (_loadCts != null)
            {
                _loadCts.Dispose();
                _loadCts = null;
            }

            if (_statToolTip != null)
            {
                _statToolTip.Dispose();
                _statToolTip = null;
            }
        }
    }
}
