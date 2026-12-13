using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Gaziden_VTYS_Proje.Data.Mock;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.Models.Reports;

namespace Gaziden_VTYS_Proje.Services.Reports
{
    /// <summary>
    /// Ortak PreviewAppContext üzerindeki bellek içi koleksiyonlardan salt okunur olarak 15 gelişmiş rapor üretir.
    /// </summary>
    public sealed class InMemoryReportService : IReportService
    {
        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");
        private static readonly StringComparer TrComparer = StringComparer.Create(TrCulture, true);
        private static readonly IReadOnlyList<ReportDefinition> Definitions = BuildDefinitions();

        private readonly InMemoryUserStore _userStore;
        private readonly InMemoryListingStore _listingStore;
        private readonly InMemoryFavoriteStore _favoriteStore;
        private readonly InMemoryVehicleCatalogStore _catalogStore;

        public string DataSourceName
        {
            get { return "Bellek İçi Önizleme"; }
        }

        public InMemoryReportService(PreviewAppContext appContext)
            : this(
                appContext != null ? appContext.UserStore : null,
                appContext != null ? appContext.ListingStore : null,
                appContext != null ? appContext.FavoriteStore : null,
                appContext != null ? appContext.CatalogStore : null)
        {
        }

        public InMemoryReportService(
            InMemoryUserStore userStore,
            InMemoryListingStore listingStore,
            InMemoryFavoriteStore favoriteStore,
            InMemoryVehicleCatalogStore catalogStore)
        {
            _userStore = userStore;
            _listingStore = listingStore;
            _favoriteStore = favoriteStore;
            _catalogStore = catalogStore;
        }

        public IReadOnlyList<ReportDefinition> GetReportDefinitions()
        {
            return Definitions;
        }

        public ReportDefinition GetReportDefinition(ReportType reportType)
        {
            return Definitions.FirstOrDefault(d => d.Type == reportType);
        }

        public ReportOverviewStats GetOverviewStats(SessionContext actingSession, out string errorMessage)
        {
            if (!InMemoryListingStore.EnsureActiveAdminSession(actingSession, _userStore, out errorMessage))
            {
                return new ReportOverviewStats();
            }

            IReadOnlyList<ListingPreviewModel> allListings = _listingStore != null
                ? _listingStore.GetAll()
                : (IReadOnlyList<ListingPreviewModel>)new List<ListingPreviewModel>().AsReadOnly();

            List<ListingPreviewModel> visibleListings = _listingStore != null
                ? allListings.Where(x => _listingStore.IsListingVisible(x, _userStore)).ToList()
                : new List<ListingPreviewModel>();

            decimal? avgPrice = visibleListings.Count > 0
                ? (decimal?)Math.Round(visibleListings.Average(x => x.Price), 2, MidpointRounding.AwayFromZero)
                : null;

            int totalFavorites = _favoriteStore != null ? _favoriteStore.GetTotalFavoriteCount() : 0;

            return new ReportOverviewStats
            {
                TotalListings = allListings.Count,
                VisibleListings = visibleListings.Count,
                AverageVisiblePrice = avgPrice,
                TotalFavorites = totalFavorites
            };
        }

        public ReportResult GenerateReport(SessionContext actingSession, ReportParameters parameters, out string errorMessage)
        {
            if (!InMemoryListingStore.EnsureActiveAdminSession(actingSession, _userStore, out errorMessage))
            {
                return null;
            }

            if (parameters == null)
            {
                errorMessage = "Rapor parametreleri geçersiz.";
                return null;
            }

            ReportDefinition def = GetReportDefinition(parameters.ReportType);
            if (def == null)
            {
                errorMessage = "Seçilen rapor türü tanınmadı.";
                return null;
            }

            if (!ValidateParameters(parameters, out errorMessage))
            {
                return null;
            }

            // O(1) ilişkisel lookup sözlükleri (her satırda doğrusal arama yapılmaz)
            IReadOnlyList<UserPreviewModel> allUsers = _userStore != null
                ? _userStore.GetAllUsers()
                : (IReadOnlyList<UserPreviewModel>)new List<UserPreviewModel>().AsReadOnly();
            IReadOnlyList<ListingPreviewModel> allListings = _listingStore != null
                ? _listingStore.GetAll()
                : (IReadOnlyList<ListingPreviewModel>)new List<ListingPreviewModel>().AsReadOnly();
            IReadOnlyList<VehicleBrandModel> allBrands = _catalogStore != null
                ? _catalogStore.GetAllBrands()
                : (IReadOnlyList<VehicleBrandModel>)new List<VehicleBrandModel>().AsReadOnly();
            IReadOnlyList<VehicleModelEntry> allModels = _catalogStore != null
                ? _catalogStore.GetAllModels()
                : (IReadOnlyList<VehicleModelEntry>)new List<VehicleModelEntry>().AsReadOnly();

            Dictionary<int, UserPreviewModel> userMap = allUsers.ToDictionary(u => u.Id);
            Dictionary<int, VehicleBrandModel> brandMap = allBrands.ToDictionary(b => b.Id);
            Dictionary<int, VehicleModelEntry> modelMap = allModels.ToDictionary(m => m.Id);

            ReportResult result = new ReportResult
            {
                ReportType = def.Type,
                CodeSlug = def.CodeSlug,
                Title = def.Title,
                Description = def.Description,
                ScopeDescription = def.SupportsListingScope ? parameters.ListingScope.ToTurkishText() : "Platform Geneli",
                AppliedFiltersSummary = BuildFiltersSummary(def, parameters, brandMap, modelMap),
                DataSource = DataSourceName,
                GeneratedAt = DateTime.Now
            };

            switch (def.Type)
            {
                case ReportType.ListingStatusDistribution:
                    BuildReport01_StatusDistribution(result, allListings);
                    break;
                case ReportType.ListingsByCity:
                    BuildReport02_ByCity(result, allListings, parameters);
                    break;
                case ReportType.ListingsByFuelType:
                    BuildReport03_ByFuelType(result, allListings, parameters);
                    break;
                case ReportType.ListingsByDateRange:
                    BuildReport04_ByDateRange(result, allListings, parameters, userMap, brandMap, modelMap);
                    break;
                case ReportType.ListingsPerUser:
                    BuildReport05_PerUser(result, allUsers, allListings, parameters);
                    break;
                case ReportType.TopListingPublishers:
                    BuildReport06_TopPublishers(result, allUsers, allListings, parameters);
                    break;
                case ReportType.UserRoleAndStatusDistribution:
                    BuildReport07_UserRoleStatus(result, allUsers);
                    break;
                case ReportType.ListingsByBrand:
                    BuildReport08_ByBrand(result, allListings, allBrands, brandMap, parameters);
                    break;
                case ReportType.AveragePriceByBrandAndModel:
                    BuildReport09_AvgPriceByBrandModel(result, allListings, brandMap, modelMap, parameters);
                    break;
                case ReportType.VehiclesByPriceRange:
                    BuildReport10_ByPriceRange(result, allListings, brandMap, modelMap, parameters);
                    break;
                case ReportType.AboveAveragePriceListings:
                    BuildReport11_AboveAveragePrice(result, allListings, brandMap, modelMap, parameters);
                    break;
                case ReportType.PriceAnalysisByModelYear:
                    BuildReport12_PriceByModelYear(result, allListings, parameters);
                    break;
                case ReportType.MostFavoritedListings:
                    BuildReport13_MostFavorited(result, allListings, brandMap, modelMap, parameters);
                    break;
                case ReportType.AdminRestrictedListings:
                    BuildReport14_RestrictedListings(result, allListings, userMap, parameters);
                    break;
                case ReportType.SoldListingRatesByBrand:
                    BuildReport15_SoldRatesByBrand(result, allListings, brandMap);
                    break;
            }

            errorMessage = null;
            return result;
        }

