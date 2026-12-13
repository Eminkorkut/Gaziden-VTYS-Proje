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
using Gaziden_VTYS_Proje.Models.Reports;
using Gaziden_VTYS_Proje.Services.Reports;
using Gaziden_VTYS_Proje.UI.Theme;

namespace Gaziden_VTYS_Proje.UI.Controls.Admin
{
    public partial class ReportsControl : UserControl
    {
        private sealed class CategoryItem
        {
            public ReportCategory Category;
            public string Text;
            public override string ToString() { return Text; }
        }

        private sealed class ReportTypeItem
        {
            public ReportDefinition Definition;
            public override string ToString() { return Definition.Title; }
        }

        private sealed class ScopeItem
        {
            public ReportListingScope Scope;
            public string Text;
            public override string ToString() { return Text; }
        }

        private sealed class IdNameItem
        {
            public int? Id;
            public string Text;
            public override string ToString() { return Text; }
        }

        private sealed class LimitItem
        {
            public int? Limit;
            public string Text;
            public override string ToString() { return Text; }
        }

        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");
        private static readonly StringComparer TrComparer = StringComparer.Create(TrCulture, true);

        private PreviewAppContext _appContext;
        private SessionContext _sessionContext;
        private IReportService _reportService;
        private ReportResult _currentResult;
        private bool _isReportStale;
        private bool _isInitializing;

        public ReportResult CurrentResult
        {
            get { return _currentResult; }
        }

        public bool IsReportStale
        {
            get { return _isReportStale; }
        }

        public ReportsControl()
        {
            InitializeComponent();
            ApplyTheme();

            BrandVisualHelper.EnableDoubleBuffering(pnlScrollHost);
            BrandVisualHelper.EnableDoubleBuffering(pnlChart);
            BrandVisualHelper.EnableDoubleBuffering(dgvReportResults);

            pnlScrollHost.AutoScroll = false;
            pnlScrollHost.HorizontalScroll.Enabled = false;
            pnlScrollHost.HorizontalScroll.Visible = false;
            pnlScrollHost.HorizontalScroll.Maximum = 0;
            pnlScrollHost.AutoScroll = true;

            PopulateStaticSelectors();
        }

        private void ApplyTheme()
        {
            BackColor = AppTheme.Background;
            pnlScrollHost.BackColor = AppTheme.Background;
            lblTitle.ForeColor = AppTheme.TextPrimary;
            lblDescription.ForeColor = AppTheme.TextSecondary;
            lblDataSource.BackColor = AppTheme.Dark;
            lblDataSource.ForeColor = AppTheme.Primary;

            AppTheme.ApplyPrimaryButton(btnRunReport);
            btnExportCsv.BackColor = AppTheme.Dark;
            btnExportCsv.ForeColor = AppTheme.Surface;
            btnExportCsv.FlatAppearance.MouseOverBackColor = AppTheme.DarkHover;

            btnClearParameters.BackColor = AppTheme.Surface;
            btnClearParameters.ForeColor = AppTheme.Dark;
            btnClearParameters.FlatAppearance.BorderColor = AppTheme.Border;

            btnRefresh.BackColor = AppTheme.Surface;
            btnRefresh.ForeColor = AppTheme.Dark;
            btnRefresh.FlatAppearance.BorderColor = AppTheme.Border;

            lblTotalListings.ForeColor = AppTheme.TextPrimary;
            lblVisibleListings.ForeColor = AppTheme.Success;
            lblAveragePrice.ForeColor = AppTheme.Dark;
            lblTotalFavorites.ForeColor = AppTheme.Error;
            lblValidation.ForeColor = AppTheme.Error;
        }

