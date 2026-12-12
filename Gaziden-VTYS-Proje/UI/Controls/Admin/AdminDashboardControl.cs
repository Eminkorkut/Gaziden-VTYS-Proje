using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using Gaziden_VTYS_Proje.Data.Mock;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.UI.Theme;

namespace Gaziden_VTYS_Proje.UI.Controls.Admin
{
    public partial class AdminDashboardControl : UserControl
    {
        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        private PreviewAppContext _appContext;
        private AdminDashboardStatistics _currentStats;

        public event EventHandler NavigateToUserManagementRequested;
        public event EventHandler NavigateToListingManagementRequested;
        public event EventHandler NavigateToVehicleManagementRequested;
        public event EventHandler NavigateToReportsRequested;

        public AdminDashboardStatistics CurrentStatistics
        {
            get { return _currentStats; }
        }

        public AdminDashboardControl()
        {
            InitializeComponent();
            ApplyTheme();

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
            if (!IsInDesignMode())
            {
                SyncContentWidth();
                if (_appContext != null)
                {
                    RefreshData();
                }
            }
        }

        private bool IsInDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode;
        }

        public void SetContext(PreviewAppContext appContext)
        {
            _appContext = appContext;
            if (!IsInDesignMode())
            {
                RefreshData();
            }
        }

        public void RefreshData()
        {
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

            if (_currentStats == null || _currentStats.TotalListings <= 0)
            {
                DrawEmptyChartMessage(g, w, h, "Henüz ilan bulunmuyor.");
                return;
            }

            int total = _currentStats.TotalListings;
            int active = _currentStats.ActiveListings;
            int inactive = _currentStats.InactiveListings;
            int sold = _currentStats.SoldListings;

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

            // Sağ tarafta durum satırları (renk göstergesi + metin + adet + yüzde + mini bar)
            int legendX = donutRect.Right + 28;
            int legendW = Math.Max(120, w - legendX - 12);
            int rowY = Math.Max(16, (h - 144) / 2);

            DrawStatusLegendRow(g, legendX, rowY, legendW, "Aktif", active, total, AppTheme.Success);
            DrawStatusLegendRow(g, legendX, rowY + 48, legendW, "Pasif", inactive, total, AppTheme.TextSecondary);
            DrawStatusLegendRow(g, legendX, rowY + 96, legendW, "Satıldı", sold, total, AppTheme.Dark);
        }

        private static void DrawPieSlice(Graphics g, Rectangle rect, ref float startAngle, int value, int total, Color color)
        {
            if (value <= 0 || total <= 0)
            {
                return;
            }

            float sweep = (value * 360f) / total;
            using (SolidBrush brush = new SolidBrush(color))
            {
                g.FillPie(brush, rect, startAngle, sweep);
            }
            startAngle += sweep;
        }

        private static void DrawStatusLegendRow(Graphics g, int x, int y, int width, string label, int count, int total, Color color)
        {
            double pct = total > 0 ? (count * 100.0) / total : 0.0;
            string rightText = string.Format(TrCulture, "{0} ilan (%{1:0.0})", count, pct);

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

            if (_currentStats == null || _currentStats.TopActiveBrands == null || _currentStats.TopActiveBrands.Count == 0)
            {
                DrawEmptyChartMessage(g, w, h, "Aktif ilan bulunmuyor.");
                return;
            }

            IReadOnlyList<BrandListingCount> brands = _currentStats.TopActiveBrands;
            int maxCount = 1;
            foreach (BrandListingCount b in brands)
            {
                if (b.Count > maxCount)
                {
                    maxCount = b.Count;
                }
            }

            int rowCount = brands.Count;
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
                    BrandListingCount item = brands[i];
                    int y = topPad + (i * rowHeight);
                    int barY = y + ((rowHeight - 16) / 2);

                    RectangleF brandRect = new RectangleF(4, y, labelColW, rowHeight);
                    g.DrawString(item.Brand, brandFont, textBrush, brandRect, leftAlign);

                    g.FillRectangle(trackBrush, barX, barY, barMaxW, 16);

                    int fillW = (int)Math.Round((barMaxW * (double)item.Count) / maxCount);
                    SolidBrush barBrush = (i == 0) ? primaryBrush : darkBrush;
                    g.FillRectangle(barBrush, barX, barY, Math.Max(8, fillW), 16);

                    RectangleF countRect = new RectangleF(barX + barMaxW + 6, y, countColW, rowHeight);
                    string countText = string.Format(TrCulture, "{0} ilan", item.Count);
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

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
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
    }
}