        private static bool ValidateParameters(ReportParameters p, out string errorMessage)
        {
            if (p.StartDate.HasValue && p.EndDate.HasValue && p.StartDate.Value.Date > p.EndDate.Value.Date)
            {
                errorMessage = "Başlangıç tarihi bitiş tarihinden sonra olamaz.";
                return false;
            }

            if (p.MinPrice.HasValue && p.MinPrice.Value < 0)
            {
                errorMessage = "Minimum fiyat negatif olamaz.";
                return false;
            }

            if (p.MaxPrice.HasValue && p.MaxPrice.Value < 0)
            {
                errorMessage = "Maksimum fiyat negatif olamaz.";
                return false;
            }

            if (p.MinPrice.HasValue && p.MaxPrice.HasValue && p.MinPrice.Value > p.MaxPrice.Value)
            {
                errorMessage = "Minimum fiyat maksimum fiyattan büyük olamaz.";
                return false;
            }

            if (p.MinModelYear.HasValue && p.MaxModelYear.HasValue && p.MinModelYear.Value > p.MaxModelYear.Value)
            {
                errorMessage = "Minimum model yılı maksimum model yılından büyük olamaz.";
                return false;
            }

            if (p.MinListingCount.HasValue && p.MinListingCount.Value < 0)
            {
                errorMessage = "Minimum ilan sayısı negatif olamaz.";
                return false;
            }

            errorMessage = null;
            return true;
        }

        private IEnumerable<ListingPreviewModel> ApplyListingScopeAndCommonFilters(
            IReadOnlyList<ListingPreviewModel> source,
            ReportParameters p,
            bool applyCity = false,
            bool applyBrandModel = false,
            bool applyPrice = false,
            bool applyModelYear = false,
            bool applyDate = false)
        {
            IEnumerable<ListingPreviewModel> q = source;

            switch (p.ListingScope)
            {
                case ReportListingScope.VisibleOnly:
                    q = q.Where(x => _listingStore != null && _listingStore.IsListingVisible(x, _userStore));
                    break;
                case ReportListingScope.ActiveStatus:
                    q = q.Where(x => x.Status == ListingStatus.Active);
                    break;
                case ReportListingScope.InactiveStatus:
                    q = q.Where(x => x.Status == ListingStatus.Inactive);
                    break;
                case ReportListingScope.SoldStatus:
                    q = q.Where(x => x.Status == ListingStatus.Sold);
                    break;
                case ReportListingScope.RestrictedOnly:
                    q = q.Where(x => x.IsRestricted);
                    break;
            }

            if (applyCity && !string.IsNullOrWhiteSpace(p.City))
            {
                string targetCity = p.City.Trim();
                q = q.Where(x => TrComparer.Equals(x.City ?? string.Empty, targetCity));
            }

            if (applyBrandModel)
            {
                if (p.BrandId.HasValue && p.BrandId.Value > 0)
                {
                    int bid = p.BrandId.Value;
                    q = q.Where(x => x.BrandId == bid);
                }

                if (p.VehicleModelId.HasValue && p.VehicleModelId.Value > 0)
                {
                    int mid = p.VehicleModelId.Value;
                    q = q.Where(x => x.VehicleModelId == mid);
                }
            }

            if (applyPrice)
            {
                if (p.MinPrice.HasValue)
                {
                    decimal minP = p.MinPrice.Value;
                    q = q.Where(x => x.Price >= minP);
                }
                if (p.MaxPrice.HasValue)
                {
                    decimal maxP = p.MaxPrice.Value;
                    q = q.Where(x => x.Price <= maxP);
                }
            }

            if (applyModelYear)
            {
                if (p.MinModelYear.HasValue)
                {
                    int minY = p.MinModelYear.Value;
                    q = q.Where(x => x.ModelYear >= minY);
                }
                if (p.MaxModelYear.HasValue)
                {
                    int maxY = p.MaxModelYear.Value;
                    q = q.Where(x => x.ModelYear <= maxY);
                }
            }

            if (applyDate)
            {
                if (p.StartDate.HasValue)
                {
                    DateTime start = p.StartDate.Value.Date;
                    q = q.Where(x => x.ListingDate >= start);
                }
                if (p.EndDate.HasValue)
                {
                    DateTime endInclusive = p.EndDate.Value.Date.AddDays(1).AddTicks(-1);
                    q = q.Where(x => x.ListingDate <= endInclusive);
                }
            }

            return q;
        }

        private string ResolveBrand(ListingPreviewModel l, Dictionary<int, VehicleBrandModel> brandMap)
        {
            VehicleBrandModel b;
            if (l.BrandId > 0 && brandMap.TryGetValue(l.BrandId, out b))
            {
                return b.Name;
            }
            return string.IsNullOrWhiteSpace(l.Brand) ? "Belirtilmemiş" : l.Brand;
        }

        private string ResolveModel(ListingPreviewModel l, Dictionary<int, VehicleModelEntry> modelMap)
        {
            VehicleModelEntry m;
            if (l.VehicleModelId > 0 && modelMap.TryGetValue(l.VehicleModelId, out m))
            {
                return m.Name;
            }
            return string.IsNullOrWhiteSpace(l.Model) ? "Belirtilmemiş" : l.Model;
        }

        private string ResolveSeller(ListingPreviewModel l, Dictionary<int, UserPreviewModel> userMap)
        {
            UserPreviewModel u;
            if (l.OwnerId > 0 && userMap.TryGetValue(l.OwnerId, out u))
            {
                return u.FullName;
            }
            if (_listingStore != null)
            {
                ListingDetailModel d = _listingStore.GetDetailById(l.Id);
                if (d != null && !string.IsNullOrWhiteSpace(d.SellerName))
                {
                    return d.SellerName;
                }
            }
            return "Bilinmeyen Satıcı (#" + l.OwnerId.ToString(TrCulture) + ")";
        }

        // Rapor 01 – İlan Durum Dağılımı
        private void BuildReport01_StatusDistribution(ReportResult r, IReadOnlyList<ListingPreviewModel> listings)
        {
            r.Columns.Add(new ReportColumn("status", "İlan Durumu", ReportColumnFormat.Text, 40F));
            r.Columns.Add(new ReportColumn("count", "İlan Sayısı", ReportColumnFormat.Integer, 30F));
            r.Columns.Add(new ReportColumn("ratio", "Toplam İçindeki Oran", ReportColumnFormat.Percentage, 30F));

            int total = listings.Count;
            if (total == 0) return;

            int active = listings.Count(x => x.Status == ListingStatus.Active);
            int inactive = listings.Count(x => x.Status == ListingStatus.Inactive);
            int sold = listings.Count(x => x.Status == ListingStatus.Sold);

            double pActive = Math.Round((active * 100.0) / total, 1);
            double pInactive = Math.Round((inactive * 100.0) / total, 1);
            double pSold = Math.Round(Math.Max(0.0, 100.0 - pActive - pInactive), 1);

            r.Rows.Add(new object[] { "Aktif", active, pActive });
            r.Rows.Add(new object[] { "Pasif", inactive, pInactive });
            r.Rows.Add(new object[] { "Satıldı", sold, pSold });

            r.Chart.Kind = ReportChartKind.Donut;
            r.Chart.Title = "İlan Durum Dağılımı";
            r.Chart.Points.Add(new ReportChartPoint { Label = "Aktif", Value = active, ValueLabel = string.Format(TrCulture, "{0} (%{1:0.0})", active, pActive) });
            r.Chart.Points.Add(new ReportChartPoint { Label = "Pasif", Value = inactive, ValueLabel = string.Format(TrCulture, "{0} (%{1:0.0})", inactive, pInactive) });
            r.Chart.Points.Add(new ReportChartPoint { Label = "Satıldı", Value = sold, ValueLabel = string.Format(TrCulture, "{0} (%{1:0.0})", sold, pSold) });
            r.AdditionalSummary = string.Format(TrCulture, "Toplam İlan: {0:N0}", total);
        }

