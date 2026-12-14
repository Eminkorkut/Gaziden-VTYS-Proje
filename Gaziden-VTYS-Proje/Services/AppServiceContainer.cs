using System;
using System.Threading;
using Gaziden_VTYS_Proje.Config;
using Gaziden_VTYS_Proje.Data.Postgres;
using Gaziden_VTYS_Proje.Security;

namespace Gaziden_VTYS_Proje.Services
{
    /// <summary>
    /// Uygulamanın veri erişim ve güvenlik çekirdek bileşenlerini tek merkezden oluşturan sade composition root.
    /// Faz 6.2 kapsamında yalnızca altyapı bileşenlerini yönetir; domain servisleri Faz 6.3-6.5'te eklenecektir.
    /// </summary>
    public sealed class AppServiceContainer : IDisposable
    {
        private int _disposed;

        public DatabaseConfig DatabaseConfig { get; private set; }
        public DbConnectionFactory ConnectionFactory { get; private set; }
        public PasswordHasher PasswordHasher { get; private set; }

        public AppServiceContainer(DatabaseConfig databaseConfig)
        {
            if (databaseConfig == null)
            {
                throw new ArgumentNullException("databaseConfig");
            }

            DatabaseConfig = databaseConfig;
            ConnectionFactory = new DbConnectionFactory(databaseConfig);
            PasswordHasher = new PasswordHasher();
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
                // Deterministik kapatma sırası: önce NpgsqlDataSource havuzu serbest bırakılır
                if (ConnectionFactory != null)
                {
                    ConnectionFactory.Dispose();
                }
            }
        }
    }
}
