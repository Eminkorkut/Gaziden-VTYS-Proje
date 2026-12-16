using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Gaziden_VTYS_Proje.Data.Postgres;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.Models.Auth;
using Gaziden_VTYS_Proje.Models.Reports;
using Gaziden_VTYS_Proje.Security;

namespace Gaziden_VTYS_Proje.Services
{
    /// <summary>
    /// Yönetici raporlama ekranı için 15 PostgreSQL rapor fonksiyonunu canlı Admin oturum
    /// doğrulaması, parametre doğrulaması ve hata çevirimiyle yöneten servis katmanı.
    /// </summary>
    public sealed class AdminReportService
    {
        private static readonly IReadOnlyList<ReportDefinition> Definitions = BuildDefinitions();

        private readonly AdminReportRepository _repository;
        private readonly SessionManager _sessionManager;
        private readonly IAuthService _authService;

        public string DataSourceName
        {
            get { return AdminReportRepository.PostgresDataSourceName; }
        }

        public AdminReportService(
            AdminReportRepository repository,
            SessionManager sessionManager,
            IAuthService authService)
        {
            if (repository == null) throw new ArgumentNullException("repository");
            if (sessionManager == null) throw new ArgumentNullException("sessionManager");
            if (authService == null) throw new ArgumentNullException("authService");

            _repository = repository;
            _sessionManager = sessionManager;
            _authService = authService;
        }

        public IReadOnlyList<ReportDefinition> GetReportDefinitions()
        {
            return Definitions;
        }

        public ReportDefinition GetReportDefinition(ReportType reportType)
        {
            return Definitions.FirstOrDefault(d => d.Type == reportType);
        }

        public static string ValidateParameters(ReportParameters p)
        {
            if (p == null)
            {
                return "Rapor parametreleri geçersiz.";
            }

            if (p.StartDate.HasValue && p.EndDate.HasValue && p.StartDate.Value.Date > p.EndDate.Value.Date)
            {
                return "Başlangıç tarihi bitiş tarihinden sonra olamaz.";
            }

            if (p.MinPrice.HasValue && p.MinPrice.Value < 0m)
            {
                return "Minimum fiyat negatif olamaz.";
            }

            if (p.MaxPrice.HasValue && p.MaxPrice.Value < 0m)
            {
                return "Maksimum fiyat negatif olamaz.";
            }

            if (p.MinPrice.HasValue && p.MaxPrice.HasValue && p.MinPrice.Value > p.MaxPrice.Value)
            {
                return "Minimum fiyat maksimum fiyattan büyük olamaz.";
            }

            if (p.MinModelYear.HasValue && (p.MinModelYear.Value < 1900 || p.MinModelYear.Value > short.MaxValue))
            {
                return "Minimum model yılı geçerli aralıkta değil.";
            }

            if (p.MaxModelYear.HasValue && (p.MaxModelYear.Value < 1900 || p.MaxModelYear.Value > short.MaxValue))
            {
                return "Maksimum model yılı geçerli aralıkta değil.";
            }

            if (p.MinModelYear.HasValue && p.MaxModelYear.HasValue && p.MinModelYear.Value > p.MaxModelYear.Value)
            {
                return "Minimum model yılı maksimum model yılından büyük olamaz.";
            }

            if (p.MinListingCount.HasValue && p.MinListingCount.Value < 0)
            {
                return "Minimum ilan sayısı negatif olamaz.";
            }

            if (p.ResultLimit.HasValue && p.ResultLimit.Value <= 0)
            {
                return "Sonuç limiti pozitif bir tamsayı olmalıdır.";
            }

            return null;
        }

        public async Task<AdminReportOverviewReadResult> GetOverviewStatsAsync(
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new AdminReportOverviewReadResult
                {
                    IsSuccess = false,
                    SessionInvalidated = invalidated,
                    AccessDenied = denied,
                    ErrorMessage = guardError
                };
            }

            SessionContext adminSession = _sessionManager.CurrentSession;
            try
            {
                ReportOverviewStats stats = await _repository
                    .GetOverviewStatsAsync(adminSession.UserId, cancellationToken)
                    .ConfigureAwait(false);

                if (!_sessionManager.IsSessionActive(adminSession))
                {
                    return new AdminReportOverviewReadResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Oturumunuz sonlandırıldığı için özet istatistikler gösterilmedi."
                    };
                }

                return new AdminReportOverviewReadResult
                {
                    IsSuccess = true,
                    SessionId = adminSession.SessionId,
                    Stats = stats
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return new AdminReportOverviewReadResult
                {
                    IsSuccess = false,
                    AccessDenied = err.Category == DatabaseErrorCategory.InsufficientPrivilege,
                    ErrorMessage = err.UserMessage,
                    SessionId = adminSession.SessionId
                };
            }
        }

        public async Task<AdminReportFilterOptionsReadResult> GetFilterOptionsAsync(
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new AdminReportFilterOptionsReadResult
                {
                    IsSuccess = false,
                    SessionInvalidated = invalidated,
                    AccessDenied = denied,
                    ErrorMessage = guardError
                };
            }