        // Rapor 02 – Şehirlere Göre İlan Dağılımı
        private void BuildReport02_ByCity(ReportResult r, IReadOnlyList<ListingPreviewModel> listings, ReportParameters p)
        {
            r.Columns.Add(new ReportColumn("city", "Şehir", ReportColumnFormat.Text, 22F));
            r.Columns.Add(new ReportColumn("total", "Toplam İlan", ReportColumnFormat.Integer, 14F));
            r.Columns.Add(new ReportColumn("visible", "Yayındaki İlan", ReportColumnFormat.Integer, 14F));
            r.Columns.Add(new ReportColumn("avg", "Ortalama Fiyat", ReportColumnFormat.Currency, 18F));
            r.Columns.Add(new ReportColumn("min", "Minimum Fiyat", ReportColumnFormat.Currency, 16F));
            r.Columns.Add(new ReportColumn("max", "Maksimum Fiyat", ReportColumnFormat.Currency, 16F));

            List<ListingPreviewModel> scoped = ApplyListingScopeAndCommonFilters(listings, p, applyCity: true).ToList();
            if (scoped.Count == 0) return;

            var groups = scoped
                .GroupBy(x => string.IsNullOrWhiteSpace(x.City) ? "Belirtilmemiş" : x.City.Trim(), TrComparer)
                .Select(g => new
                {
                    City = g.First().City ?? "Belirtilmemiş",
                    Total = g.Count(),
                    Visible = g.Count(x => _listingStore != null && _listingStore.IsListingVisible(x, _userStore)),
                    Avg = Math.Round(g.Average(x => x.Price), 2, MidpointRounding.AwayFromZero),
                    Min = g.Min(x => x.Price),
                    Max = g.Max(x => x.Price)
                })
                .OrderByDescending(x => x.Total)
                .ThenBy(x => x.City, TrComparer)
                .ToList();

            foreach (var g in groups)
            {
                r.Rows.Add(new object[] { g.City, g.Total, g.Visible, g.Avg, g.Min, g.Max });
            }

            r.Chart.Kind = ReportChartKind.HorizontalBar;
            r.Chart.Title = "Şehirlere Göre İlan Sayısı";
            r.Chart.Subtitle = groups.Count > 10 ? "Grafik ilk 10 şehri gösterir; tüm şehirler tabloda yer alır." : null;
            foreach (var g in groups.Take(10))
            {
                r.Chart.Points.Add(new ReportChartPoint { Label = g.City, Value = g.Total, ValueLabel = string.Format(TrCulture, "{0} ilan", g.Total) });
            }
            r.AdditionalSummary = string.Format(TrCulture, "Toplam {0} şehir, {1:N0} ilan", groups.Count, scoped.Count);
        }

        // Rapor 03 – Yakıt Tipine Göre İlan Dağılımı
        private void BuildReport03_ByFuelType(ReportResult r, IReadOnlyList<ListingPreviewModel> listings, ReportParameters p)
        {
            r.Columns.Add(new ReportColumn("fuel", "Yakıt Tipi", ReportColumnFormat.Text, 24F));
            r.Columns.Add(new ReportColumn("count", "İlan Sayısı", ReportColumnFormat.Integer, 16F));
            r.Columns.Add(new ReportColumn("avgPrice", "Ortalama Fiyat", ReportColumnFormat.Currency, 22F));
            r.Columns.Add(new ReportColumn("avgKm", "Ortalama Kilometre", ReportColumnFormat.Integer, 20F));
            r.Columns.Add(new ReportColumn("ratio", "Toplam İçindeki Oran", ReportColumnFormat.Percentage, 18F));

            List<ListingPreviewModel> scoped = ApplyListingScopeAndCommonFilters(listings, p).ToList();
            if (scoped.Count == 0) return;

            int total = scoped.Count;
            var groups = scoped
                .GroupBy(x => string.IsNullOrWhiteSpace(x.FuelType) ? "Belirtilmemiş" : x.FuelType.Trim(), TrComparer)
                .Select(g => new
                {
                    Fuel = g.First().FuelType ?? "Belirtilmemiş",
                    Count = g.Count(),
                    AvgPrice = Math.Round(g.Average(x => x.Price), 2, MidpointRounding.AwayFromZero),
                    AvgKm = (int)Math.Round(g.Average(x => (double)x.Mileage)),
                    Ratio = Math.Round((g.Count() * 100.0) / total, 1)
                })
                .OrderByDescending(x => x.Count)
                .ThenBy(x => x.Fuel, TrComparer)
                .ToList();

            foreach (var g in groups)
            {
                r.Rows.Add(new object[] { g.Fuel, g.Count, g.AvgPrice, g.AvgKm, g.Ratio });
            }

            r.Chart.Kind = ReportChartKind.VerticalBar;
            r.Chart.Title = "Yakıt Tipine Göre İlan Dağılımı";
            foreach (var g in groups)
            {
                r.Chart.Points.Add(new ReportChartPoint { Label = g.Fuel, Value = g.Count, ValueLabel = g.Count.ToString(TrCulture) });
            }
        }

        // Rapor 04 – Tarih Aralığına Göre İlanlar
        private void BuildReport04_ByDateRange(
            ReportResult r,
            IReadOnlyList<ListingPreviewModel> listings,
            ReportParameters p,
            Dictionary<int, UserPreviewModel> userMap,
            Dictionary<int, VehicleBrandModel> brandMap,
            Dictionary<int, VehicleModelEntry> modelMap)
        {
            r.Columns.Add(new ReportColumn("id", "İlan No", ReportColumnFormat.Integer, 9F));
            r.Columns.Add(new ReportColumn("title", "İlan Başlığı", ReportColumnFormat.Text, 27F));
            r.Columns.Add(new ReportColumn("brand", "Marka", ReportColumnFormat.Text, 12F));
            r.Columns.Add(new ReportColumn("model", "Model", ReportColumnFormat.Text, 11F));
            r.Columns.Add(new ReportColumn("seller", "Satıcı", ReportColumnFormat.Text, 14F));
            r.Columns.Add(new ReportColumn("price", "Fiyat", ReportColumnFormat.Currency, 12F));
            r.Columns.Add(new ReportColumn("status", "İlan Durumu", ReportColumnFormat.Text, 8F));
            r.Columns.Add(new ReportColumn("date", "İlk Yayımlanma Tarihi", ReportColumnFormat.Date, 11F));

            r.DisclaimerNote = "Zaman serisi yalnızca mevcut ilan kayıtlarının ilk yayımlanma tarihlerinden üretilir; silinmiş ilanları içermez.";

            List<ListingPreviewModel> scoped = ApplyListingScopeAndCommonFilters(listings, p, applyBrandModel: true, applyDate: true)
                .OrderByDescending(x => x.ListingDate)
                .ThenByDescending(x => x.Id)
                .ToList();

            if (scoped.Count == 0) return;

            foreach (ListingPreviewModel l in scoped)
            {
                r.Rows.Add(new object[]
                {
                    l.Id,
                    l.Title ?? string.Empty,
                    ResolveBrand(l, brandMap),
                    ResolveModel(l, modelMap),
                    ResolveSeller(l, userMap),
                    l.Price,
                    l.Status.ToTurkishText(),
                    l.ListingDate
                });
            }

            var daily = scoped
                .GroupBy(x => x.ListingDate.Date)
                .OrderBy(g => g.Key)
                .ToList();

            r.Chart.Kind = ReportChartKind.Line;
            r.Chart.Title = "Tarihe Göre Mevcut İlan Sayısı";
            foreach (var d in daily)
            {
                r.Chart.Points.Add(new ReportChartPoint
                {
                    Label = d.Key.ToString("dd.MM", TrCulture),
                    Value = d.Count(),
                    ValueLabel = d.Count().ToString(TrCulture)
                });
            }
        }