        private void PopulateStaticSelectors()
        {
            _isInitializing = true;
            try
            {
                cmbReportCategory.Items.Clear();
                foreach (ReportCategory cat in Enum.GetValues(typeof(ReportCategory)))
                {
                    cmbReportCategory.Items.Add(new CategoryItem { Category = cat, Text = cat.ToTurkishText() });
                }

                cmbListingScope.Items.Clear();
                foreach (ReportListingScope sc in Enum.GetValues(typeof(ReportListingScope)))
                {
                    cmbListingScope.Items.Add(new ScopeItem { Scope = sc, Text = sc.ToTurkishText() });
                }
                cmbListingScope.SelectedIndex = 0;

                cmbCity.Items.Clear();
                cmbCity.Items.Add("Tümü");
                foreach (string c in MockVehicleCatalog.GetCities())
                {
                    cmbCity.Items.Add(c);
                }
                cmbCity.SelectedIndex = 0;

                cmbResultLimit.Items.Clear();
                cmbResultLimit.Items.Add(new LimitItem { Limit = 5, Text = "İlk 5" });
                cmbResultLimit.Items.Add(new LimitItem { Limit = 10, Text = "İlk 10" });
                cmbResultLimit.Items.Add(new LimitItem { Limit = 20, Text = "İlk 20" });
                cmbResultLimit.Items.Add(new LimitItem { Limit = null, Text = "Tümü" });
                cmbResultLimit.SelectedIndex = 1;
            }
            finally
            {
                _isInitializing = false;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!IsInDesignMode())
            {
                SyncContentWidth();
                if (_reportService != null)
                {
                    RefreshOverviewStatistics();
                }
            }
        }

        private bool IsInDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode;
        }

        public void SetContext(PreviewAppContext appContext, SessionContext sessionContext)
        {
            _appContext = appContext;
            _sessionContext = sessionContext;
            _reportService = appContext != null ? new InMemoryReportService(appContext) : null;

            if (_reportService != null)
            {
                lblDataSource.Text = "Veri Kaynağı: " + _reportService.DataSourceName;
            }

            if (!IsInDesignMode() && _reportService != null)
            {
                PopulateCatalogParameters();
                if (cmbReportCategory.Items.Count > 0 && cmbReportCategory.SelectedIndex < 0)
                {
                    cmbReportCategory.SelectedIndex = 0;
                }
                else
                {
                    PopulateReportTypesForCategory();
                }

                RefreshOverviewStatistics();
            }
        }

        public void RefreshOverviewStatistics()
        {
            if (_reportService == null)
            {
                return;
            }

            string err;
            ReportOverviewStats stats = _reportService.GetOverviewStats(_sessionContext, out err);
            if (!string.IsNullOrEmpty(err))
            {
                lblValidation.Text = err;
                return;
            }

            lblTotalListings.Text = stats.TotalListings.ToString("N0", TrCulture);
            lblVisibleListings.Text = stats.VisibleListings.ToString("N0", TrCulture);
            lblAveragePrice.Text = stats.AverageVisiblePrice.HasValue
                ? string.Format(TrCulture, "{0:N0} TL", stats.AverageVisiblePrice.Value)
                : "Veri Yok";
            lblTotalFavorites.Text = stats.TotalFavorites.ToString("N0", TrCulture);
        }

        public void NotifyPlatformDataChanged()
        {
            if (IsDisposed) return;

            RefreshOverviewStatistics();
            PopulateCatalogParameters();

            if (_currentResult != null)
            {
                _isReportStale = true;
                lblReportStatus.ForeColor = AppTheme.Error;
                lblReportStatus.Text = "Platform verileri değişti. Güncel sonuçlar için raporu yeniden çalıştırın.";
            }
        }

        private void PopulateCatalogParameters()
        {
            if (_appContext == null || _appContext.CatalogStore == null) return;

            IdNameItem prevBrand = cmbBrand.SelectedItem as IdNameItem;
            int? prevBrandId = prevBrand != null ? prevBrand.Id : null;

            _isInitializing = true;
            try
            {
                cmbBrand.Items.Clear();
                cmbBrand.Items.Add(new IdNameItem { Id = null, Text = "Tümü" });
                foreach (VehicleBrandModel b in _appContext.CatalogStore.GetAllBrands().OrderBy(x => x.Name, TrComparer))
                {
                    string suffix = b.IsActive ? string.Empty : " (Pasif)";
                    cmbBrand.Items.Add(new IdNameItem { Id = b.Id, Text = b.Name + suffix });
                }

                int idx = 0;
                if (prevBrandId.HasValue)
                {
                    for (int i = 0; i < cmbBrand.Items.Count; i++)
                    {
                        IdNameItem it = (IdNameItem)cmbBrand.Items[i];
                        if (it.Id.HasValue && it.Id.Value == prevBrandId.Value) { idx = i; break; }
                    }
                }
                cmbBrand.SelectedIndex = idx;
                PopulateModelParameterForBrand(prevBrandId);
            }
            finally
            {
                _isInitializing = false;
            }
        }

