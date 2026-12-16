using System;
using System.Threading;
using Gaziden_VTYS_Proje.Config;
using Gaziden_VTYS_Proje.Data.Postgres;
using Gaziden_VTYS_Proje.Security;

namespace Gaziden_VTYS_Proje.Services
{
    /// <summary>
    /// Uygulamanın veri erişim, güvenlik ve kimlik doğrulama bileşenlerini tek merkezden oluşturan composition root.
    /// Tek bir NpgsqlDataSource (DbConnectionFactory) örneğini tüm repository ve servislerle paylaşır.
    /// </summary>
    public sealed class AppServiceContainer : IDisposable
    {
        private int _disposed;

        public DatabaseConfig DatabaseConfig { get; private set; }
        public DbConnectionFactory ConnectionFactory { get; private set; }
        public PasswordHasher PasswordHasher { get; private set; }
        public SessionManager SessionManager { get; private set; }
        public AuthRepository AuthRepository { get; private set; }
        public IAuthService AuthService { get; private set; }
        public CatalogRepository CatalogRepository { get; private set; }
        public CatalogService CatalogService { get; private set; }
        public ListingRepository ListingRepository { get; private set; }
        public FavoriteRepository FavoriteRepository { get; private set; }
        public ProfileRepository ProfileRepository { get; private set; }
        public AdminDashboardRepository AdminDashboardRepository { get; private set; }
        public AdminUserRepository AdminUserRepository { get; private set; }
        public AdminListingRepository AdminListingRepository { get; private set; }
        public AdminCatalogRepository AdminCatalogRepository { get; private set; }
        public AdminReportRepository AdminReportRepository { get; private set; }
        public ListingService ListingService { get; private set; }
        public FavoriteService FavoriteService { get; private set; }
        public ProfileService ProfileService { get; private set; }
        public AdminDashboardService AdminDashboardService { get; private set; }
        public AdminUserService AdminUserService { get; private set; }
        public AdminListingService AdminListingService { get; private set; }
        public AdminCatalogService AdminCatalogService { get; private set; }
        public AdminReportService AdminReportService { get; private set; }

        public AppServiceContainer(DatabaseConfig databaseConfig)
        {
            if (databaseConfig == null)
            {
                throw new ArgumentNullException("databaseConfig");
            }

            DatabaseConfig = databaseConfig;
            ConnectionFactory = new DbConnectionFactory(databaseConfig);
            PasswordHasher = new PasswordHasher();
            SessionManager = new SessionManager();
            AuthRepository = new AuthRepository(ConnectionFactory);
            AuthService = new AuthService(AuthRepository, PasswordHasher, SessionManager);
            CatalogRepository = new CatalogRepository(ConnectionFactory);
            CatalogService = new CatalogService(CatalogRepository, SessionManager);
            ListingRepository = new ListingRepository(ConnectionFactory);
            FavoriteRepository = new FavoriteRepository(ConnectionFactory);
            ProfileRepository = new ProfileRepository(ConnectionFactory);
            AdminDashboardRepository = new AdminDashboardRepository(ConnectionFactory);
            AdminUserRepository = new AdminUserRepository(ConnectionFactory);
            AdminListingRepository = new AdminListingRepository(ConnectionFactory);
            AdminCatalogRepository = new AdminCatalogRepository(ConnectionFactory);
            AdminReportRepository = new AdminReportRepository(ConnectionFactory);
            ListingService = new ListingService(ListingRepository, FavoriteRepository, SessionManager, AuthService);
            FavoriteService = new FavoriteService(FavoriteRepository, SessionManager, AuthService);
            ProfileService = new ProfileService(ProfileRepository, SessionManager, AuthService);
            AdminDashboardService = new AdminDashboardService(AdminDashboardRepository, SessionManager, AuthService);
            AdminUserService = new AdminUserService(AdminUserRepository, PasswordHasher, SessionManager, AuthService);
            AdminListingService = new AdminListingService(AdminListingRepository, SessionManager, AuthService);
            AdminCatalogService = new AdminCatalogService(AdminCatalogRepository, SessionManager, AuthService);
            AdminReportService = new AdminReportService(AdminReportRepository, SessionManager, AuthService);
        }

        /// <summary>
        /// Ortam değişkeninden (GAZIDEN_DB_CONN) yapılandırmayı yükleyerek çekirdek kapsayıcıyı başlatır.
        /// </summary>
        public static AppServiceContainer CreateFromEnvironment()
        {
            DatabaseConfig config = DatabaseConfig.LoadFromEnvironment();
            return new AppServiceContainer(config);
        }

        /// <summary>
        /// PostgreSQL / Npgsql hatalarını merkezi olarak kullanıcı mesajına çevirir.
        /// </summary>
        public DatabaseErrorInfo TranslateDatabaseError(Exception exception)
        {
            return PostgresErrorTranslator.Translate(exception);
        }

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 0)
            {
                if (SessionManager != null)
                {
                    SessionManager.EndSession();
                }

                if (ConnectionFactory != null)
                {
                    ConnectionFactory.Dispose();
                }
            }
        }
    }
}