            SessionContext adminSession = _sessionManager.CurrentSession;
            try
            {
                Tuple<List<VehicleBrandModel>, List<CityModel>> data = await _repository
                    .GetFilterOptionsAsync(adminSession.UserId, cancellationToken)
                    .ConfigureAwait(false);

                if (!_sessionManager.IsSessionActive(adminSession))
                {
                    return new AdminReportFilterOptionsReadResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Oturumunuz sonlandırıldığı için filtre seçenekleri yüklenmedi."
                    };
                }

                return new AdminReportFilterOptionsReadResult
                {
                    IsSuccess = true,
                    SessionId = adminSession.SessionId,
                    Brands = data.Item1,
                    Cities = data.Item2
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return new AdminReportFilterOptionsReadResult
                {
                    IsSuccess = false,
                    AccessDenied = err.Category == DatabaseErrorCategory.InsufficientPrivilege,
                    ErrorMessage = err.UserMessage,
                    SessionId = adminSession.SessionId
                };
            }
        }

        public async Task<AdminReportModelsByBrandReadResult> GetModelsByBrandAsync(
            int brandId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new AdminReportModelsByBrandReadResult
                {
                    IsSuccess = false,
                    SessionInvalidated = invalidated,
                    AccessDenied = denied,
                    ErrorMessage = guardError
                };
            }

            SessionContext adminSession = _sessionManager.CurrentSession;
            try
            {
                List<VehicleModelEntry> models = await _repository
                    .GetModelsByBrandAsync(adminSession.UserId, brandId, cancellationToken)
                    .ConfigureAwait(false);

                if (!_sessionManager.IsSessionActive(adminSession))
                {
                    return new AdminReportModelsByBrandReadResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Oturumunuz sonlandırıldığı için model listesi yüklenmedi."
                    };
                }

                return new AdminReportModelsByBrandReadResult
                {
                    IsSuccess = true,
                    SessionId = adminSession.SessionId,
                    Models = models
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return new AdminReportModelsByBrandReadResult
                {
                    IsSuccess = false,
                    AccessDenied = err.Category == DatabaseErrorCategory.InsufficientPrivilege,
                    ErrorMessage = err.UserMessage,
                    SessionId = adminSession.SessionId
                };
            }
        }

        public async Task<AdminReportExecutionResult> GenerateReportAsync(
            ReportParameters parameters,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            string paramError = ValidateParameters(parameters);
            if (paramError != null)
            {
                return new AdminReportExecutionResult
                {
                    IsSuccess = false,
                    ErrorMessage = paramError
                };
            }

            ReportDefinition def = GetReportDefinition(parameters.ReportType);
            if (def == null)
            {
                return new AdminReportExecutionResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Seçilen rapor türü tanınmadı."
                };
            }

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new AdminReportExecutionResult
                {
                    IsSuccess = false,
                    SessionInvalidated = invalidated,
                    AccessDenied = denied,
                    ErrorMessage = guardError
                };
            }

            SessionContext adminSession = _sessionManager.CurrentSession;
            try
            {
                ReportResult report = await _repository
                    .ExecuteReportAsync(adminSession.UserId, def, parameters, cancellationToken)
                    .ConfigureAwait(false);

                if (!_sessionManager.IsSessionActive(adminSession))
                {
                    return new AdminReportExecutionResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Oturumunuz sonlandırıldığı için rapor sonucu görüntülenmedi."
                    };
                }

                return new AdminReportExecutionResult
                {
                    IsSuccess = true,
                    SessionId = adminSession.SessionId,
                    Report = report
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return new AdminReportExecutionResult
                {
                    IsSuccess = false,
                    AccessDenied = err.Category == DatabaseErrorCategory.InsufficientPrivilege,
                    ErrorMessage = err.UserMessage,
                    SessionId = adminSession.SessionId
                };
            }
        }

        private async Task<bool> TryValidateActiveAdminAsync(CancellationToken cancellationToken)
        {
            SessionContext adminSession;
            try
            {
                adminSession = _sessionManager.RequireAdminSession();
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }

            UserRoleStatusSnapshot liveState = await _authService.ValidateCurrentSessionAsync(cancellationToken).ConfigureAwait(false);
            if (liveState == null ||
                liveState.Status != UserStatus.Active ||
                liveState.Role != UserRole.Admin ||
                !_sessionManager.IsSessionActive(adminSession))
            {
                return false;
            }

            return true;
        }

        private void ResolveGuardFailure(out bool sessionInvalidated, out bool accessDenied, out string errorMessage)
        {
            SessionContext current = _sessionManager.CurrentSession;
            if (current != null && current.IsAuthenticated && current.Role != UserRole.Admin)
            {
                sessionInvalidated = false;
                accessDenied = true;
                errorMessage = "Bu işlem yalnızca aktif yönetici hesapları için yetkilendirilmiştir.";
                return;
            }

            sessionInvalidated = true;
            accessDenied = false;
            errorMessage = "Yönetici oturumunuz artık geçerli değil. Lütfen tekrar giriş yapın.";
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