        private void PopulateModelParameterForBrand(int? brandId)
        {
            cmbModel.Items.Clear();
            cmbModel.Items.Add(new IdNameItem { Id = null, Text = "Tümü" });

            if (_appContext != null && _appContext.CatalogStore != null && brandId.HasValue)
            {
                foreach (VehicleModelEntry m in _appContext.CatalogStore.GetModelsByBrandId(brandId.Value))
                {
                    string suffix = m.IsActive ? string.Empty : " (Pasif)";
                    cmbModel.Items.Add(new IdNameItem { Id = m.Id, Text = m.Name + suffix });
                }
            }
            cmbModel.SelectedIndex = 0;
        }

        private void PopulateReportTypesForCategory()
        {
            if (_reportService == null || !(cmbReportCategory.SelectedItem is CategoryItem)) return;

            ReportCategory cat = ((CategoryItem)cmbReportCategory.SelectedItem).Category;
            _isInitializing = true;
            try
            {
                cmbReportType.Items.Clear();
                foreach (ReportDefinition def in _reportService.GetReportDefinitions().Where(d => d.Category == cat))
                {
                    cmbReportType.Items.Add(new ReportTypeItem { Definition = def });
                }

                if (cmbReportType.Items.Count > 0)
                {
                    cmbReportType.SelectedIndex = 0;
                }
            }
            finally
            {
                _isInitializing = false;
            }

            OnReportTypeSelected();
        }

        public void SelectReportType(ReportType reportType)
        {
            if (_reportService == null) return;
            ReportDefinition def = _reportService.GetReportDefinition(reportType);
            if (def == null) return;

            for (int i = 0; i < cmbReportCategory.Items.Count; i++)
            {
                if (((CategoryItem)cmbReportCategory.Items[i]).Category == def.Category)
                {
                    cmbReportCategory.SelectedIndex = i;
                    break;
                }
            }

            for (int i = 0; i < cmbReportType.Items.Count; i++)
            {
                if (((ReportTypeItem)cmbReportType.Items[i]).Definition.Type == reportType)
                {
                    cmbReportType.SelectedIndex = i;
                    break;
                }
            }
        }

        private void OnReportTypeSelected()
        {
            ReportTypeItem item = cmbReportType.SelectedItem as ReportTypeItem;
            if (item == null) return;

            ReportDefinition def = item.Definition;
            lblReportDescription.Text = string.Format(TrCulture, "{0}  [SQL Karşılığı: {1}]", def.Description, def.SqlConcepts);

            pnlParamScope.Visible = def.SupportsListingScope;
            pnlParamStartDate.Visible = def.SupportsDateRange;
            pnlParamEndDate.Visible = def.SupportsDateRange;
            pnlParamBrand.Visible = def.SupportsBrandModel;
            pnlParamModel.Visible = def.SupportsBrandModel;
            pnlParamCity.Visible = def.SupportsCity;
            pnlParamMinPrice.Visible = def.SupportsPriceRange;
            pnlParamMaxPrice.Visible = def.SupportsPriceRange;
            pnlParamMinYear.Visible = def.SupportsModelYearRange;
            pnlParamMaxYear.Visible = def.SupportsModelYearRange;
            pnlParamMinCount.Visible = def.SupportsMinListingCount;
            pnlParamLimit.Visible = def.SupportsResultLimit;

            for (int i = 0; i < cmbListingScope.Items.Count; i++)
            {
                if (((ScopeItem)cmbListingScope.Items[i]).Scope == def.DefaultScope)
                {
                    cmbListingScope.SelectedIndex = i;
                    break;
                }
            }

            // Önceki rapor sonucunun yanlış başlık altında görünmesini engelle
            ResetDisplayedResult("Bir rapor seçin ve raporu çalıştırın.");
        }

