using System;
using System.Configuration;
using Npgsql;

namespace Gaziden_VTYS_Proje.Config
{
    /// <summary>
    /// Gaziden PostgreSQL bağlantı ayarlarını tek merkezden yükleyen ve doğrulayan yapılandırma sınıfıdır.
    /// Öncelikle GAZIDEN_DB_CONN ortam değişkenini okur; gizli olmayan varsayılanları App.config'den alır.
    /// Parola asla sabit kodlanmaz, loglanmaz ve postgres superuser hesabına otomatik düşülmez.
    /// </summary>
    public sealed class DatabaseConfig
    {
        public const string ConnectionStringEnvVar = "GAZIDEN_DB_CONN";
        public const string DefaultHost = "localhost";
        public const int DefaultPort = 5432;
        public const string DefaultDatabase = "gaziden_db";
        public const string DefaultApplicationRole = "gaziden_app";
        public const int DefaultConnectionTimeoutSeconds = 15;
        public const int DefaultCommandTimeoutSeconds = 30;
        public const int DefaultMinPoolSize = 0;
        public const int DefaultMaxPoolSize = 20;

        private readonly string _validatedConnectionString;

        public string Host { get; private set; }
        public int Port { get; private set; }
        public string Database { get; private set; }
        public string Username { get; private set; }
        public int ConnectionTimeoutSeconds { get; private set; }
        public int CommandTimeoutSeconds { get; private set; }
        public bool PoolingEnabled { get; private set; }
        public int MinPoolSize { get; private set; }
        public int MaxPoolSize { get; private set; }

        private DatabaseConfig(
            string validatedConnectionString,
            string host,
            int port,
            string database,
            string username,
            int connectionTimeoutSeconds,
            int commandTimeoutSeconds,
            bool poolingEnabled,
            int minPoolSize,
            int maxPoolSize)
        {
            _validatedConnectionString = validatedConnectionString;
            Host = host;
            Port = port;
            Database = database;
            Username = username;
            ConnectionTimeoutSeconds = connectionTimeoutSeconds;
            CommandTimeoutSeconds = commandTimeoutSeconds;
            PoolingEnabled = poolingEnabled;
            MinPoolSize = minPoolSize;
            MaxPoolSize = maxPoolSize;
        }

        /// <summary>
        /// Ortam değişkeninden (GAZIDEN_DB_CONN) ve gizli olmayan App.config ayarlarından yapılandırma yükler.
        /// </summary>
        public static DatabaseConfig LoadFromEnvironment(bool allowSuperuserRole = false)
        {
            string envConnectionString = Environment.GetEnvironmentVariable(ConnectionStringEnvVar);
            return FromConnectionString(envConnectionString, allowSuperuserRole);
        }

        /// <summary>
        /// Verilen bağlantı dizesini NpgsqlConnectionStringBuilder ile doğrular ve gizli olmayan varsayılanları uygular.
        /// </summary>
        public static DatabaseConfig FromConnectionString(string rawConnectionString, bool allowSuperuserRole = false)
        {
            if (string.IsNullOrWhiteSpace(rawConnectionString))
            {
                throw new InvalidOperationException(
                    "Veri tabanı bağlantı yapılandırması bulunamadı. Lütfen " + ConnectionStringEnvVar +
                    " ortam değişkenini geçerli bir PostgreSQL bağlantı dizesi ile tanımlayın.");
            }

            NpgsqlConnectionStringBuilder builder;
            try
            {
                builder = new NpgsqlConnectionStringBuilder(rawConnectionString);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    "Veri tabanı bağlantı dizesi geçersiz biçimde. Bağlantı parametrelerini kontrol edin.", ex);
            }

            // Gizli olmayan varsayılanları yalnızca bağlantı dizesinde belirtilmemişse App.config üzerinden tamamla
            if (string.IsNullOrWhiteSpace(builder.Host))
            {
                builder.Host = ReadAppSetting("Database:Host", DefaultHost);
            }