        // Rapor 05 – Kullanıcı Başına İlan Sayısı
        private void BuildReport05_PerUser(ReportResult r, IReadOnlyList<UserPreviewModel> users, IReadOnlyList<ListingPreviewModel> listings, ReportParameters p)
        {
            r.Columns.Add(new ReportColumn("id", "Kullanıcı No", ReportColumnFormat.Integer, 9F));
            r.Columns.Add(new ReportColumn("name", "Ad Soyad", ReportColumnFormat.Text, 22F));
            r.Columns.Add(new ReportColumn("role", "Kullanıcı Rolü", ReportColumnFormat.Text, 14F));
            r.Columns.Add(new ReportColumn("status", "Hesap Durumu", ReportColumnFormat.Text, 10F));
            r.Columns.Add(new ReportColumn("total", "Toplam İlan", ReportColumnFormat.Integer, 9F));
            r.Columns.Add(new ReportColumn("active", "Aktif İlan", ReportColumnFormat.Integer, 9F));
            r.Columns.Add(new ReportColumn("inactive", "Pasif İlan", ReportColumnFormat.Integer, 9F));
            r.Columns.Add(new ReportColumn("sold", "Satılmış İlan", ReportColumnFormat.Integer, 9F));
            r.Columns.Add(new ReportColumn("visible", "Yayındaki İlan", ReportColumnFormat.Integer, 9F));

            Dictionary<int, List<ListingPreviewModel>> byOwner = listings
                .GroupBy(x => x.OwnerId)
                .ToDictionary(g => g.Key, g => g.ToList());

            IEnumerable<UserPreviewModel> userQuery = users;
            if (p.UserRole.HasValue)
            {
                UserRole targetRole = p.UserRole.Value;
                userQuery = userQuery.Where(u => u.Role == targetRole);
            }

            int minCount = p.MinListingCount.HasValue ? p.MinListingCount.Value : 0;

            var stats = userQuery.Select(u =>
            {
                List<ListingPreviewModel> ul;
                if (!byOwner.TryGetValue(u.Id, out ul)) ul = new List<ListingPreviewModel>();
                return new
                {
                    User = u,
                    Total = ul.Count,
                    Active = ul.Count(x => x.Status == ListingStatus.Active),
                    Inactive = ul.Count(x => x.Status == ListingStatus.Inactive),
                    Sold = ul.Count(x => x.Status == ListingStatus.Sold),
                    Visible = ul.Count(x => _listingStore != null && _listingStore.IsListingVisible(x, _userStore))
                };
            })
            .Where(x => x.Total >= minCount)
            .OrderByDescending(x => x.Total)
            .ThenBy(x => x.User.FullName, TrComparer)
            .ThenBy(x => x.User.Id)
            .ToList();

            foreach (var s in stats)
            {
                r.Rows.Add(new object[]
                {
                    s.User.Id,
                    s.User.FullName,
                    s.User.Role.ToTurkishText(),
                    s.User.Status.ToTurkishText(),
                    s.Total,
                    s.Active,
                    s.Inactive,
                    s.Sold,
                    s.Visible
                });
            }

            r.Chart.Kind = ReportChartKind.HorizontalBar;
            r.Chart.Title = "Kullanıcı Başına Toplam İlan (İlk 10)";
            foreach (var s in stats.Where(x => x.Total > 0).Take(10))
            {
                r.Chart.Points.Add(new ReportChartPoint { Label = s.User.FullName, Value = s.Total, ValueLabel = string.Format(TrCulture, "{0} ilan", s.Total) });
            }
        }