        private void ResetDisplayedResult(string emptyMessage)
        {
            _currentResult = null;
            _isReportStale = false;
            lblValidation.Text = string.Empty;
            pnlReportSummary.Visible = false;
            pnlChartCard.Visible = false;
            dgvReportResults.Visible = false;
            dgvReportResults.Rows.Clear();
            dgvReportResults.Columns.Clear();
            pnlEmptyState.Visible = true;
            lblEmptyMessage.Text = emptyMessage;
            btnExportCsv.Enabled = false;
        }

        public ReportParameters BuildCurrentParameters()
        {
            ReportTypeItem typeItem = cmbReportType.SelectedItem as ReportTypeItem;
            if (typeItem == null) return null;

            ScopeItem scopeItem = cmbListingScope.SelectedItem as ScopeItem;
            IdNameItem brandItem = cmbBrand.SelectedItem as IdNameItem;
            IdNameItem modelItem = cmbModel.SelectedItem as IdNameItem;
            LimitItem limitItem = cmbResultLimit.SelectedItem as LimitItem;
            string city = cmbCity.SelectedItem as string;

            return new ReportParameters
            {
                ReportType = typeItem.Definition.Type,
                ListingScope = scopeItem != null ? scopeItem.Scope : typeItem.Definition.DefaultScope,
                StartDate = dtpStartDate.Checked ? (DateTime?)dtpStartDate.Value.Date : null,
                EndDate = dtpEndDate.Checked ? (DateTime?)dtpEndDate.Value.Date : null,
                BrandId = brandItem != null ? brandItem.Id : null,
                VehicleModelId = modelItem != null ? modelItem.Id : null,
                City = (!string.IsNullOrWhiteSpace(city) && city != "Tümü") ? city : null,
                MinPrice = nudMinPrice.Value > 0 ? (decimal?)nudMinPrice.Value : null,
                MaxPrice = nudMaxPrice.Value > 0 ? (decimal?)nudMaxPrice.Value : null,
                MinModelYear = nudMinYear.Value > 0 ? (int?)nudMinYear.Value : null,
                MaxModelYear = nudMaxYear.Value > 0 ? (int?)nudMaxYear.Value : null,
                MinListingCount = nudMinListingCount.Value > 0 ? (int?)nudMinListingCount.Value : null,
                ResultLimit = limitItem != null ? limitItem.Limit : null
            };
        }

        public bool RunCurrentReport()
        {
            lblValidation.Text = string.Empty;

            if (_reportService == null)
            {
                lblValidation.Text = "Raporlama servisi başlatılmadı.";
                return false;
            }

            ReportParameters parameters = BuildCurrentParameters();
            if (parameters == null)
            {
                lblValidation.Text = "Lütfen bir rapor türü seçin.";
                return false;
            }

            string err;
            ReportResult result = _reportService.GenerateReport(_sessionContext, parameters, out err);
            if (result == null)
            {
                lblValidation.Text = err ?? "Rapor hesaplanamadı.";
                return false;
            }

            _currentResult = result;
            _isReportStale = false;
            BindReportResult(result);
            RefreshOverviewStatistics();
            return true;
        }