            if (builder.Port <= 0)
            {
                builder.Port = ReadIntAppSetting("Database:Port", DefaultPort);
            }

            if (string.IsNullOrWhiteSpace(builder.Database))
            {
                builder.Database = ReadAppSetting("Database:Name", DefaultDatabase);
            }

            if (string.IsNullOrWhiteSpace(builder.Username))
            {
                builder.Username = ReadAppSetting("Database:ApplicationRole", DefaultApplicationRole);
            }

            if (!allowSuperuserRole &&
                string.Equals(builder.Username.Trim(), "postgres", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Güvenlik gereği uygulama bağlantısında 'postgres' superuser hesabı kullanılamaz. " +
                    "Lütfen minimum yetkili '" + DefaultApplicationRole + "' rolünü kullanın.");
            }

            if (string.IsNullOrWhiteSpace(builder.Password))
            {
                throw new InvalidOperationException(
                    "Veri tabanı bağlantı dizesinde parola eksik. Parolayı yalnızca " + ConnectionStringEnvVar +
                    " ortam değişkeni üzerinden sağlayın.");
            }

            if (builder.Port < 1 || builder.Port > 65535)
            {
                throw new InvalidOperationException("PostgreSQL port numarası 1 ile 65535 arasında olmalıdır.");
            }

            int connTimeout = builder.Timeout > 0
                ? builder.Timeout
                : ReadIntAppSetting("Database:ConnectionTimeoutSeconds", DefaultConnectionTimeoutSeconds);
            int cmdTimeout = builder.CommandTimeout > 0
                ? builder.CommandTimeout
                : ReadIntAppSetting("Database:CommandTimeoutSeconds", DefaultCommandTimeoutSeconds);

            builder.Timeout = connTimeout;
            builder.CommandTimeout = cmdTimeout;
            builder.Pooling = true;

            if (builder.MaxPoolSize <= 0)
            {
                builder.MaxPoolSize = DefaultMaxPoolSize;
            }

            if (builder.MinPoolSize < 0)
            {
                builder.MinPoolSize = DefaultMinPoolSize;
            }

            if (builder.MinPoolSize > builder.MaxPoolSize)
            {
                throw new InvalidOperationException("MinPoolSize değeri MaxPoolSize değerinden büyük olamaz.");
            }

            return new DatabaseConfig(
                builder.ConnectionString,
                builder.Host,
                builder.Port,
                builder.Database,
                builder.Username,
                builder.Timeout,
                builder.CommandTimeout,
                builder.Pooling,
                builder.MinPoolSize,
                builder.MaxPoolSize);
        }

        /// <summary>
        /// Yalnızca dahili veri erişim katmanının NpgsqlDataSource oluşturması için bağlantı dizesini döndürür.
        /// </summary>
        internal string GetConnectionString()
        {
            return _validatedConnectionString;
        }

        /// <summary>
        /// Parola içermeyen güvenli özet metin döndürür (log veya tanılama için güvenlidir).
        /// </summary>
        public string ToSafeSummary()
        {
            return string.Format(
                "Host={0}; Port={1}; Database={2}; Username={3}; Pooling={4}; Timeout={5}s; CommandTimeout={6}s",
                Host,
                Port,
                Database,
                Username,
                PoolingEnabled,
                ConnectionTimeoutSeconds,
                CommandTimeoutSeconds);
        }

        public override string ToString()
        {
            return ToSafeSummary();
        }

        private static string ReadAppSetting(string key, string fallback)
        {
            try
            {
                string value = ConfigurationManager.AppSettings[key];
                return string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
            }
            catch
            {
                return fallback;
            }
        }

        private static int ReadIntAppSetting(string key, int fallback)
        {
            string raw = ReadAppSetting(key, null);
            int parsed;
            if (!string.IsNullOrWhiteSpace(raw) && int.TryParse(raw, out parsed) && parsed > 0)
            {
                return parsed;
            }

            return fallback;
        }
    }
}
