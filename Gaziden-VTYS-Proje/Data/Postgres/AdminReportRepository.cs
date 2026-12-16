using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.Models.Reports;
using Npgsql;
using NpgsqlTypes;

namespace Gaziden_VTYS_Proje.Data.Postgres
{
    /// <summary>
    /// 08_report_queries.sql içindeki 15 salt okunur PostgreSQL rapor fonksiyonunu ve
    /// üst özet/filtre sorgularını parametreli Npgsql çağrılarıyla yürüten veri erişim katmanı.
    /// Her sorguda aynı transaction içinde fn_assert_active_admin yetki doğrulaması yapılır.
    /// </summary>
    public sealed class AdminReportRepository
    {
        public const string PostgresDataSourceName = "PostgreSQL (gaziden_db)";
        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        private readonly DbConnectionFactory _connectionFactory;

        public AdminReportRepository(DbConnectionFactory connectionFactory)
        {
            if (connectionFactory == null)
            {
                throw new ArgumentNullException("connectionFactory");
            }

            _connectionFactory = connectionFactory;
        }

        public async Task<ReportOverviewStats> GetOverviewStatsAsync(
            int adminUserId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (adminUserId <= 0) throw new ArgumentOutOfRangeException("adminUserId");

            const string sql = @"
                SELECT
                    (SELECT COUNT(*)::BIGINT FROM public.listings) AS total_listings,
                    (SELECT COUNT(*)::BIGINT FROM public.vw_visible_listings) AS visible_listings,
                    (SELECT ROUND(AVG(price), 2)::NUMERIC(12, 2) FROM public.vw_visible_listings) AS avg_visible_price,
                    (SELECT COUNT(*)::BIGINT FROM public.favorites) AS total_favorites;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.RepeatableRead))
            {
                try
                {
                    await AssertActiveAdminAsync(conn, tx, adminUserId, cancellationToken).ConfigureAwait(false);

                    ReportOverviewStats stats = new ReportOverviewStats();
                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
                    using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                    {
                        if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                        {
                            stats.TotalListings = Convert.ToInt32(reader.GetInt64(0));
                            stats.VisibleListings = Convert.ToInt32(reader.GetInt64(1));
                            stats.AverageVisiblePrice = reader.IsDBNull(2) ? (decimal?)null : reader.GetDecimal(2);
                            stats.TotalFavorites = Convert.ToInt32(reader.GetInt64(3));
                        }
                    }

                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    return stats;
                }
                catch
                {
                    await SafeRollbackAsync(tx).ConfigureAwait(false);
                    throw;
                }
            }
        }

        public async Task<Tuple<List<VehicleBrandModel>, List<CityModel>>> GetFilterOptionsAsync(
            int adminUserId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (adminUserId <= 0) throw new ArgumentOutOfRangeException("adminUserId");

            const string brandsSql = @"
                SELECT b.brand_id, b.name, b.is_active, b.created_at, b.updated_at
                FROM public.brands b
                ORDER BY b.name ASC, b.brand_id ASC;";

            const string citiesSql = @"
                SELECT c.city_id, c.name, c.plate_code
                FROM public.cities c
                ORDER BY c.name ASC, c.city_id ASC;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.RepeatableRead))
            {
                try
                {
                    await AssertActiveAdminAsync(conn, tx, adminUserId, cancellationToken).ConfigureAwait(false);

                    List<VehicleBrandModel> brands = new List<VehicleBrandModel>();
                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, brandsSql, tx))
                    using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                    {
                        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                        {
                            DateTimeOffset createdAt = reader.GetFieldValue<DateTimeOffset>(3);
                            DateTimeOffset? updatedAt = reader.IsDBNull(4) ? (DateTimeOffset?)null : reader.GetFieldValue<DateTimeOffset>(4);
                            brands.Add(new VehicleBrandModel
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                IsActive = reader.GetBoolean(2),
                                CreatedAt = createdAt.UtcDateTime,
                                UpdatedAt = updatedAt.HasValue ? updatedAt.Value.UtcDateTime : (DateTime?)null
                            });
                        }
                    }

                    List<CityModel> cities = new List<CityModel>();
                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, citiesSql, tx))
                    using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                    {
                        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                        {
                            cities.Add(new CityModel
                            {
                                CityId = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                PlateCode = reader.GetString(2).Trim()
                            });
                        }
                    }

                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    return Tuple.Create(brands, cities);
                }
                catch
                {
                    await SafeRollbackAsync(tx).ConfigureAwait(false);
                    throw;
                }
            }
        }

        public async Task<List<VehicleModelEntry>> GetModelsByBrandAsync(
            int adminUserId,
            int brandId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (adminUserId <= 0) throw new ArgumentOutOfRangeException("adminUserId");
            List<VehicleModelEntry> models = new List<VehicleModelEntry>();
            if (brandId <= 0) return models;

            const string sql = @"
                SELECT vm.model_id, vm.brand_id, vm.name, vm.is_active, vm.created_at, vm.updated_at
                FROM public.vehicle_models vm
                WHERE vm.brand_id = @brand_id
                ORDER BY vm.name ASC, vm.model_id ASC;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    await AssertActiveAdminAsync(conn, tx, adminUserId, cancellationToken).ConfigureAwait(false);

                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
                    {
                        cmd.Parameters.Add("@brand_id", NpgsqlDbType.Integer).Value = brandId;
                        using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                            {
                                DateTimeOffset createdAt = reader.GetFieldValue<DateTimeOffset>(4);
                                DateTimeOffset? updatedAt = reader.IsDBNull(5) ? (DateTimeOffset?)null : reader.GetFieldValue<DateTimeOffset>(5);
                                models.Add(new VehicleModelEntry
                                {
                                    Id = reader.GetInt32(0),
                                    BrandId = reader.GetInt32(1),
                                    Name = reader.GetString(2),
                                    IsActive = reader.GetBoolean(3),
                                    CreatedAt = createdAt.UtcDateTime,
                                    UpdatedAt = updatedAt.HasValue ? updatedAt.Value.UtcDateTime : (DateTime?)null
                                });
                            }
                        }
                    }

                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    return models;
                }
                catch
                {
                    await SafeRollbackAsync(tx).ConfigureAwait(false);
                    throw;
                }
            }
        }

        public async Task<ReportResult> ExecuteReportAsync(
            int adminUserId,
            ReportDefinition def,
            ReportParameters parameters,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (adminUserId <= 0) throw new ArgumentOutOfRangeException("adminUserId");
            if (def == null) throw new ArgumentNullException("def");
            if (parameters == null) throw new ArgumentNullException("parameters");

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.RepeatableRead))
            {
                try
                {
                    await AssertActiveAdminAsync(conn, tx, adminUserId, cancellationToken).ConfigureAwait(false);

                    string brandName = parameters.BrandId.HasValue && parameters.BrandId.Value > 0
                        ? await ResolveScalarNameAsync(conn, tx, "SELECT name FROM public.brands WHERE brand_id = @id;", parameters.BrandId.Value, cancellationToken).ConfigureAwait(false)
                        : null;
                    string modelName = parameters.VehicleModelId.HasValue && parameters.VehicleModelId.Value > 0
                        ? await ResolveScalarNameAsync(conn, tx, "SELECT name FROM public.vehicle_models WHERE model_id = @id;", parameters.VehicleModelId.Value, cancellationToken).ConfigureAwait(false)
                        : null;

                    ReportResult result = new ReportResult
                    {
                        ReportType = def.Type,
                        CodeSlug = def.CodeSlug,
                        Title = def.Title,
                        Description = def.Description,
                        ScopeDescription = def.SupportsListingScope ? parameters.ListingScope.ToTurkishText() : "Platform Geneli",
                        AppliedFiltersSummary = BuildFiltersSummary(def, parameters, brandName, modelName),
                        DataSource = PostgresDataSourceName,
                        GeneratedAt = DateTime.Now
                    };

                    switch (def.Type)
                    {
                        case ReportType.ListingStatusDistribution:
                            await RunR01_StatusDistributionAsync(conn, tx, result, cancellationToken).ConfigureAwait(false);
                            break;
                        case ReportType.ListingsByCity:
                            await RunR02_ByCityAsync(conn, tx, result, parameters, cancellationToken).ConfigureAwait(false);
                            break;
                        case ReportType.ListingsByFuelType:
                            await RunR03_ByFuelTypeAsync(conn, tx, result, parameters, cancellationToken).ConfigureAwait(false);
                            break;
                        case ReportType.ListingsByDateRange:
                            await RunR04_ByDateRangeAsync(conn, tx, result, parameters, cancellationToken).ConfigureAwait(false);
                            break;
                        case ReportType.ListingsPerUser:
                            await RunR05_PerUserAsync(conn, tx, result, parameters, cancellationToken).ConfigureAwait(false);
                            break;
                        case ReportType.TopListingPublishers:
                            await RunR06_TopPublishersAsync(conn, tx, result, parameters, cancellationToken).ConfigureAwait(false);
                            break;
                        case ReportType.UserRoleAndStatusDistribution:
                            await RunR07_UserRoleStatusAsync(conn, tx, result, cancellationToken).ConfigureAwait(false);
                            break;
                        case ReportType.ListingsByBrand:
                            await RunR08_ByBrandAsync(conn, tx, result, parameters, cancellationToken).ConfigureAwait(false);
                            break;
                        case ReportType.AveragePriceByBrandAndModel:
                            await RunR09_AvgPriceByBrandModelAsync(conn, tx, result, parameters, cancellationToken).ConfigureAwait(false);
                            break;
                        case ReportType.VehiclesByPriceRange:
                            await RunR10_ByPriceRangeAsync(conn, tx, result, parameters, cancellationToken).ConfigureAwait(false);
                            break;
                        case ReportType.AboveAveragePriceListings:
                            await RunR11_AboveAveragePriceAsync(conn, tx, result, parameters, cancellationToken).ConfigureAwait(false);
                            break;
                        case ReportType.PriceAnalysisByModelYear:
                            await RunR12_PriceByModelYearAsync(conn, tx, result, parameters, cancellationToken).ConfigureAwait(false);
                            break;
                        case ReportType.MostFavoritedListings:
                            await RunR13_MostFavoritedAsync(conn, tx, result, parameters, cancellationToken).ConfigureAwait(false);
                            break;
                        case ReportType.AdminRestrictedListings:
                            await RunR14_RestrictedListingsAsync(conn, tx, result, parameters, cancellationToken).ConfigureAwait(false);
                            break;
                        case ReportType.SoldListingRatesByBrand:
                            await RunR15_SoldRatesByBrandAsync(conn, tx, result, cancellationToken).ConfigureAwait(false);
                            break;
                        default:
                            throw new ArgumentOutOfRangeException("def", "Desteklenmeyen rapor türü.");
                    }

                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    return result;
                }
                catch
                {
                    await SafeRollbackAsync(tx).ConfigureAwait(false);
                    throw;
                }
            }
        }

        // R01: fn_report_listing_status_distribution()
        private async Task RunR01_StatusDistributionAsync(NpgsqlConnection conn, NpgsqlTransaction tx, ReportResult r, CancellationToken ct)
        {
            r.Columns.Add(new ReportColumn("status", "İlan Durumu", ReportColumnFormat.Text, 40F));
            r.Columns.Add(new ReportColumn("count", "İlan Sayısı", ReportColumnFormat.Integer, 30F));
            r.Columns.Add(new ReportColumn("ratio", "Toplam İçindeki Oran", ReportColumnFormat.Percentage, 30F));

            const string sql = "SELECT listing_status, status_label, listing_count, ratio_pct FROM public.fn_report_listing_status_distribution();";
            long total = 0;

            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
            using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false))
            {
                while (await reader.ReadAsync(ct).ConfigureAwait(false))
                {
                    string label = reader.IsDBNull(1) ? "-" : reader.GetString(1);
                    long count = reader.GetInt64(2);
                    double ratio = Convert.ToDouble(reader.GetDecimal(3), CultureInfo.InvariantCulture);
                    total += count;

                    r.Rows.Add(new object[] { label, count, ratio });
                    r.Chart.Points.Add(new ReportChartPoint
                    {
                        Label = label,
                        Value = count,
                        ValueLabel = string.Format(TrCulture, "{0} (%{1:0.0})", count, ratio)
                    });
                }
            }

            if (r.Rows.Count > 0)
            {
                r.Chart.Kind = ReportChartKind.Donut;
                r.Chart.Title = "İlan Durum Dağılımı";
                r.AdditionalSummary = string.Format(TrCulture, "Toplam İlan: {0:N0}", total);
            }
        }

        // R02: fn_report_listings_by_city(p_city_name, p_scope)
        private async Task RunR02_ByCityAsync(NpgsqlConnection conn, NpgsqlTransaction tx, ReportResult r, ReportParameters p, CancellationToken ct)
        {
            r.Columns.Add(new ReportColumn("city", "Şehir", ReportColumnFormat.Text, 22F));
            r.Columns.Add(new ReportColumn("total", "Toplam İlan", ReportColumnFormat.Integer, 14F));
            r.Columns.Add(new ReportColumn("visible", "Yayındaki İlan", ReportColumnFormat.Integer, 14F));
            r.Columns.Add(new ReportColumn("avg", "Ortalama Fiyat", ReportColumnFormat.Currency, 18F));
            r.Columns.Add(new ReportColumn("min", "Minimum Fiyat", ReportColumnFormat.Currency, 16F));
            r.Columns.Add(new ReportColumn("max", "Maksimum Fiyat", ReportColumnFormat.Currency, 16F));

            const string sql = "SELECT city_name, total_count, visible_count, avg_price, min_price, max_price FROM public.fn_report_listings_by_city(@p_city_name, @p_scope);";
            long totalListings = 0;

            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
            {
                cmd.Parameters.Add("@p_city_name", NpgsqlDbType.Varchar, 100).Value = ToDbString(p.City);
                cmd.Parameters.Add("@p_scope", NpgsqlDbType.Varchar, 20).Value = FormatScope(p.ListingScope);

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(ct).ConfigureAwait(false))
                    {
                        string city = reader.IsDBNull(0) ? "Belirtilmemiş" : reader.GetString(0);
                        long total = reader.GetInt64(1);
                        long visible = reader.GetInt64(2);
                        decimal? avg = reader.IsDBNull(3) ? (decimal?)null : reader.GetDecimal(3);
                        decimal? min = reader.IsDBNull(4) ? (decimal?)null : reader.GetDecimal(4);
                        decimal? max = reader.IsDBNull(5) ? (decimal?)null : reader.GetDecimal(5);
                        totalListings += total;

                        r.Rows.Add(new object[] { city, total, visible, avg, min, max });
                        if (r.Chart.Points.Count < 10)
                        {
                            r.Chart.Points.Add(new ReportChartPoint
                            {
                                Label = city,
                                Value = total,
                                ValueLabel = string.Format(TrCulture, "{0} ilan", total)
                            });
                        }
                    }
                }
            }

            if (r.Rows.Count > 0)
            {
                r.Chart.Kind = ReportChartKind.HorizontalBar;
                r.Chart.Title = "Şehirlere Göre İlan Sayısı";
                r.Chart.Subtitle = r.Rows.Count > 10 ? "Grafik ilk 10 şehri gösterir; tüm şehirler tabloda yer alır." : null;
                r.AdditionalSummary = string.Format(TrCulture, "Toplam {0} şehir, {1:N0} ilan", r.Rows.Count, totalListings);
            }
        }

        // R03: fn_report_listings_by_fuel_type(p_scope)
        private async Task RunR03_ByFuelTypeAsync(NpgsqlConnection conn, NpgsqlTransaction tx, ReportResult r, ReportParameters p, CancellationToken ct)
        {
            r.Columns.Add(new ReportColumn("fuel", "Yakıt Tipi", ReportColumnFormat.Text, 24F));
            r.Columns.Add(new ReportColumn("count", "İlan Sayısı", ReportColumnFormat.Integer, 16F));
            r.Columns.Add(new ReportColumn("avgPrice", "Ortalama Fiyat", ReportColumnFormat.Currency, 22F));
            r.Columns.Add(new ReportColumn("avgKm", "Ortalama Kilometre", ReportColumnFormat.Integer, 20F));
            r.Columns.Add(new ReportColumn("ratio", "Toplam İçindeki Oran", ReportColumnFormat.Percentage, 18F));

            const string sql = "SELECT fuel_type, listing_count, avg_price, avg_mileage, ratio_pct FROM public.fn_report_listings_by_fuel_type(@p_scope);";

            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
            {
                cmd.Parameters.Add("@p_scope", NpgsqlDbType.Varchar, 20).Value = FormatScope(p.ListingScope);

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(ct).ConfigureAwait(false))
                    {
                        string fuel = reader.IsDBNull(0) ? "Belirtilmemiş" : reader.GetString(0);
                        long count = reader.GetInt64(1);
                        decimal? avgPrice = reader.IsDBNull(2) ? (decimal?)null : reader.GetDecimal(2);
                        int? avgKm = reader.IsDBNull(3) ? (int?)null : reader.GetInt32(3);
                        double ratio = reader.IsDBNull(4) ? 0.0 : Convert.ToDouble(reader.GetDecimal(4), CultureInfo.InvariantCulture);

                        r.Rows.Add(new object[] { fuel, count, avgPrice, avgKm, ratio });
                        r.Chart.Points.Add(new ReportChartPoint
                        {
                            Label = fuel,
                            Value = count,
                            ValueLabel = count.ToString(TrCulture)
                        });
                    }
                }
            }

            if (r.Rows.Count > 0)
            {
                r.Chart.Kind = ReportChartKind.VerticalBar;
                r.Chart.Title = "Yakıt Tipine Göre İlan Dağılımı";
            }
        }

        // R04: fn_report_listings_by_date_range(p_start_date, p_end_date, p_brand_id, p_model_id, p_scope)
        private async Task RunR04_ByDateRangeAsync(NpgsqlConnection conn, NpgsqlTransaction tx, ReportResult r, ReportParameters p, CancellationToken ct)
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

            const string sql = "SELECT listing_id, title, brand_name, model_name, seller_full_name, price, listing_status, created_at FROM public.fn_report_listings_by_date_range(@p_start_date, @p_end_date, @p_brand_id, @p_model_id, @p_scope);";
            SortedDictionary<DateTime, int> dailyCounts = new SortedDictionary<DateTime, int>();

            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
            {
                cmd.Parameters.Add("@p_start_date", NpgsqlDbType.Date).Value = ToDbDate(p.StartDate);
                cmd.Parameters.Add("@p_end_date", NpgsqlDbType.Date).Value = ToDbDate(p.EndDate);
                cmd.Parameters.Add("@p_brand_id", NpgsqlDbType.Integer).Value = ToDbInt(p.BrandId);
                cmd.Parameters.Add("@p_model_id", NpgsqlDbType.Integer).Value = ToDbInt(p.VehicleModelId);
                cmd.Parameters.Add("@p_scope", NpgsqlDbType.Varchar, 20).Value = FormatScope(p.ListingScope);

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(ct).ConfigureAwait(false))
                    {
                        int id = reader.GetInt32(0);
                        string title = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);
                        string brand = reader.IsDBNull(2) ? "Belirtilmemiş" : reader.GetString(2);
                        string model = reader.IsDBNull(3) ? "Belirtilmemiş" : reader.GetString(3);
                        string seller = reader.IsDBNull(4) ? "Bilinmeyen Satıcı" : reader.GetString(4);
                        decimal price = reader.GetDecimal(5);
                        string status = TranslateListingStatus(reader.IsDBNull(6) ? null : reader.GetString(6));
                        DateTime createdLocal = reader.GetFieldValue<DateTimeOffset>(7).LocalDateTime;

                        r.Rows.Add(new object[] { id, title, brand, model, seller, price, status, createdLocal });

                        DateTime dayKey = createdLocal.Date;
                        int existing;
                        dailyCounts[dayKey] = dailyCounts.TryGetValue(dayKey, out existing) ? existing + 1 : 1;
                    }
                }
            }

            if (dailyCounts.Count > 0)
            {
                r.Chart.Kind = ReportChartKind.Line;
                r.Chart.Title = "Tarihe Göre Mevcut İlan Sayısı";
                foreach (KeyValuePair<DateTime, int> kv in dailyCounts)
                {
                    r.Chart.Points.Add(new ReportChartPoint
                    {
                        Label = kv.Key.ToString("dd.MM", TrCulture),
                        Value = kv.Value,
                        ValueLabel = kv.Value.ToString(TrCulture)
                    });
                }
            }
        }

        // R05: fn_report_user_listing_counts(p_min_listing_count, p_user_role)
        private async Task RunR05_PerUserAsync(NpgsqlConnection conn, NpgsqlTransaction tx, ReportResult r, ReportParameters p, CancellationToken ct)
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

            const string sql = "SELECT user_id, full_name, user_role, user_status, total_listings, active_listings, inactive_listings, sold_listings, visible_listings FROM public.fn_report_user_listing_counts(@p_min_listing_count, @p_user_role);";

            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
            {
                cmd.Parameters.Add("@p_min_listing_count", NpgsqlDbType.Integer).Value = p.MinListingCount.HasValue ? p.MinListingCount.Value : 0;
                cmd.Parameters.Add("@p_user_role", NpgsqlDbType.Varchar, 20).Value = p.UserRole.HasValue ? (object)FormatUserRole(p.UserRole.Value) : DBNull.Value;

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(ct).ConfigureAwait(false))
                    {
                        int userId = reader.GetInt32(0);
                        string fullName = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);
                        string role = TranslateUserRole(reader.IsDBNull(2) ? null : reader.GetString(2));
                        string status = TranslateUserStatus(reader.IsDBNull(3) ? null : reader.GetString(3));
                        long total = reader.GetInt64(4);
                        long active = reader.GetInt64(5);
                        long inactive = reader.GetInt64(6);
                        long sold = reader.GetInt64(7);
                        long visible = reader.GetInt64(8);

                        r.Rows.Add(new object[] { userId, fullName, role, status, total, active, inactive, sold, visible });
                        if (total > 0 && r.Chart.Points.Count < 10)
                        {
                            r.Chart.Points.Add(new ReportChartPoint
                            {
                                Label = fullName,
                                Value = total,
                                ValueLabel = string.Format(TrCulture, "{0} ilan", total)
                            });
                        }
                    }
                }
            }

            if (r.Chart.Points.Count > 0)
            {
                r.Chart.Kind = ReportChartKind.HorizontalBar;
                r.Chart.Title = "Kullanıcı Başına Toplam İlan (İlk 10)";
            }
        }

        // R06: fn_report_top_listing_users(p_result_limit)
        private async Task RunR06_TopPublishersAsync(NpgsqlConnection conn, NpgsqlTransaction tx, ReportResult r, ReportParameters p, CancellationToken ct)
        {
            r.Columns.Add(new ReportColumn("rank", "Sıra", ReportColumnFormat.Integer, 8F));
            r.Columns.Add(new ReportColumn("id", "Kullanıcı No", ReportColumnFormat.Integer, 12F));
            r.Columns.Add(new ReportColumn("name", "Ad Soyad", ReportColumnFormat.Text, 32F));
            r.Columns.Add(new ReportColumn("total", "Toplam İlan", ReportColumnFormat.Integer, 16F));
            r.Columns.Add(new ReportColumn("visible", "Yayındaki İlan", ReportColumnFormat.Integer, 16F));
            r.Columns.Add(new ReportColumn("sold", "Satılmış İlan", ReportColumnFormat.Integer, 16F));

            r.DisclaimerNote = "Sıralama yalnızca mevcut aktif/pasif/satılmış ilan kayıtlarına dayanır; silinmiş geçmiş ilanları içermez.";

            const string sql = "SELECT rank_no, user_id, full_name, total_listings, visible_listings, sold_listings FROM public.fn_report_top_listing_users(@p_result_limit);";

            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
            {
                cmd.Parameters.Add("@p_result_limit", NpgsqlDbType.Integer).Value = ToDbInt(p.ResultLimit);

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(ct).ConfigureAwait(false))
                    {
                        long rank = reader.GetInt64(0);
                        int userId = reader.GetInt32(1);
                        string fullName = reader.IsDBNull(2) ? string.Empty : reader.GetString(2);
                        long total = reader.GetInt64(3);
                        long visible = reader.GetInt64(4);
                        long sold = reader.GetInt64(5);

                        r.Rows.Add(new object[] { rank, userId, fullName, total, visible, sold });
                        if (r.Chart.Points.Count < 10)
                        {
                            r.Chart.Points.Add(new ReportChartPoint
                            {
                                Label = fullName,
                                Value = total,
                                ValueLabel = string.Format(TrCulture, "{0} ilan", total)
                            });
                        }
                    }
                }
            }

            if (r.Chart.Points.Count > 0)
            {
                r.Chart.Kind = ReportChartKind.HorizontalBar;
                r.Chart.Title = "En Fazla İlan Yayımlayan Kullanıcılar";
            }
        }

        // R07: fn_report_user_role_status()
        private async Task RunR07_UserRoleStatusAsync(NpgsqlConnection conn, NpgsqlTransaction tx, ReportResult r, CancellationToken ct)
        {
            r.Columns.Add(new ReportColumn("role", "Kullanıcı Rolü", ReportColumnFormat.Text, 30F));
            r.Columns.Add(new ReportColumn("status", "Hesap Durumu", ReportColumnFormat.Text, 24F));
            r.Columns.Add(new ReportColumn("count", "Kullanıcı Sayısı", ReportColumnFormat.Integer, 22F));
            r.Columns.Add(new ReportColumn("ratio", "Toplam Kullanıcı İçindeki Oran", ReportColumnFormat.Percentage, 24F));

            const string sql = "SELECT user_role, user_status, user_count, ratio_pct FROM public.fn_report_user_role_status();";
            long total = 0;

            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
            using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false))
            {
                while (await reader.ReadAsync(ct).ConfigureAwait(false))
                {
                    string role = TranslateUserRole(reader.IsDBNull(0) ? null : reader.GetString(0));
                    string status = TranslateUserStatus(reader.IsDBNull(1) ? null : reader.GetString(1));
                    long count = reader.GetInt64(2);
                    double ratio = reader.IsDBNull(3) ? 0.0 : Convert.ToDouble(reader.GetDecimal(3), CultureInfo.InvariantCulture);
                    total += count;

                    r.Rows.Add(new object[] { role, status, count, ratio });
                    r.Chart.Points.Add(new ReportChartPoint
                    {
                        Label = role + " / " + status,
                        Value = count,
                        ValueLabel = count.ToString(TrCulture)
                    });
                }
            }

            if (r.Rows.Count > 0)
            {
                r.Chart.Kind = ReportChartKind.VerticalBar;
                r.Chart.Title = "Kullanıcı Rol ve Hesap Durumu Dağılımı";
                r.AdditionalSummary = string.Format(TrCulture, "Toplam Kullanıcı: {0:N0}", total);
            }
        }

        // R08: fn_report_brand_listing_counts(p_min_listing_count, p_include_empty, p_scope)
        private async Task RunR08_ByBrandAsync(NpgsqlConnection conn, NpgsqlTransaction tx, ReportResult r, ReportParameters p, CancellationToken ct)
        {
            r.Columns.Add(new ReportColumn("id", "Marka No", ReportColumnFormat.Integer, 10F));
            r.Columns.Add(new ReportColumn("brand", "Marka Adı", ReportColumnFormat.Text, 26F));
            r.Columns.Add(new ReportColumn("total", "Toplam İlan", ReportColumnFormat.Integer, 14F));
            r.Columns.Add(new ReportColumn("visible", "Yayındaki İlan", ReportColumnFormat.Integer, 14F));
            r.Columns.Add(new ReportColumn("sold", "Satılmış İlan", ReportColumnFormat.Integer, 14F));
            r.Columns.Add(new ReportColumn("avg", "Ortalama Fiyat", ReportColumnFormat.Currency, 22F));

            const string sql = "SELECT brand_id, brand_name, total_listings, visible_listings, sold_listings, avg_price FROM public.fn_report_brand_listing_counts(@p_min_listing_count, @p_include_empty, @p_scope);";

            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
            {
                cmd.Parameters.Add("@p_min_listing_count", NpgsqlDbType.Integer).Value = ToDbInt(p.MinListingCount);
                cmd.Parameters.Add("@p_include_empty", NpgsqlDbType.Boolean).Value = p.IncludeEmptyBrands;
                cmd.Parameters.Add("@p_scope", NpgsqlDbType.Varchar, 20).Value = FormatScope(p.ListingScope);

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(ct).ConfigureAwait(false))
                    {
                        int brandId = reader.GetInt32(0);
                        string brandName = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);
                        long total = reader.GetInt64(2);
                        long visible = reader.GetInt64(3);
                        long sold = reader.GetInt64(4);
                        decimal? avgPrice = reader.IsDBNull(5) ? (decimal?)null : reader.GetDecimal(5);

                        r.Rows.Add(new object[] { brandId, brandName, total, visible, sold, avgPrice });
                        if (r.Chart.Points.Count < 10)
                        {
                            r.Chart.Points.Add(new ReportChartPoint
                            {
                                Label = brandName,
                                Value = total,
                                ValueLabel = string.Format(TrCulture, "{0} ilan", total)
                            });
                        }
                    }
                }
            }

            if (r.Rows.Count > 0)
            {
                r.Chart.Kind = ReportChartKind.HorizontalBar;
                r.Chart.Title = "Markalara Göre İlan Sayısı";
                r.Chart.Subtitle = r.Rows.Count > 10 ? "Grafik ilk 10 markayı gösterir." : null;
            }
        }

        // R09: fn_report_brand_model_average_price(p_brand_id, p_model_id, p_min_model_year, p_max_model_year, p_min_listing_count, p_scope)
        private async Task RunR09_AvgPriceByBrandModelAsync(NpgsqlConnection conn, NpgsqlTransaction tx, ReportResult r, ReportParameters p, CancellationToken ct)
        {
            r.Columns.Add(new ReportColumn("brand", "Marka", ReportColumnFormat.Text, 16F));
            r.Columns.Add(new ReportColumn("model", "Model", ReportColumnFormat.Text, 16F));
            r.Columns.Add(new ReportColumn("count", "İlan Sayısı", ReportColumnFormat.Integer, 10F));
            r.Columns.Add(new ReportColumn("avg", "Ortalama Fiyat", ReportColumnFormat.Currency, 16F));
            r.Columns.Add(new ReportColumn("min", "Minimum Fiyat", ReportColumnFormat.Currency, 14F));
            r.Columns.Add(new ReportColumn("max", "Maksimum Fiyat", ReportColumnFormat.Currency, 14F));
            r.Columns.Add(new ReportColumn("avgKm", "Ortalama Kilometre", ReportColumnFormat.Integer, 14F));

            r.DisclaimerNote = "Bu rapor gerçek otomotiv piyasası değerlemesi değil, Gaziden platformundaki mevcut ilan fiyatlarının analizidir.";

            const string sql = "SELECT brand_name, model_name, listing_count, avg_price, min_price, max_price, avg_mileage FROM public.fn_report_brand_model_average_price(@p_brand_id, @p_model_id, @p_min_model_year, @p_max_model_year, @p_min_listing_count, @p_scope);";

            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
            {
                cmd.Parameters.Add("@p_brand_id", NpgsqlDbType.Integer).Value = ToDbInt(p.BrandId);
                cmd.Parameters.Add("@p_model_id", NpgsqlDbType.Integer).Value = ToDbInt(p.VehicleModelId);
                cmd.Parameters.Add("@p_min_model_year", NpgsqlDbType.Smallint).Value = ToDbSmallInt(p.MinModelYear);
                cmd.Parameters.Add("@p_max_model_year", NpgsqlDbType.Smallint).Value = ToDbSmallInt(p.MaxModelYear);
                cmd.Parameters.Add("@p_min_listing_count", NpgsqlDbType.Integer).Value = p.MinListingCount.HasValue && p.MinListingCount.Value > 0 ? p.MinListingCount.Value : 1;
                cmd.Parameters.Add("@p_scope", NpgsqlDbType.Varchar, 20).Value = FormatScope(p.ListingScope);

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(ct).ConfigureAwait(false))
                    {
                        string brand = reader.IsDBNull(0) ? "Belirtilmemiş" : reader.GetString(0);
                        string model = reader.IsDBNull(1) ? "Belirtilmemiş" : reader.GetString(1);
                        long count = reader.GetInt64(2);
                        decimal avg = reader.GetDecimal(3);
                        decimal min = reader.GetDecimal(4);
                        decimal max = reader.GetDecimal(5);
                        int? avgKm = reader.IsDBNull(6) ? (int?)null : reader.GetInt32(6);

                        r.Rows.Add(new object[] { brand, model, count, avg, min, max, avgKm });
                        if (r.Chart.Points.Count < 10)
                        {
                            r.Chart.Points.Add(new ReportChartPoint
                            {
                                Label = brand + " " + model,
                                Value = (double)avg,
                                ValueLabel = string.Format(TrCulture, "{0:N0} TL", avg)
                            });
                        }
                    }
                }
            }

            if (r.Chart.Points.Count > 0)
            {
                r.Chart.Kind = ReportChartKind.HorizontalBar;
                r.Chart.Title = "Marka / Modele Göre Ortalama Fiyat (İlk 10)";
            }
        }

        // R10: fn_report_listings_by_price_range(p_min_price, p_max_price, p_brand_id, p_model_id, p_city_name, p_scope)
        private async Task RunR10_ByPriceRangeAsync(NpgsqlConnection conn, NpgsqlTransaction tx, ReportResult r, ReportParameters p, CancellationToken ct)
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

            const string sql = "SELECT listing_id, title, brand_name, model_name, model_year, mileage, city_name, price, listing_status FROM public.fn_report_listings_by_price_range(@p_min_price, @p_max_price, @p_brand_id, @p_model_id, @p_city_name, @p_scope);";
            decimal sumPrice = 0m;
            decimal minPrice = decimal.MaxValue;
            decimal maxPrice = decimal.MinValue;

            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
            {
                cmd.Parameters.Add("@p_min_price", NpgsqlDbType.Numeric).Value = ToDbDecimal(p.MinPrice);
                cmd.Parameters.Add("@p_max_price", NpgsqlDbType.Numeric).Value = ToDbDecimal(p.MaxPrice);
                cmd.Parameters.Add("@p_brand_id", NpgsqlDbType.Integer).Value = ToDbInt(p.BrandId);
                cmd.Parameters.Add("@p_model_id", NpgsqlDbType.Integer).Value = ToDbInt(p.VehicleModelId);
                cmd.Parameters.Add("@p_city_name", NpgsqlDbType.Varchar, 100).Value = ToDbString(p.City);
                cmd.Parameters.Add("@p_scope", NpgsqlDbType.Varchar, 20).Value = FormatScope(p.ListingScope);

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(ct).ConfigureAwait(false))
                    {
                        int id = reader.GetInt32(0);
                        string title = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);
                        string brand = reader.IsDBNull(2) ? "Belirtilmemiş" : reader.GetString(2);
                        string model = reader.IsDBNull(3) ? "Belirtilmemiş" : reader.GetString(3);
                        short year = reader.GetInt16(4);
                        int km = reader.GetInt32(5);
                        string city = reader.IsDBNull(6) ? string.Empty : reader.GetString(6);
                        decimal price = reader.GetDecimal(7);
                        string status = TranslateListingStatus(reader.IsDBNull(8) ? null : reader.GetString(8));

                        sumPrice += price;
                        if (price < minPrice) minPrice = price;
                        if (price > maxPrice) maxPrice = price;

                        r.Rows.Add(new object[] { id, title, brand, model, year, km, city, price, status });
                    }
                }
            }

            if (r.Rows.Count > 0)
            {
                decimal avgPrice = sumPrice / r.Rows.Count;
                r.AdditionalSummary = string.Format(
                    TrCulture,
                    "Ortalama: {0:N0} TL • En Düşük: {1:N0} TL • En Yüksek: {2:N0} TL",
                    avgPrice,
                    minPrice,
                    maxPrice);
            }
        }

        // R11: fn_report_above_average_price(p_brand_id, p_model_id, p_city_name, p_scope)
        private async Task RunR11_AboveAveragePriceAsync(NpgsqlConnection conn, NpgsqlTransaction tx, ReportResult r, ReportParameters p, CancellationToken ct)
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

            const string sql = "SELECT listing_id, brand_name, model_name, title, price, ref_avg_price, price_diff, above_avg_pct FROM public.fn_report_above_average_price(@p_brand_id, @p_model_id, @p_city_name, @p_scope);";
            decimal? refAvg = null;

            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
            {
                cmd.Parameters.Add("@p_brand_id", NpgsqlDbType.Integer).Value = ToDbInt(p.BrandId);
                cmd.Parameters.Add("@p_model_id", NpgsqlDbType.Integer).Value = ToDbInt(p.VehicleModelId);
                cmd.Parameters.Add("@p_city_name", NpgsqlDbType.Varchar, 100).Value = ToDbString(p.City);
                cmd.Parameters.Add("@p_scope", NpgsqlDbType.Varchar, 20).Value = FormatScope(p.ListingScope);

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(ct).ConfigureAwait(false))
                    {
                        int id = reader.GetInt32(0);
                        string brand = reader.IsDBNull(1) ? "Belirtilmemiş" : reader.GetString(1);
                        string model = reader.IsDBNull(2) ? "Belirtilmemiş" : reader.GetString(2);
                        string title = reader.IsDBNull(3) ? string.Empty : reader.GetString(3);
                        decimal price = reader.GetDecimal(4);
                        decimal avg = reader.GetDecimal(5);
                        decimal diff = reader.GetDecimal(6);
                        double pct = Convert.ToDouble(reader.GetDecimal(7), CultureInfo.InvariantCulture);

                        if (!refAvg.HasValue) refAvg = avg;
                        r.Rows.Add(new object[] { id, brand, model, title, price, avg, diff, pct });
                    }
                }
            }

            if (refAvg.HasValue)
            {
                r.AdditionalSummary = string.Format(TrCulture, "Referans Ortalama Fiyat: {0:N0} TL • Ortalama Üstü İlan: {1}", refAvg.Value, r.Rows.Count);
            }
        }

        // R12: fn_report_price_by_model_year(p_min_model_year, p_max_model_year, p_brand_id, p_model_id, p_scope)
        private async Task RunR12_PriceByModelYearAsync(NpgsqlConnection conn, NpgsqlTransaction tx, ReportResult r, ReportParameters p, CancellationToken ct)
        {
            r.Columns.Add(new ReportColumn("year", "Model Yılı", ReportColumnFormat.Integer, 14F));
            r.Columns.Add(new ReportColumn("count", "İlan Sayısı", ReportColumnFormat.Integer, 14F));
            r.Columns.Add(new ReportColumn("avg", "Ortalama Fiyat", ReportColumnFormat.Currency, 20F));
            r.Columns.Add(new ReportColumn("min", "Minimum Fiyat", ReportColumnFormat.Currency, 18F));
            r.Columns.Add(new ReportColumn("max", "Maksimum Fiyat", ReportColumnFormat.Currency, 18F));
            r.Columns.Add(new ReportColumn("avgKm", "Ortalama Kilometre", ReportColumnFormat.Integer, 16F));

            r.DisclaimerNote = "Bu grafik aynı araçların zaman içindeki fiyat değişimini değil, farklı model yıllarındaki mevcut ilanların fiyat karşılaştırmasını gösterir.";

            const string sql = "SELECT model_year, listing_count, avg_price, min_price, max_price, avg_mileage FROM public.fn_report_price_by_model_year(@p_min_model_year, @p_max_model_year, @p_brand_id, @p_model_id, @p_scope);";

            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
            {
                cmd.Parameters.Add("@p_min_model_year", NpgsqlDbType.Smallint).Value = ToDbSmallInt(p.MinModelYear);
                cmd.Parameters.Add("@p_max_model_year", NpgsqlDbType.Smallint).Value = ToDbSmallInt(p.MaxModelYear);
                cmd.Parameters.Add("@p_brand_id", NpgsqlDbType.Integer).Value = ToDbInt(p.BrandId);
                cmd.Parameters.Add("@p_model_id", NpgsqlDbType.Integer).Value = ToDbInt(p.VehicleModelId);
                cmd.Parameters.Add("@p_scope", NpgsqlDbType.Varchar, 20).Value = FormatScope(p.ListingScope);

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(ct).ConfigureAwait(false))
                    {
                        short year = reader.GetInt16(0);
                        long count = reader.GetInt64(1);
                        decimal avg = reader.GetDecimal(2);
                        decimal min = reader.GetDecimal(3);
                        decimal max = reader.GetDecimal(4);
                        int? avgKm = reader.IsDBNull(5) ? (int?)null : reader.GetInt32(5);

                        r.Rows.Add(new object[] { year, count, avg, min, max, avgKm });
                        r.Chart.Points.Add(new ReportChartPoint
                        {
                            Label = year.ToString(TrCulture),
                            Value = (double)avg,
                            ValueLabel = string.Format(TrCulture, "{0:N0} TL", avg)
                        });
                    }
                }
            }

            if (r.Chart.Points.Count > 0)
            {
                r.Chart.Kind = ReportChartKind.Line;
                r.Chart.Title = "Model Yılına Göre Ortalama İlan Fiyatı";
            }
        }

        // R13: fn_report_listing_favorites(p_result_limit, p_scope)
        private async Task RunR13_MostFavoritedAsync(NpgsqlConnection conn, NpgsqlTransaction tx, ReportResult r, ReportParameters p, CancellationToken ct)
        {
            r.Columns.Add(new ReportColumn("rank", "Sıra", ReportColumnFormat.Integer, 7F));
            r.Columns.Add(new ReportColumn("id", "İlan No", ReportColumnFormat.Integer, 9F));
            r.Columns.Add(new ReportColumn("title", "İlan Başlığı", ReportColumnFormat.Text, 28F));
            r.Columns.Add(new ReportColumn("brand", "Marka", ReportColumnFormat.Text, 12F));
            r.Columns.Add(new ReportColumn("model", "Model", ReportColumnFormat.Text, 11F));
            r.Columns.Add(new ReportColumn("price", "Fiyat", ReportColumnFormat.Currency, 13F));
            r.Columns.Add(new ReportColumn("favs", "Favori Sayısı", ReportColumnFormat.Integer, 10F));
            r.Columns.Add(new ReportColumn("status", "İlan Durumu", ReportColumnFormat.Text, 10F));

            const string sql = "SELECT rank_no, listing_id, title, brand_name, model_name, price, favorite_count, listing_status FROM public.fn_report_listing_favorites(@p_result_limit, @p_scope);";

            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
            {
                cmd.Parameters.Add("@p_result_limit", NpgsqlDbType.Integer).Value = ToDbInt(p.ResultLimit);
                cmd.Parameters.Add("@p_scope", NpgsqlDbType.Varchar, 20).Value = FormatScope(p.ListingScope);

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(ct).ConfigureAwait(false))
                    {
                        long rank = reader.GetInt64(0);
                        int id = reader.GetInt32(1);
                        string title = reader.IsDBNull(2) ? string.Empty : reader.GetString(2);
                        string brand = reader.IsDBNull(3) ? "Belirtilmemiş" : reader.GetString(3);
                        string model = reader.IsDBNull(4) ? "Belirtilmemiş" : reader.GetString(4);
                        decimal price = reader.GetDecimal(5);
                        long favs = reader.GetInt64(6);
                        string status = TranslateListingStatus(reader.IsDBNull(7) ? null : reader.GetString(7));

                        r.Rows.Add(new object[] { rank, id, title, brand, model, price, favs, status });
                        if (r.Chart.Points.Count < 10)
                        {
                            r.Chart.Points.Add(new ReportChartPoint
                            {
                                Label = string.Format(TrCulture, "#{0} {1} {2}", id, brand, model),
                                Value = favs,
                                ValueLabel = string.Format(TrCulture, "{0} favori", favs)
                            });
                        }
                    }
                }
            }

            if (r.Chart.Points.Count > 0)
            {
                r.Chart.Kind = ReportChartKind.HorizontalBar;
                r.Chart.Title = "En Çok Favoriye Alınan İlanlar (İlk 10)";
            }
        }

        // R14: fn_report_restricted_listings(p_start_date, p_end_date, p_moderation_reason)
        private async Task RunR14_RestrictedListingsAsync(NpgsqlConnection conn, NpgsqlTransaction tx, ReportResult r, ReportParameters p, CancellationToken ct)
        {
            r.Columns.Add(new ReportColumn("id", "İlan No", ReportColumnFormat.Integer, 8F));
            r.Columns.Add(new ReportColumn("title", "İlan Başlığı", ReportColumnFormat.Text, 22F));
            r.Columns.Add(new ReportColumn("seller", "Satıcı", ReportColumnFormat.Text, 13F));
            r.Columns.Add(new ReportColumn("status", "İlan Durumu", ReportColumnFormat.Text, 9F));
            r.Columns.Add(new ReportColumn("reason", "Moderasyon Nedeni", ReportColumnFormat.Text, 15F));
            r.Columns.Add(new ReportColumn("note", "Moderasyon Açıklaması", ReportColumnFormat.Text, 15F));
            r.Columns.Add(new ReportColumn("modAt", "İşlem Tarihi", ReportColumnFormat.DateTime, 10F));
            r.Columns.Add(new ReportColumn("admin", "İşlem Yapan Yönetici", ReportColumnFormat.Text, 12F));

            const string sql = "SELECT listing_id, title, owner_full_name, listing_status, moderation_reason, moderation_note, moderated_at, admin_full_name FROM public.fn_report_restricted_listings(@p_start_date, @p_end_date, @p_moderation_reason);";

            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
            {
                cmd.Parameters.Add("@p_start_date", NpgsqlDbType.Date).Value = ToDbDate(p.StartDate);
                cmd.Parameters.Add("@p_end_date", NpgsqlDbType.Date).Value = ToDbDate(p.EndDate);
                cmd.Parameters.Add("@p_moderation_reason", NpgsqlDbType.Varchar, 100).Value = ToDbString(p.ModerationReason);

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(ct).ConfigureAwait(false))
                    {
                        int id = reader.GetInt32(0);
                        string title = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);
                        string seller = reader.IsDBNull(2) ? "Bilinmeyen Satıcı" : reader.GetString(2);
                        string status = TranslateListingStatus(reader.IsDBNull(3) ? null : reader.GetString(3));
                        string reason = reader.IsDBNull(4) ? "Belirtilmemiş" : reader.GetString(4);
                        string note = reader.IsDBNull(5) ? "-" : reader.GetString(5);
                        DateTime? modAt = reader.IsDBNull(6) ? (DateTime?)null : reader.GetFieldValue<DateTimeOffset>(6).LocalDateTime;
                        string admin = reader.IsDBNull(7) ? "Bilinmiyor" : reader.GetString(7);

                        r.Rows.Add(new object[] { id, title, seller, status, reason, note, modAt, admin });
                    }
                }
            }
        }

        // R15: fn_report_sold_listing_ratio()
        private async Task RunR15_SoldRatesByBrandAsync(NpgsqlConnection conn, NpgsqlTransaction tx, ReportResult r, CancellationToken ct)
        {
            r.Columns.Add(new ReportColumn("brand", "Marka", ReportColumnFormat.Text, 24F));
            r.Columns.Add(new ReportColumn("total", "Toplam İlan", ReportColumnFormat.Integer, 14F));
            r.Columns.Add(new ReportColumn("sold", "Satılmış İlan", ReportColumnFormat.Integer, 14F));
            r.Columns.Add(new ReportColumn("rate", "Satılmış İlan Oranı", ReportColumnFormat.Percentage, 18F));
            r.Columns.Add(new ReportColumn("active", "Aktif İlan", ReportColumnFormat.Integer, 15F));
            r.Columns.Add(new ReportColumn("inactive", "Pasif İlan", ReportColumnFormat.Integer, 15F));

            r.DisclaimerNote = "Bu metrik gerçek finansal satış dönüşüm oranı değildir; yalnızca mevcut ilanların 'Satıldı' durumuna göre hesaplanır.";

            const string sql = "SELECT brand_name, total_listings, sold_listings, sold_ratio_pct, active_listings, inactive_listings FROM public.fn_report_sold_listing_ratio();";

            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
            using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false))
            {
                while (await reader.ReadAsync(ct).ConfigureAwait(false))
                {
                    string brand = reader.IsDBNull(0) ? "Belirtilmemiş" : reader.GetString(0);
                    long total = reader.GetInt64(1);
                    long sold = reader.GetInt64(2);
                    double rate = reader.IsDBNull(3) ? 0.0 : Convert.ToDouble(reader.GetDecimal(3), CultureInfo.InvariantCulture);
                    long active = reader.GetInt64(4);
                    long inactive = reader.GetInt64(5);

                    r.Rows.Add(new object[] { brand, total, sold, rate, active, inactive });
                    r.Chart.Points.Add(new ReportChartPoint
                    {
                        Label = brand,
                        Value = rate,
                        ValueLabel = string.Format(TrCulture, "%{0:0.0} ({1}/{2})", rate, sold, total)
                    });
                }
            }

            if (r.Chart.Points.Count > 0)
            {
                r.Chart.Kind = ReportChartKind.HorizontalBar;
                r.Chart.Title = "Marka Bazlı Satılmış İlan Oranı (%)";
            }
        }

        private async Task AssertActiveAdminAsync(NpgsqlConnection conn, NpgsqlTransaction tx, int adminUserId, CancellationToken ct)
        {
            const string sql = "SELECT public.fn_assert_active_admin(@admin_user_id);";
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
            {
                cmd.Parameters.Add("@admin_user_id", NpgsqlDbType.Integer).Value = adminUserId;
                await cmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
            }
        }

        private async Task<string> ResolveScalarNameAsync(NpgsqlConnection conn, NpgsqlTransaction tx, string sql, int id, CancellationToken ct)
        {
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
            {
                cmd.Parameters.Add("@id", NpgsqlDbType.Integer).Value = id;
                object val = await cmd.ExecuteScalarAsync(ct).ConfigureAwait(false);
                return val == null || val == DBNull.Value ? null : Convert.ToString(val, CultureInfo.InvariantCulture);
            }
        }

        private static string BuildFiltersSummary(ReportDefinition def, ReportParameters p, string brandName, string modelName)
        {
            List<string> parts = new List<string>();
            if (def.SupportsListingScope) parts.Add("Kapsam: " + p.ListingScope.ToTurkishText());
            if (def.SupportsDateRange && p.StartDate.HasValue) parts.Add("Başlangıç: " + p.StartDate.Value.ToString("dd.MM.yyyy", TrCulture));
            if (def.SupportsDateRange && p.EndDate.HasValue) parts.Add("Bitiş: " + p.EndDate.Value.ToString("dd.MM.yyyy", TrCulture));
            if (def.SupportsBrandModel && !string.IsNullOrWhiteSpace(brandName)) parts.Add("Marka: " + brandName);
            if (def.SupportsBrandModel && !string.IsNullOrWhiteSpace(modelName)) parts.Add("Model: " + modelName);
            if (def.SupportsCity && !string.IsNullOrWhiteSpace(p.City)) parts.Add("Şehir: " + p.City);
            if (def.SupportsPriceRange && p.MinPrice.HasValue) parts.Add(string.Format(TrCulture, "Min. Fiyat: {0:N0} TL", p.MinPrice.Value));
            if (def.SupportsPriceRange && p.MaxPrice.HasValue) parts.Add(string.Format(TrCulture, "Maks. Fiyat: {0:N0} TL", p.MaxPrice.Value));
            if (def.SupportsModelYearRange && p.MinModelYear.HasValue) parts.Add("Min. Yıl: " + p.MinModelYear.Value);
            if (def.SupportsModelYearRange && p.MaxModelYear.HasValue) parts.Add("Maks. Yıl: " + p.MaxModelYear.Value);
            if (def.SupportsMinListingCount && p.MinListingCount.HasValue && p.MinListingCount.Value > 0) parts.Add("Min. İlan: " + p.MinListingCount.Value);
            if (def.SupportsResultLimit && p.ResultLimit.HasValue && p.ResultLimit.Value > 0) parts.Add("Limit: İlk " + p.ResultLimit.Value);

            return parts.Count > 0 ? string.Join(" • ", parts) : "Filtre uygulanmadı";
        }

        public static string FormatScope(ReportListingScope scope)
        {
            switch (scope)
            {
                case ReportListingScope.VisibleOnly: return "VisibleOnly";
                case ReportListingScope.ActiveStatus: return "ActiveStatus";
                case ReportListingScope.InactiveStatus: return "InactiveStatus";
                case ReportListingScope.SoldStatus: return "SoldStatus";
                case ReportListingScope.RestrictedOnly: return "RestrictedOnly";
                default: return "All";
            }
        }

        private static string FormatUserRole(UserRole role)
        {
            return role == UserRole.Admin ? "Admin" : "User";
        }

        private static string TranslateListingStatus(string dbStatus)
        {
            if (string.Equals(dbStatus, "Inactive", StringComparison.OrdinalIgnoreCase)) return ListingStatus.Inactive.ToTurkishText();
            if (string.Equals(dbStatus, "Sold", StringComparison.OrdinalIgnoreCase)) return ListingStatus.Sold.ToTurkishText();
            return ListingStatus.Active.ToTurkishText();
        }

        private static string TranslateUserRole(string dbRole)
        {
            return string.Equals(dbRole, "Admin", StringComparison.OrdinalIgnoreCase)
                ? UserRole.Admin.ToTurkishText()
                : UserRole.User.ToTurkishText();
        }

        private static string TranslateUserStatus(string dbStatus)
        {
            return string.Equals(dbStatus, "Inactive", StringComparison.OrdinalIgnoreCase)
                ? UserStatus.Inactive.ToTurkishText()
                : UserStatus.Active.ToTurkishText();
        }

        private static object ToDbString(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }

        private static object ToDbInt(int? value)
        {
            return value.HasValue && value.Value > 0 ? (object)value.Value : DBNull.Value;
        }

        private static object ToDbSmallInt(int? value)
        {
            return value.HasValue && value.Value > 0 ? (object)(short)value.Value : DBNull.Value;
        }

        private static object ToDbDecimal(decimal? value)
        {
            return value.HasValue ? (object)value.Value : DBNull.Value;
        }

        private static object ToDbDate(DateTime? value)
        {
            return value.HasValue ? (object)value.Value.Date : DBNull.Value;
        }

        private static async Task SafeRollbackAsync(NpgsqlTransaction tx)
        {
            if (tx == null) return;
            try { await tx.RollbackAsync().ConfigureAwait(false); }
            catch { }
        }
    }
}