        private void BindReportResult(ReportResult result)
        {
            pnlReportSummary.Visible = true;
            lblResultCount.Text = string.Format(TrCulture, "{0} • {1:N0} satır", result.Title, result.TotalRowCount);
            lblGeneratedAt.Text = string.Format(TrCulture, "Hesaplama: {0:dd.MM.yyyy HH:mm:ss} • {1}", result.GeneratedAt, result.DataSource);
            lblReportStatus.ForeColor = AppTheme.Success;
            lblReportStatus.Text = "Güncel";

            List<string> detailParts = new List<string>();
            if (!string.IsNullOrWhiteSpace(result.AppliedFiltersSummary)) detailParts.Add(result.AppliedFiltersSummary);
            if (!string.IsNullOrWhiteSpace(result.AdditionalSummary)) detailParts.Add(result.AdditionalSummary);
            if (!string.IsNullOrWhiteSpace(result.DisclaimerNote)) detailParts.Add(result.DisclaimerNote);
            lblSummaryDetails.Text = string.Join("  |  ", detailParts);

            bool hasChart = result.Chart != null && result.Chart.Kind != ReportChartKind.None && result.Chart.Points.Count > 0;
            pnlChartCard.Visible = hasChart;
            if (hasChart)
            {
                pnlChart.Invalidate();
            }

            dgvReportResults.SuspendLayout();
            try
            {
                dgvReportResults.Rows.Clear();
                dgvReportResults.Columns.Clear();

                foreach (ReportColumn col in result.Columns)
                {
                    DataGridViewTextBoxColumn gridCol = new DataGridViewTextBoxColumn();
                    gridCol.Name = col.Key;
                    gridCol.HeaderText = col.Header;
                    gridCol.FillWeight = col.FillWeight;
                    gridCol.ReadOnly = true;
                    if (col.IsNumeric)
                    {
                        gridCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        gridCol.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                    dgvReportResults.Columns.Add(gridCol);
                }

                foreach (object[] rowData in result.Rows)
                {
                    object[] displayRow = new object[result.Columns.Count];
                    for (int c = 0; c < result.Columns.Count; c++)
                    {
                        object val = (rowData != null && c < rowData.Length) ? rowData[c] : null;
                        displayRow[c] = FormatCellValue(val, result.Columns[c].Format);
                    }
                    dgvReportResults.Rows.Add(displayRow);
                }
            }
            finally
            {
                dgvReportResults.ResumeLayout(true);
            }

            if (result.TotalRowCount == 0)
            {
                dgvReportResults.Visible = false;
                pnlEmptyState.Visible = true;
                lblEmptyMessage.Text = "Seçilen kriterlere uygun kayıt bulunamadı.";
                btnExportCsv.Enabled = false;
            }
            else
            {
                pnlEmptyState.Visible = false;
                dgvReportResults.Visible = true;
                dgvReportResults.ClearSelection();
                btnExportCsv.Enabled = true;
            }

            SyncContentWidth();
        }

        private static string FormatCellValue(object value, ReportColumnFormat format)
        {
            if (value == null || value == DBNull.Value)
            {
                return "-";
            }

            switch (format)
            {
                case ReportColumnFormat.Integer:
                    return Convert.ToInt64(value, CultureInfo.InvariantCulture).ToString("N0", TrCulture);
                case ReportColumnFormat.Currency:
                    return string.Format(TrCulture, "{0:N0} TL", Convert.ToDecimal(value, CultureInfo.InvariantCulture));
                case ReportColumnFormat.Percentage:
                    return string.Format(TrCulture, "%{0:0.0}", Convert.ToDouble(value, CultureInfo.InvariantCulture));
                case ReportColumnFormat.Date:
                    return value is DateTime ? ((DateTime)value).ToString("dd.MM.yyyy", TrCulture) : value.ToString();
                case ReportColumnFormat.DateTime:
                    return value is DateTime ? ((DateTime)value).ToString("dd.MM.yyyy HH:mm", TrCulture) : value.ToString();
                default:
                    return value.ToString();
            }
        }

        public void ClearParameters()
        {
            _isInitializing = true;
            try
            {
                dtpStartDate.Checked = false;
                dtpEndDate.Checked = false;
                if (cmbBrand.Items.Count > 0) cmbBrand.SelectedIndex = 0;
                PopulateModelParameterForBrand(null);
                if (cmbCity.Items.Count > 0) cmbCity.SelectedIndex = 0;
                nudMinPrice.Value = 0;
                nudMaxPrice.Value = 0;
                nudMinYear.Value = 0;
                nudMaxYear.Value = 0;
                nudMinListingCount.Value = 0;
                if (cmbResultLimit.Items.Count > 1) cmbResultLimit.SelectedIndex = 1;
                lblValidation.Text = string.Empty;
            }
            finally
            {
                _isInitializing = false;
            }
        }

        public bool CanExportCurrentReport(out string errorMessage)
        {
            if (!InMemoryListingStore.EnsureActiveAdminSession(_sessionContext, _appContext != null ? _appContext.UserStore : null, out errorMessage))
            {
                return false;
            }

            if (_currentResult == null || _currentResult.TotalRowCount == 0)
            {
                errorMessage = "Dışa aktarılacak rapor sonucu bulunmamaktadır.";
                return false;
            }

            if (_isReportStale)
            {
                errorMessage = "Platform verileri değişti. CSV dışa aktarma öncesinde lütfen raporu yeniden çalıştırın.";
                return false;
            }

            errorMessage = null;
            return true;
        }

        private void BtnExportCsv_Click(object sender, EventArgs e)
        {
            string err;
            if (!CanExportCurrentReport(out err))
            {
                MessageBox.Show(err, "Gaziden - CSV Dışa Aktarma", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV Dosyası (*.csv)|*.csv";
                sfd.FileName = CsvExportHelper.BuildDefaultFileName(_currentResult);
                sfd.Title = "Raporu CSV Olarak Kaydet";

                if (sfd.ShowDialog(FindForm()) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    CsvExportHelper.ExportToFile(_currentResult, sfd.FileName);
                    MessageBox.Show("Rapor başarıyla CSV olarak dışa aktarıldı.", "Gaziden", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception)
                {
                    MessageBox.Show("CSV dosyası kaydedilirken bir hata oluştu. Lütfen dosya yolunu ve yazma izinlerini kontrol edin.", "Gaziden - Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void PnlChart_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (_currentResult == null || _currentResult.Chart == null || _currentResult.Chart.Points.Count == 0)
            {
                return;
            }

            ReportChartData chart = _currentResult.Chart;
            int w = pnlChart.Width;
            int h = pnlChart.Height;

            using (Font titleFont = new Font(AppTheme.FontFamilySemibold, 10F, FontStyle.Bold))
            using (Font subFont = new Font(AppTheme.FontFamily, 8F))
            using (SolidBrush titleBrush = new SolidBrush(AppTheme.TextPrimary))
            using (SolidBrush subBrush = new SolidBrush(AppTheme.TextSecondary))
            {
                g.DrawString(chart.Title ?? string.Empty, titleFont, titleBrush, new PointF(4, 0));
                if (!string.IsNullOrWhiteSpace(chart.Subtitle))
                {
                    g.DrawString(chart.Subtitle, subFont, subBrush, new PointF(4, 18));
                }
            }

            Rectangle plot = new Rectangle(4, 34, Math.Max(80, w - 12), Math.Max(60, h - 40));

            switch (chart.Kind)
            {
                case ReportChartKind.HorizontalBar:
                    DrawHorizontalBarChart(g, plot, chart.Points);
                    break;
                case ReportChartKind.VerticalBar:
                    DrawVerticalBarChart(g, plot, chart.Points);
                    break;
                case ReportChartKind.Donut:
                    DrawDonutChart(g, plot, chart.Points);
                    break;
                case ReportChartKind.Line:
                    DrawLineChart(g, plot, chart.Points);
                    break;
            }
        }

        private static void DrawHorizontalBarChart(Graphics g, Rectangle plot, List<ReportChartPoint> pts)
        {
            double maxVal = Math.Max(1.0, pts.Max(p => p.Value));
            int count = pts.Count;
            int rowH = Math.Min(28, Math.Max(16, plot.Height / Math.Max(1, count)));
            int labelW = Math.Min(160, plot.Width / 3);
            int valW = 100;
            int barX = plot.X + labelW + 8;
            int barMaxW = Math.Max(40, plot.Width - labelW - valW - 18);

            using (Font f = new Font(AppTheme.FontFamily, 8.25F))
            using (SolidBrush txt = new SolidBrush(AppTheme.TextPrimary))
            using (SolidBrush sub = new SolidBrush(AppTheme.TextSecondary))
            using (SolidBrush track = new SolidBrush(AppTheme.Background))
            using (SolidBrush pri = new SolidBrush(AppTheme.Primary))
            using (SolidBrush dark = new SolidBrush(AppTheme.Dark))
            using (StringFormat leftSf = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
            using (StringFormat rightSf = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
            {
                for (int i = 0; i < count; i++)
                {
                    int y = plot.Y + (i * rowH);
                    g.DrawString(pts[i].Label, f, txt, new RectangleF(plot.X, y, labelW, rowH), leftSf);
                    int barY = y + ((rowH - 12) / 2);
                    g.FillRectangle(track, barX, barY, barMaxW, 12);
                    int fillW = (int)Math.Round((barMaxW * pts[i].Value) / maxVal);
                    if (fillW > 0)
                    {
                        g.FillRectangle(i == 0 ? pri : dark, barX, barY, Math.Max(4, fillW), 12);
                    }
                    g.DrawString(pts[i].ValueLabel ?? pts[i].Value.ToString(TrCulture), f, sub, new RectangleF(barX + barMaxW + 4, y, valW, rowH), rightSf);
                }
            }
        }

        private static void DrawVerticalBarChart(Graphics g, Rectangle plot, List<ReportChartPoint> pts)
        {
            double maxVal = Math.Max(1.0, pts.Max(p => p.Value));
            int count = pts.Count;
            int barSlot = Math.Max(36, plot.Width / Math.Max(1, count));
            int barW = Math.Min(48, Math.Max(16, barSlot - 16));
            int chartBottom = plot.Bottom - 26;
            int chartH = Math.Max(40, chartBottom - plot.Top - 16);

            using (Font f = new Font(AppTheme.FontFamily, 8F))
            using (SolidBrush txt = new SolidBrush(AppTheme.TextPrimary))
            using (SolidBrush pri = new SolidBrush(AppTheme.Primary))
            using (SolidBrush dark = new SolidBrush(AppTheme.Dark))
            using (Pen axis = new Pen(AppTheme.Border, 1f))
            using (StringFormat center = new StringFormat { Alignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
            {
                g.DrawLine(axis, plot.Left, chartBottom, plot.Right, chartBottom);
                for (int i = 0; i < count; i++)
                {
                    int cx = plot.Left + (i * barSlot) + (barSlot / 2);
                    int barH = (int)Math.Round((chartH * pts[i].Value) / maxVal);
                    int x = cx - (barW / 2);
                    int y = chartBottom - barH;
                    if (barH > 0)
                    {
                        g.FillRectangle(i == 0 ? pri : dark, x, y, barW, barH);
                    }
                    g.DrawString(pts[i].ValueLabel ?? pts[i].Value.ToString(TrCulture), f, txt, new RectangleF(cx - (barSlot / 2), y - 16, barSlot, 16), center);
                    g.DrawString(pts[i].Label, f, txt, new RectangleF(cx - (barSlot / 2), chartBottom + 4, barSlot, 20), center);
                }
            }
        }

        private static void DrawDonutChart(Graphics g, Rectangle plot, List<ReportChartPoint> pts)
        {
            double total = pts.Sum(p => p.Value);
            if (total <= 0) return;

            Color[] palette = { AppTheme.Success, AppTheme.TextSecondary, AppTheme.Dark, AppTheme.Primary, AppTheme.Error };
            int size = Math.Min(132, Math.Min(plot.Height - 8, (plot.Width / 2) - 16));
            Rectangle donut = new Rectangle(plot.X + 12, plot.Y + ((plot.Height - size) / 2), size, size);

            float start = -90f;
            for (int i = 0; i < pts.Count; i++)
            {
                if (pts[i].Value <= 0) continue;
                float sweep = (float)((pts[i].Value * 360.0) / total);
                using (SolidBrush b = new SolidBrush(palette[i % palette.Length]))
                {
                    g.FillPie(b, donut, start, sweep);
                }
                start += sweep;
            }

            int hole = (int)(size * 0.28f);
            using (SolidBrush white = new SolidBrush(AppTheme.Surface))
            {
                g.FillEllipse(white, donut.X + hole, donut.Y + hole, donut.Width - (hole * 2), donut.Height - (hole * 2));
            }

            int lx = donut.Right + 28;
            using (Font f = new Font(AppTheme.FontFamily, 9F))
            using (SolidBrush txt = new SolidBrush(AppTheme.TextPrimary))
            {
                for (int i = 0; i < pts.Count; i++)
                {
                    int ly = plot.Y + 14 + (i * 28);
                    using (SolidBrush dot = new SolidBrush(palette[i % palette.Length]))
                    {
                        g.FillEllipse(dot, lx, ly + 4, 10, 10);
                    }
                    g.DrawString(pts[i].Label + " — " + (pts[i].ValueLabel ?? pts[i].Value.ToString(TrCulture)), f, txt, lx + 18, ly);
                }
            }
        }

        private static void DrawLineChart(Graphics g, Rectangle plot, List<ReportChartPoint> pts)
        {
            double maxVal = Math.Max(1.0, pts.Max(p => p.Value));
            int bottom = plot.Bottom - 26;
            int top = plot.Top + 14;
            int chartH = Math.Max(40, bottom - top);
            int left = plot.Left + 24;
            int right = plot.Right - 24;
            int spanW = Math.Max(40, right - left);

            PointF[] coords = new PointF[pts.Count];
            for (int i = 0; i < pts.Count; i++)
            {
                float x = pts.Count == 1 ? left + (spanW / 2f) : left + ((spanW * i) / (float)(pts.Count - 1));
                float y = bottom - (float)((chartH * pts[i].Value) / maxVal);
                coords[i] = new PointF(x, y);
            }

            using (Pen axis = new Pen(AppTheme.Border, 1f))
            using (Pen line = new Pen(AppTheme.Dark, 2.2f))
            using (SolidBrush dot = new SolidBrush(AppTheme.Primary))
            using (Pen dotBorder = new Pen(AppTheme.Dark, 1.5f))
            using (Font f = new Font(AppTheme.FontFamily, 8F))
            using (SolidBrush txt = new SolidBrush(AppTheme.TextPrimary))
            using (StringFormat center = new StringFormat { Alignment = StringAlignment.Center })
            {
                g.DrawLine(axis, left, bottom, right, bottom);
                if (coords.Length > 1)
                {
                    g.DrawLines(line, coords);
                }

                for (int i = 0; i < coords.Length; i++)
                {
                    g.FillEllipse(dot, coords[i].X - 4, coords[i].Y - 4, 8, 8);
                    g.DrawEllipse(dotBorder, coords[i].X - 4, coords[i].Y - 4, 8, 8);
                    g.DrawString(pts[i].Label, f, txt, new RectangleF(coords[i].X - 28, bottom + 4, 56, 18), center);
                }
            }
        }

        private void PnlScrollHost_Resize(object sender, EventArgs e)
        {
            SyncContentWidth();
        }

        private void SyncContentWidth()
        {
            int available = Math.Max(600, pnlScrollHost.ClientSize.Width - pnlScrollHost.Padding.Horizontal - 6);
            tlpRoot.MaximumSize = new Size(available, 0);
            if (tlpRoot.Width != available)
            {
                tlpRoot.Width = available;
            }
            pnlScrollHost.HorizontalScroll.Visible = false;
            pnlScrollHost.PerformLayout();
            pnlChart.Invalidate();
        }

        private void CmbReportCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_isInitializing) PopulateReportTypesForCategory();
        }

        private void CmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_isInitializing) OnReportTypeSelected();
        }

        private void CmbBrand_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isInitializing) return;
            IdNameItem sel = cmbBrand.SelectedItem as IdNameItem;
            PopulateModelParameterForBrand(sel != null ? sel.Id : null);
        }

        private void BtnRunReport_Click(object sender, EventArgs e)
        {
            RunCurrentReport();
        }

        private void BtnClearParameters_Click(object sender, EventArgs e)
        {
            ClearParameters();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            RefreshOverviewStatistics();
            if (_currentResult != null)
            {
                RunCurrentReport();
            }
        }

        private void CardBorder_Paint(object sender, PaintEventArgs e)
        {
            Panel p = sender as Panel;
            if (p != null) BrandVisualHelper.DrawRoundedCardBorder(e.Graphics, p.Size, AppTheme.CardBorder, 6, 1);
        }
    }
}