        // Rapor 06 – En Fazla İlan Yayımlayan Kullanıcılar
        private void BuildReport06_TopPublishers(ReportResult r, IReadOnlyList<UserPreviewModel> users, IReadOnlyList<ListingPreviewModel> listings, ReportParameters p)
        {
            r.Columns.Add(new ReportColumn("rank", "Sıra", ReportColumnFormat.Integer, 8F));
            r.Columns.Add(new ReportColumn("id", "Kullanıcı No", ReportColumnFormat.Integer, 12F));
            r.Columns.Add(new ReportColumn("name", "Ad Soyad", ReportColumnFormat.Text, 32F));
            r.Columns.Add(new ReportColumn("total", "Toplam İlan", ReportColumnFormat.Integer, 16F));
            r.Columns.Add(new ReportColumn("visible", "Yayındaki İlan", ReportColumnFormat.Integer, 16F));
            r.Columns.Add(new ReportColumn("sold", "Satılmış İlan", ReportColumnFormat.Integer, 16F));

            r.DisclaimerNote = "Sıralama yalnızca mevcut aktif/pasif/satılmış ilan kayıtlarına dayanır; silinmiş geçmiş ilanları içermez.";

            Dictionary<int, List<ListingPreviewModel>> byOwner = listings
                .GroupBy(x => x.OwnerId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var ranked = users.Select(u =>
            {
                List<ListingPreviewModel> ul;
                if (!byOwner.TryGetValue(u.Id, out ul)) ul = new List<ListingPreviewModel>();
                return new
                {
                    User = u,
                    Total = ul.Count,
                    Visible = ul.Count(x => _listingStore != null && _listingStore.IsListingVisible(x, _userStore)),
                    Sold = ul.Count(x => x.Status == ListingStatus.Sold)
                };
            })
            .Where(x => x.Total >= 1)
            .OrderByDescending(x => x.Total)
            .ThenByDescending(x => x.Visible)
            .ThenBy(x => x.User.FullName, TrComparer)
            .ThenBy(x => x.User.Id)
            .ToList();

            if (p.ResultLimit.HasValue && p.ResultLimit.Value > 0)
            {
                ranked = ranked.Take(p.ResultLimit.Value).ToList();
            }

            for (int i = 0; i < ranked.Count; i++)
            {
                var item = ranked[i];
                r.Rows.Add(new object[] { i + 1, item.User.Id, item.User.FullName, item.Total, item.Visible, item.Sold });
            }

            r.Chart.Kind = ReportChartKind.HorizontalBar;
            r.Chart.Title = "En Fazla İlan Yayımlayan Kullanıcılar";
            foreach (var item in ranked.Take(10))
            {
                r.Chart.Points.Add(new ReportChartPoint { Label = item.User.FullName, Value = item.Total, ValueLabel = string.Format(TrCulture, "{0} ilan", item.Total) });
            }
        }

        // Rapor 07 – Kullanıcı Rol ve Hesap Durumu Dağılımı
        private void BuildReport07_UserRoleStatus(ReportResult r, IReadOnlyList<UserPreviewModel> users)
        {
            r.Columns.Add(new ReportColumn("role", "Kullanıcı Rolü", ReportColumnFormat.Text, 30F));
            r.Columns.Add(new ReportColumn("status", "Hesap Durumu", ReportColumnFormat.Text, 24F));
            r.Columns.Add(new ReportColumn("count", "Kullanıcı Sayısı", ReportColumnFormat.Integer, 22F));
            r.Columns.Add(new ReportColumn("ratio", "Toplam Kullanıcı İçindeki Oran", ReportColumnFormat.Percentage, 24F));

            int total = users.Count;
            if (total == 0) return;

            var groups = users
                .GroupBy(u => new { u.Role, u.Status })
                .Select(g => new
                {
                    g.Key.Role,
                    g.Key.Status,
                    Count = g.Count(),
                    Ratio = Math.Round((g.Count() * 100.0) / total, 1)
                })
                .OrderBy(x => x.Role)
                .ThenBy(x => x.Status)
                .ToList();

            r.Chart.Kind = ReportChartKind.VerticalBar;
            r.Chart.Title = "Kullanıcı Rol ve Hesap Durumu Dağılımı";
            foreach (var g in groups)
            {
                string roleTxt = g.Role.ToTurkishText();
                string statusTxt = g.Status.ToTurkishText();
                r.Rows.Add(new object[] { roleTxt, statusTxt, g.Count, g.Ratio });
                r.Chart.Points.Add(new ReportChartPoint { Label = roleTxt + " / " + statusTxt, Value = g.Count, ValueLabel = g.Count.ToString(TrCulture) });
            }
            r.AdditionalSummary = string.Format(TrCulture, "Toplam Kullanıcı: {0:N0}", total);
        }

        // Rapor 08 – Markalara Göre İlan Sayısı
        private void BuildReport08_ByBrand(
            ReportResult r,
            IReadOnlyList<ListingPreviewModel> listings,
            IReadOnlyList<VehicleBrandModel> allBrands,
            Dictionary<int, VehicleBrandModel> brandMap,
            ReportParameters p)
        {
            r.Columns.Add(new ReportColumn("id", "Marka No", ReportColumnFormat.Integer, 10F));
            r.Columns.Add(new ReportColumn("brand", "Marka Adı", ReportColumnFormat.Text, 26F));
            r.Columns.Add(new ReportColumn("total", "Toplam İlan", ReportColumnFormat.Integer, 14F));
            r.Columns.Add(new ReportColumn("visible", "Yayındaki İlan", ReportColumnFormat.Integer, 14F));
            r.Columns.Add(new ReportColumn("sold", "Satılmış İlan", ReportColumnFormat.Integer, 14F));
            r.Columns.Add(new ReportColumn("avg", "Ortalama Fiyat", ReportColumnFormat.Currency, 22F));

            List<ListingPreviewModel> scoped = ApplyListingScopeAndCommonFilters(listings, p).ToList();
            Dictionary<int, List<ListingPreviewModel>> byBrand = scoped
                .Where(x => x.BrandId > 0)
                .GroupBy(x => x.BrandId)
                .ToDictionary(g => g.Key, g => g.ToList());

            int minCount = p.MinListingCount.HasValue ? p.MinListingCount.Value : (p.IncludeEmptyBrands ? 0 : 1);

            var rows = allBrands.Select(b =>
            {
                List<ListingPreviewModel> bl;
                if (!byBrand.TryGetValue(b.Id, out bl)) bl = new List<ListingPreviewModel>();
                return new
                {
                    Brand = b,
                    Total = bl.Count,
                    Visible = bl.Count(x => _listingStore != null && _listingStore.IsListingVisible(x, _userStore)),
                    Sold = bl.Count(x => x.Status == ListingStatus.Sold),
                    Avg = bl.Count > 0 ? (decimal?)Math.Round(bl.Average(x => x.Price), 2, MidpointRounding.AwayFromZero) : null
                };
            })
            .Where(x => x.Total >= minCount)
            .OrderByDescending(x => x.Total)
            .ThenBy(x => x.Brand.Name, TrComparer)
            .ToList();

            foreach (var item in rows)
            {
                r.Rows.Add(new object[] { item.Brand.Id, item.Brand.Name, item.Total, item.Visible, item.Sold, item.Avg });
            }

            r.Chart.Kind = ReportChartKind.HorizontalBar;
            r.Chart.Title = "Markalara Göre İlan Sayısı";
            r.Chart.Subtitle = rows.Count > 10 ? "Grafik ilk 10 markayı gösterir." : null;
            foreach (var item in rows.Take(10))
            {
                r.Chart.Points.Add(new ReportChartPoint { Label = item.Brand.Name, Value = item.Total, ValueLabel = string.Format(TrCulture, "{0} ilan", item.Total) });
            }
        }

        // Rapor 09 – Marka ve Modele Göre Ortalama Fiyat
        private void BuildReport09_AvgPriceByBrandModel(
            ReportResult r,
            IReadOnlyList<ListingPreviewModel> listings,
            Dictionary<int, VehicleBrandModel> brandMap,
            Dictionary<int, VehicleModelEntry> modelMap,
            ReportParameters p)
        {
            r.Columns.Add(new ReportColumn("brand", "Marka", ReportColumnFormat.Text, 16F));
            r.Columns.Add(new ReportColumn("model", "Model", ReportColumnFormat.Text, 16F));
            r.Columns.Add(new ReportColumn("count", "İlan Sayısı", ReportColumnFormat.Integer, 10F));
            r.Columns.Add(new ReportColumn("avg", "Ortalama Fiyat", ReportColumnFormat.Currency, 16F));
            r.Columns.Add(new ReportColumn("min", "Minimum Fiyat", ReportColumnFormat.Currency, 14F));
            r.Columns.Add(new ReportColumn("max", "Maksimum Fiyat", ReportColumnFormat.Currency, 14F));
            r.Columns.Add(new ReportColumn("avgKm", "Ortalama Kilometre", ReportColumnFormat.Integer, 14F));

            r.DisclaimerNote = "Bu rapor gerçek otomotiv piyasası değerlemesi değil, Gaziden platformundaki mevcut ilan fiyatlarının analizidir.";

            List<ListingPreviewModel> scoped = ApplyListingScopeAndCommonFilters(listings, p, applyBrandModel: true, applyModelYear: true).ToList();
            if (scoped.Count == 0) return;

            int minCount = p.MinListingCount.HasValue ? p.MinListingCount.Value : 1;

            var groups = scoped
                .GroupBy(x => new { x.BrandId, x.VehicleModelId })
                .Select(g => new
                {
                    Brand = ResolveBrand(g.First(), brandMap),
                    Model = ResolveModel(g.First(), modelMap),
                    Count = g.Count(),
                    Avg = Math.Round(g.Average(x => x.Price), 2, MidpointRounding.AwayFromZero),
                    Min = g.Min(x => x.Price),
                    Max = g.Max(x => x.Price),
                    AvgKm = (int)Math.Round(g.Average(x => (double)x.Mileage))
                })
                .Where(x => x.Count >= minCount)
                .OrderByDescending(x => x.Avg)
                .ThenBy(x => x.Brand, TrComparer)
                .ThenBy(x => x.Model, TrComparer)
                .ToList();

            foreach (var g in groups)
            {
                r.Rows.Add(new object[] { g.Brand, g.Model, g.Count, g.Avg, g.Min, g.Max, g.AvgKm });
            }

            r.Chart.Kind = ReportChartKind.HorizontalBar;
            r.Chart.Title = "Marka / Modele Göre Ortalama Fiyat (İlk 10)";
            foreach (var g in groups.Take(10))
            {
                r.Chart.Points.Add(new ReportChartPoint
                {
                    Label = g.Brand + " " + g.Model,
                    Value = (double)g.Avg,
                    ValueLabel = string.Format(TrCulture, "{0:N0} TL", g.Avg)
                });
            }
        }

        // Rapor 10 – Fiyat Aralığına Göre Taşıtlar
        private void BuildReport10_ByPriceRange(
            ReportResult r,
            IReadOnlyList<ListingPreviewModel> listings,
            Dictionary<int, VehicleBrandModel> brandMap,
            Dictionary<int, VehicleModelEntry> modelMap,
            ReportParameters p)
        {
            r.Columns.Add(new ReportColumn("id", "İlan No", ReportColumnFormat.Integer, 8F));
            r.Columns.Add(new ReportColumn("title", "İlan Başlığı", ReportColumnFormat.Text, 24F));
            r.Columns.Add(new ReportColumn("brand", "Marka", ReportColumnFormat.Text, 11F));
            r.Columns.Add(new ReportColumn("model", "Model", ReportColumnFormat.Text, 10F));
            r.Columns.Add(new ReportColumn("year", "Model Yılı", ReportColumnFormat.Integer, 9F));
            r.Columns.Add(new ReportColumn("km", "Kilometre", ReportColumnFormat.Integer, 10F));
            r.Columns.Add(new ReportColumn("city", "Şehir", ReportColumnFormat.Text, 9F));
            r.Columns.Add(new ReportColumn("price", "Fiyat", ReportColumnFormat.Currency, 11F));
            r.Columns.Add(new ReportColumn("status", "İlan Durumu", ReportColumnFormat.Text, 8F));

            List<ListingPreviewModel> scoped = ApplyListingScopeAndCommonFilters(listings, p, applyCity: true, applyBrandModel: true, applyPrice: true)
                .OrderBy(x => x.Price)
                .ThenByDescending(x => x.ListingDate)
                .ToList();

            foreach (ListingPreviewModel l in scoped)
            {
                r.Rows.Add(new object[]
                {
                    l.Id,
                    l.Title ?? string.Empty,
                    ResolveBrand(l, brandMap),
                    ResolveModel(l, modelMap),
                    l.ModelYear,
                    l.Mileage,
                    l.City ?? string.Empty,
                    l.Price,
                    l.Status.ToTurkishText()
                });
            }

            if (scoped.Count > 0)
            {
                r.AdditionalSummary = string.Format(
                    TrCulture,
                    "Ortalama: {0:N0} TL • En Düşük: {1:N0} TL • En Yüksek: {2:N0} TL",
                    scoped.Average(x => x.Price),
                    scoped.Min(x => x.Price),
                    scoped.Max(x => x.Price));
            }
        }

        // Rapor 11 – Ortalama Fiyatın Üzerindeki İlanlar
        private void BuildReport11_AboveAveragePrice(
            ReportResult r,
            IReadOnlyList<ListingPreviewModel> listings,
            Dictionary<int, VehicleBrandModel> brandMap,
            Dictionary<int, VehicleModelEntry> modelMap,
            ReportParameters p)
        {
            r.Columns.Add(new ReportColumn("id", "İlan No", ReportColumnFormat.Integer, 8F));
            r.Columns.Add(new ReportColumn("brand", "Marka", ReportColumnFormat.Text, 11F));
            r.Columns.Add(new ReportColumn("model", "Model", ReportColumnFormat.Text, 10F));
            r.Columns.Add(new ReportColumn("title", "İlan Başlığı", ReportColumnFormat.Text, 23F));
            r.Columns.Add(new ReportColumn("price", "İlan Fiyatı", ReportColumnFormat.Currency, 12F));
            r.Columns.Add(new ReportColumn("refAvg", "Referans Ortalama Fiyat", ReportColumnFormat.Currency, 13F));
            r.Columns.Add(new ReportColumn("diff", "Ortalama Üzerindeki Fark", ReportColumnFormat.Currency, 13F));
            r.Columns.Add(new ReportColumn("pct", "Ortalama Üzerindeki Yüzde", ReportColumnFormat.Percentage, 10F));

            r.DisclaimerNote = "Bu rapor araçların piyasa değerinden pahalı olduğunu kanıtlamaz; yalnızca seçilen kapsamın ortalama fiyatına göre karşılaştırma sunar.";

            List<ListingPreviewModel> scoped = ApplyListingScopeAndCommonFilters(listings, p, applyCity: true, applyBrandModel: true).ToList();
            if (scoped.Count == 0) return;

            decimal avgPrice = Math.Round(scoped.Average(x => x.Price), 2, MidpointRounding.AwayFromZero);
            if (avgPrice <= 0m) return;

            List<ListingPreviewModel> above = scoped
                .Where(x => x.Price > avgPrice)
                .OrderByDescending(x => x.Price)
                .ToList();

            foreach (ListingPreviewModel l in above)
            {
                decimal diff = l.Price - avgPrice;
                double pct = Math.Round((double)(diff / avgPrice) * 100.0, 1);
                r.Rows.Add(new object[]
                {
                    l.Id,
                    ResolveBrand(l, brandMap),
                    ResolveModel(l, modelMap),
                    l.Title ?? string.Empty,
                    l.Price,
                    avgPrice,
                    diff,
                    pct
                });
            }

            r.AdditionalSummary = string.Format(TrCulture, "Referans Ortalama Fiyat: {0:N0} TL • Ortalama Üstü İlan: {1}", avgPrice, above.Count);
        }

        // Rapor 12 – Model Yılına Göre Fiyat Analizi
        private void BuildReport12_PriceByModelYear(ReportResult r, IReadOnlyList<ListingPreviewModel> listings, ReportParameters p)
        {
            r.Columns.Add(new ReportColumn("year", "Model Yılı", ReportColumnFormat.Integer, 14F));
            r.Columns.Add(new ReportColumn("count", "İlan Sayısı", ReportColumnFormat.Integer, 14F));
            r.Columns.Add(new ReportColumn("avg", "Ortalama Fiyat", ReportColumnFormat.Currency, 20F));
            r.Columns.Add(new ReportColumn("min", "Minimum Fiyat", ReportColumnFormat.Currency, 18F));
            r.Columns.Add(new ReportColumn("max", "Maksimum Fiyat", ReportColumnFormat.Currency, 18F));
            r.Columns.Add(new ReportColumn("avgKm", "Ortalama Kilometre", ReportColumnFormat.Integer, 16F));

            r.DisclaimerNote = "Bu grafik aynı araçların zaman içindeki fiyat değişimini değil, farklı model yıllarındaki mevcut ilanların fiyat karşılaştırmasını gösterir.";

            List<ListingPreviewModel> scoped = ApplyListingScopeAndCommonFilters(listings, p, applyBrandModel: true, applyModelYear: true).ToList();
            if (scoped.Count == 0) return;

            var groups = scoped
                .GroupBy(x => x.ModelYear)
                .Select(g => new
                {
                    Year = g.Key,
                    Count = g.Count(),
                    Avg = Math.Round(g.Average(x => x.Price), 2, MidpointRounding.AwayFromZero),
                    Min = g.Min(x => x.Price),
                    Max = g.Max(x => x.Price),
                    AvgKm = (int)Math.Round(g.Average(x => (double)x.Mileage))
                })
                .OrderBy(x => x.Year)
                .ToList();

            r.Chart.Kind = ReportChartKind.Line;
            r.Chart.Title = "Model Yılına Göre Ortalama İlan Fiyatı";
            foreach (var g in groups)
            {
                r.Rows.Add(new object[] { g.Year, g.Count, g.Avg, g.Min, g.Max, g.AvgKm });
                r.Chart.Points.Add(new ReportChartPoint
                {
                    Label = g.Year.ToString(TrCulture),
                    Value = (double)g.Avg,
                    ValueLabel = string.Format(TrCulture, "{0:N0} TL", g.Avg)
                });
            }
        }

        // Rapor 13 – En Çok Favoriye Alınan İlanlar
        private void BuildReport13_MostFavorited(
            ReportResult r,
            IReadOnlyList<ListingPreviewModel> listings,
            Dictionary<int, VehicleBrandModel> brandMap,
            Dictionary<int, VehicleModelEntry> modelMap,
            ReportParameters p)
        {
            r.Columns.Add(new ReportColumn("rank", "Sıra", ReportColumnFormat.Integer, 7F));
            r.Columns.Add(new ReportColumn("id", "İlan No", ReportColumnFormat.Integer, 9F));
            r.Columns.Add(new ReportColumn("title", "İlan Başlığı", ReportColumnFormat.Text, 28F));
            r.Columns.Add(new ReportColumn("brand", "Marka", ReportColumnFormat.Text, 12F));
            r.Columns.Add(new ReportColumn("model", "Model", ReportColumnFormat.Text, 11F));
            r.Columns.Add(new ReportColumn("price", "Fiyat", ReportColumnFormat.Currency, 13F));
            r.Columns.Add(new ReportColumn("favs", "Favori Sayısı", ReportColumnFormat.Integer, 10F));
            r.Columns.Add(new ReportColumn("status", "İlan Durumu", ReportColumnFormat.Text, 10F));

            if (_favoriteStore == null) return;

            List<ListingPreviewModel> scoped = ApplyListingScopeAndCommonFilters(listings, p).ToList();
            var ranked = scoped
                .Select(l => new
                {
                    Listing = l,
                    FavCount = _favoriteStore.GetFavoriteCountByListingId(l.Id)
                })
                .Where(x => x.FavCount > 0)
                .OrderByDescending(x => x.FavCount)
                .ThenByDescending(x => x.Listing.ListingDate)
                .ThenBy(x => x.Listing.Id)
                .ToList();

            if (p.ResultLimit.HasValue && p.ResultLimit.Value > 0)
            {
                ranked = ranked.Take(p.ResultLimit.Value).ToList();
            }

            r.Chart.Kind = ReportChartKind.HorizontalBar;
            r.Chart.Title = "En Çok Favoriye Alınan İlanlar (İlk 10)";
            for (int i = 0; i < ranked.Count; i++)
            {
                var item = ranked[i];
                string brand = ResolveBrand(item.Listing, brandMap);
                string model = ResolveModel(item.Listing, modelMap);
                r.Rows.Add(new object[]
                {
                    i + 1,
                    item.Listing.Id,
                    item.Listing.Title ?? string.Empty,
                    brand,
                    model,
                    item.Listing.Price,
                    item.FavCount,
                    item.Listing.Status.ToTurkishText()
                });

                if (i < 10)
                {
                    r.Chart.Points.Add(new ReportChartPoint
                    {
                        Label = string.Format(TrCulture, "#{0} {1} {2}", item.Listing.Id, brand, model),
                        Value = item.FavCount,
                        ValueLabel = string.Format(TrCulture, "{0} favori", item.FavCount)
                    });
                }
            }
        }

        // Rapor 14 – Yönetici Kısıtlamalı İlanlar
        private void BuildReport14_RestrictedListings(
            ReportResult r,
            IReadOnlyList<ListingPreviewModel> listings,
            Dictionary<int, UserPreviewModel> userMap,
            ReportParameters p)
        {
            r.Columns.Add(new ReportColumn("id", "İlan No", ReportColumnFormat.Integer, 8F));
            r.Columns.Add(new ReportColumn("title", "İlan Başlığı", ReportColumnFormat.Text, 22F));
            r.Columns.Add(new ReportColumn("seller", "Satıcı", ReportColumnFormat.Text, 13F));
            r.Columns.Add(new ReportColumn("status", "İlan Durumu", ReportColumnFormat.Text, 9F));
            r.Columns.Add(new ReportColumn("reason", "Moderasyon Nedeni", ReportColumnFormat.Text, 15F));
            r.Columns.Add(new ReportColumn("note", "Moderasyon Açıklaması", ReportColumnFormat.Text, 15F));
            r.Columns.Add(new ReportColumn("modAt", "İşlem Tarihi", ReportColumnFormat.DateTime, 10F));
            r.Columns.Add(new ReportColumn("admin", "İşlem Yapan Yönetici", ReportColumnFormat.Text, 12F));

            IEnumerable<ListingPreviewModel> restricted = listings.Where(x => x.IsRestricted);

            if (p.StartDate.HasValue)
            {
                DateTime start = p.StartDate.Value.Date;
                restricted = restricted.Where(x => x.ModeratedAt.HasValue && x.ModeratedAt.Value >= start);
            }
            if (p.EndDate.HasValue)
            {
                DateTime endInc = p.EndDate.Value.Date.AddDays(1).AddTicks(-1);
                restricted = restricted.Where(x => x.ModeratedAt.HasValue && x.ModeratedAt.Value <= endInc);
            }
            if (!string.IsNullOrWhiteSpace(p.ModerationReason))
            {
                string reason = p.ModerationReason.Trim();
                restricted = restricted.Where(x => TrComparer.Equals(x.ModerationReason ?? string.Empty, reason));
            }

            foreach (ListingPreviewModel l in restricted.OrderByDescending(x => x.ModeratedAt).ThenByDescending(x => x.Id))
            {
                string adminName = "Bilinmiyor";
                if (l.ModeratedByUserId.HasValue)
                {
                    UserPreviewModel admin;
                    if (userMap.TryGetValue(l.ModeratedByUserId.Value, out admin))
                    {
                        adminName = admin.FullName;
                    }
                    else
                    {
                        adminName = "Kayıt Bulunamadı (#" + l.ModeratedByUserId.Value.ToString(TrCulture) + ")";
                    }
                }

                r.Rows.Add(new object[]
                {
                    l.Id,
                    l.Title ?? string.Empty,
                    ResolveSeller(l, userMap),
                    l.Status.ToTurkishText(),
                    l.ModerationReason ?? "Belirtilmemiş",
                    l.ModerationNote ?? "-",
                    l.ModeratedAt,
                    adminName
                });
            }
        }

        // Rapor 15 – Satılmış İlan Oranları
        private void BuildReport15_SoldRatesByBrand(ReportResult r, IReadOnlyList<ListingPreviewModel> listings, Dictionary<int, VehicleBrandModel> brandMap)
        {
            r.Columns.Add(new ReportColumn("brand", "Marka", ReportColumnFormat.Text, 24F));
            r.Columns.Add(new ReportColumn("total", "Toplam İlan", ReportColumnFormat.Integer, 14F));
            r.Columns.Add(new ReportColumn("sold", "Satılmış İlan", ReportColumnFormat.Integer, 14F));
            r.Columns.Add(new ReportColumn("rate", "Satılmış İlan Oranı", ReportColumnFormat.Percentage, 18F));
            r.Columns.Add(new ReportColumn("active", "Aktif İlan", ReportColumnFormat.Integer, 15F));
            r.Columns.Add(new ReportColumn("inactive", "Pasif İlan", ReportColumnFormat.Integer, 15F));

            r.DisclaimerNote = "Bu metrik gerçek finansal satış dönüşüm oranı değildir; yalnızca mevcut ilanların 'Satıldı' durumuna göre hesaplanır.";

            if (listings.Count == 0) return;

            var groups = listings
                .GroupBy(x => x.BrandId)
                .Select(g =>
                {
                    int tot = g.Count();
                    int sld = g.Count(x => x.Status == ListingStatus.Sold);
                    int act = g.Count(x => x.Status == ListingStatus.Active);
                    int ina = g.Count(x => x.Status == ListingStatus.Inactive);
                    double rate = tot > 0 ? Math.Round((sld * 100.0) / tot, 1) : 0.0;
                    return new
                    {
                        Brand = ResolveBrand(g.First(), brandMap),
                        Total = tot,
                        Sold = sld,
                        Rate = rate,
                        Active = act,
                        Inactive = ina
                    };
                })
                .OrderByDescending(x => x.Rate)
                .ThenByDescending(x => x.Sold)
                .ThenBy(x => x.Brand, TrComparer)
                .ToList();

            r.Chart.Kind = ReportChartKind.HorizontalBar;
            r.Chart.Title = "Marka Bazlı Satılmış İlan Oranı (%)";
            foreach (var g in groups)
            {
                r.Rows.Add(new object[] { g.Brand, g.Total, g.Sold, g.Rate, g.Active, g.Inactive });
                r.Chart.Points.Add(new ReportChartPoint
                {
                    Label = g.Brand,
                    Value = g.Rate,
                    ValueLabel = string.Format(TrCulture, "%{0:0.0} ({1}/{2})", g.Rate, g.Sold, g.Total)
                });
            }
        }

        private static string BuildFiltersSummary(
            ReportDefinition def,
            ReportParameters p,
            Dictionary<int, VehicleBrandModel> brandMap,
            Dictionary<int, VehicleModelEntry> modelMap)
        {
            List<string> parts = new List<string>();
            if (def.SupportsListingScope) parts.Add("Kapsam: " + p.ListingScope.ToTurkishText());
            if (def.SupportsDateRange && p.StartDate.HasValue) parts.Add("Başlangıç: " + p.StartDate.Value.ToString("dd.MM.yyyy", TrCulture));
            if (def.SupportsDateRange && p.EndDate.HasValue) parts.Add("Bitiş: " + p.EndDate.Value.ToString("dd.MM.yyyy", TrCulture));
            if (def.SupportsBrandModel && p.BrandId.HasValue && brandMap.ContainsKey(p.BrandId.Value)) parts.Add("Marka: " + brandMap[p.BrandId.Value].Name);
            if (def.SupportsBrandModel && p.VehicleModelId.HasValue && modelMap.ContainsKey(p.VehicleModelId.Value)) parts.Add("Model: " + modelMap[p.VehicleModelId.Value].Name);
            if (def.SupportsCity && !string.IsNullOrWhiteSpace(p.City)) parts.Add("Şehir: " + p.City);
            if (def.SupportsPriceRange && p.MinPrice.HasValue) parts.Add(string.Format(TrCulture, "Min. Fiyat: {0:N0} TL", p.MinPrice.Value));
            if (def.SupportsPriceRange && p.MaxPrice.HasValue) parts.Add(string.Format(TrCulture, "Maks. Fiyat: {0:N0} TL", p.MaxPrice.Value));
            if (def.SupportsModelYearRange && p.MinModelYear.HasValue) parts.Add("Min. Yıl: " + p.MinModelYear.Value);
            if (def.SupportsModelYearRange && p.MaxModelYear.HasValue) parts.Add("Maks. Yıl: " + p.MaxModelYear.Value);
            if (def.SupportsMinListingCount && p.MinListingCount.HasValue && p.MinListingCount.Value > 0) parts.Add("Min. İlan: " + p.MinListingCount.Value);
            if (def.SupportsResultLimit && p.ResultLimit.HasValue && p.ResultLimit.Value > 0) parts.Add("Limit: İlk " + p.ResultLimit.Value);

            return parts.Count > 0 ? string.Join(" • ", parts) : "Filtre uygulanmadı";
        }

        private static IReadOnlyList<ReportDefinition> BuildDefinitions()
        {
            return new List<ReportDefinition>
            {
                new ReportDefinition { Type = ReportType.ListingStatusDistribution, Category = ReportCategory.Listings, CodeSlug = "ilan_durum_dagilimi", Title = "İlan Durum Dağılımı", Description = "Platformdaki ilanların Aktif, Pasif ve Satıldı yaşam döngüsü dağılımını gösterir.", SqlConcepts = "COUNT, GROUP BY, Yüzde Hesaplama", DefaultScope = ReportListingScope.All },
                new ReportDefinition { Type = ReportType.ListingsByCity, Category = ReportCategory.Listings, CodeSlug = "sehirlere_gore_ilanlar", Title = "Şehirlere Göre İlan Dağılımı", Description = "İlanları şehir bazında gruplayarak adet, yayındaki ilan ve fiyat istatistiklerini hesaplar.", SqlConcepts = "GROUP BY, COUNT, AVG, MIN, MAX, ORDER BY", DefaultScope = ReportListingScope.All, SupportsCity = true, SupportsListingScope = true },
                new ReportDefinition { Type = ReportType.ListingsByFuelType, Category = ReportCategory.Listings, CodeSlug = "yakit_tipine_gore_ilanlar", Title = "Yakıt Tipine Göre İlan Dağılımı", Description = "Yakıt türlerine göre ilan sayısı, ortalama fiyat, ortalama kilometre ve oranları hesaplar.", SqlConcepts = "GROUP BY, COUNT, AVG, Aggregate Functions", DefaultScope = ReportListingScope.All, SupportsListingScope = true },
                new ReportDefinition { Type = ReportType.ListingsByDateRange, Category = ReportCategory.Listings, CodeSlug = "tarih_araligina_gore_ilanlar", Title = "Tarih Aralığına Göre İlanlar", Description = "İlk yayımlanma tarihine göre seçilen aralıktaki mevcut ilanları ve günlük dağılımını listeler.", SqlConcepts = "WHERE, JOIN, Tarih Aralığı, ORDER BY, DATE_TRUNC", DefaultScope = ReportListingScope.All, SupportsDateRange = true, SupportsBrandModel = true, SupportsListingScope = true },

                new ReportDefinition { Type = ReportType.ListingsPerUser, Category = ReportCategory.Users, CodeSlug = "kullanici_basina_ilan_sayisi", Title = "Kullanıcı Başına İlan Sayısı", Description = "İlanı olmayanlar dahil tüm kullanıcıların durum bazlı ilan adetlerini hesaplar.", SqlConcepts = "LEFT JOIN, GROUP BY, COUNT, HAVING", DefaultScope = ReportListingScope.All, SupportsMinListingCount = true },
                new ReportDefinition { Type = ReportType.TopListingPublishers, Category = ReportCategory.Users, CodeSlug = "en_fazla_ilan_yayimlayanlar", Title = "En Fazla İlan Yayımlayan Kullanıcılar", Description = "Mevcut ilan sayısına göre en aktif kullanıcıları azalan sırada listeler.", SqlConcepts = "JOIN, GROUP BY, ORDER BY, LIMIT, COUNT", DefaultScope = ReportListingScope.All, SupportsResultLimit = true },
                new ReportDefinition { Type = ReportType.UserRoleAndStatusDistribution, Category = ReportCategory.Users, CodeSlug = "kullanici_rol_durum_dagilimi", Title = "Kullanıcı Rol ve Hesap Durumu Dağılımı", Description = "Kullanıcıları Admin/User rolü ve Aktif/Pasif hesap durumuna göre analiz eder.", SqlConcepts = "Çok Alanlı GROUP BY, COUNT, Koşullu Aggregate", DefaultScope = ReportListingScope.All },

                new ReportDefinition { Type = ReportType.ListingsByBrand, Category = ReportCategory.VehiclesAndPricing, CodeSlug = "markalara_gore_ilan_sayisi", Title = "Markalara Göre İlan Sayısı", Description = "İlanları merkezi katalog marka kimlikleri üzerinden gruplayarak adet ve ortalama fiyatları sunar.", SqlConcepts = "JOIN, LEFT JOIN, GROUP BY, HAVING, COUNT, AVG", DefaultScope = ReportListingScope.All, SupportsMinListingCount = true, SupportsListingScope = true },
                new ReportDefinition { Type = ReportType.AveragePriceByBrandAndModel, Category = ReportCategory.VehiclesAndPricing, CodeSlug = "marka_model_ortalama_fiyat", Title = "Marka ve Modele Göre Ortalama Fiyat", Description = "Marka ve model bazında ilan sayısı, ortalama/min/maks fiyat ve ortalama kilometreyi hesaplar.", SqlConcepts = "Çok Tablolu JOIN, Çok Alanlı GROUP BY, AVG, MIN, MAX, HAVING", DefaultScope = ReportListingScope.VisibleOnly, SupportsBrandModel = true, SupportsMinListingCount = true, SupportsModelYearRange = true, SupportsListingScope = true },
                new ReportDefinition { Type = ReportType.VehiclesByPriceRange, Category = ReportCategory.VehiclesAndPricing, CodeSlug = "fiyat_araligina_gore_tasitlar", Title = "Fiyat Aralığına Göre Taşıtlar", Description = "Belirlenen minimum ve maksimum fiyat aralığındaki ilanları fiyat artan sırada listeler.", SqlConcepts = "WHERE, BETWEEN, JOIN, ORDER BY, Parametrik Sorgu", DefaultScope = ReportListingScope.VisibleOnly, SupportsPriceRange = true, SupportsBrandModel = true, SupportsCity = true, SupportsListingScope = true },
                new ReportDefinition { Type = ReportType.AboveAveragePriceListings, Category = ReportCategory.VehiclesAndPricing, CodeSlug = "ortalama_fiyat_uzeri_ilanlar", Title = "Ortalama Fiyatın Üzerindeki İlanlar", Description = "Seçili kapsamdaki ortalama fiyatın üzerinde yer alan ilanları fark ve yüzdeyle listeler.", SqlConcepts = "Scalar Subquery, AVG, WHERE, Hesaplanan Sütunlar", DefaultScope = ReportListingScope.VisibleOnly, SupportsBrandModel = true, SupportsCity = true, SupportsListingScope = true },
                new ReportDefinition { Type = ReportType.PriceAnalysisByModelYear, Category = ReportCategory.VehiclesAndPricing, CodeSlug = "model_yilina_gore_fiyat_analizi", Title = "Model Yılına Göre Fiyat Analizi", Description = "Farklı model yıllarındaki mevcut ilanların ortalama, en düşük ve en yüksek fiyatlarını karşılaştırır.", SqlConcepts = "GROUP BY, AVG, MIN, MAX, COUNT, ORDER BY", DefaultScope = ReportListingScope.VisibleOnly, SupportsModelYearRange = true, SupportsBrandModel = true, SupportsListingScope = true },

                new ReportDefinition { Type = ReportType.MostFavoritedListings, Category = ReportCategory.FavoritesAndModeration, CodeSlug = "en_cok_favoriye_alinan_ilanlar", Title = "En Çok Favoriye Alınan İlanlar", Description = "Merkezi kullanıcı-ilan favori ilişkilerine göre en popüler ilanları sıralar.", SqlConcepts = "Çoktan Çoğa İlişki, JOIN, GROUP BY, COUNT, ORDER BY, LIMIT", DefaultScope = ReportListingScope.All, SupportsResultLimit = true, SupportsListingScope = true },
                new ReportDefinition { Type = ReportType.AdminRestrictedListings, Category = ReportCategory.FavoritesAndModeration, CodeSlug = "yonetici_kisitlamali_ilanlar", Title = "Yönetici Kısıtlamalı İlanlar", Description = "Mevcut yönetici moderasyon kısıtlaması altındaki ilanları neden ve yönetici bilgisiyle listeler.", SqlConcepts = "JOIN, LEFT JOIN, WHERE, Tarih Filtreleri", DefaultScope = ReportListingScope.RestrictedOnly, SupportsDateRange = true },
                new ReportDefinition { Type = ReportType.SoldListingRatesByBrand, Category = ReportCategory.FavoritesAndModeration, CodeSlug = "satilmis_ilan_oranlari", Title = "Satılmış İlan Oranları", Description = "Marka bazında mevcut kayıtların Satıldı durumundaki oranlarını ve durum kırılımını hesaplar.", SqlConcepts = "GROUP BY, COUNT, CASE WHEN / FILTER, Yüzde Hesaplama", DefaultScope = ReportListingScope.All }
            }.AsReadOnly();
        }
    }
}
