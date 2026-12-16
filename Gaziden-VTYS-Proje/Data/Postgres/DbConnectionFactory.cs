using System;
using System.Threading;
using System.Threading.Tasks;
using Gaziden_VTYS_Proje.Config;
using Npgsql;

namespace Gaziden_VTYS_Proje.Data.Postgres
{
    /// <summary>
    /// Manuel PostgreSQL bağlantı smoke testinin yapılandırılmış sonucudur.
    /// </summary>
    public sealed class DbSmokeTestResult
    {
        public bool IsSuccess { get; set; }
        public string DatabaseName { get; set; }
        public string CurrentUser { get; set; }
        public string ServerVersion { get; set; }
        public string TransactionIsolation { get; set; }
        public int SelectOneResult { get; set; }
        public long VisibleListingsCount { get; set; }
        public string ErrorMessage { get; set; }
    }

    /// <summary>
    /// Uygulama yaşam döngüsü boyunca tek bir thread-safe NpgsqlDataSource örneği yönetir
    /// ve her işlem için kısa ömürlü, havuzlanmış (pooled) bağlantılar açar.
    /// </summary>
    public sealed class DbConnectionFactory : IDisposable
    {
        private readonly DatabaseConfig _config;
        private readonly NpgsqlDataSource _dataSource;
        private int _disposed;

        public DatabaseConfig Config
        {
            get { return _config; }
        }

        public DbConnectionFactory(DatabaseConfig config)
        {
            if (config == null)
            {
                throw new ArgumentNullException("config");
            }

            _config = config;

            NpgsqlDataSourceBuilder dataSourceBuilder = new NpgsqlDataSourceBuilder(config.GetConnectionString());
            _dataSource = dataSourceBuilder.Build();
        }

        /// <summary>
        /// Havuzdan yeni bir kısa ömürlü PostgreSQL bağlantısı açar.
        /// Çağıran kod bağlantıyı using bloğu ile kapatmalıdır.
        /// </summary>
        public async Task<NpgsqlConnection> OpenConnectionAsync(CancellationToken cancellationToken = default(CancellationToken))
        {
            ThrowIfDisposed();
            return await _dataSource.OpenConnectionAsync(cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Bağlantı havuzundan açılmış yeni bir bağlantı üzerinde varsayılan CommandTimeout ile NpgsqlCommand oluşturur.
        /// </summary>
        public NpgsqlCommand CreateCommand(NpgsqlConnection connection, string commandText, NpgsqlTransaction transaction = null)
        {
            ThrowIfDisposed();

            if (connection == null)
            {
                throw new ArgumentNullException("connection");
            }

            NpgsqlCommand command = connection.CreateCommand();
            command.CommandText = commandText;
            command.CommandTimeout = _config.CommandTimeoutSeconds;
            if (transaction != null)
            {
                command.Transaction = transaction;
            }

            return command;
        }

        /// <summary>
        /// Kullanıcının canlı PostgreSQL 18.1 bağlantısını doğrulamak için çalıştırabileceği salt okunur smoke test.
        /// İsteğe bağlı checkpointCallback ile her aşama gerçek yürütme noktasında raporlanır.
        /// </summary>
        public async Task<DbSmokeTestResult> RunSmokeTestAsync(
            Action<string> checkpointCallback = null,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            ThrowIfDisposed();

            DbSmokeTestResult result = new DbSmokeTestResult();
            try
            {
                ReportCheckpoint(checkpointCallback, "CHECKPOINT 3: Database connection opening");
                using (NpgsqlConnection conn = await OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
                {
                    ReportCheckpoint(checkpointCallback, "CHECKPOINT 4: PostgreSQL connection established");

                    using (NpgsqlCommand idCmd = CreateCommand(
                        conn,
                        "SELECT current_database(), current_user, version(), current_setting('transaction_isolation');"))
                    {
                        using (NpgsqlDataReader reader = await idCmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                        {
                            if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                            {
                                result.DatabaseName = reader.GetString(0);
                                result.CurrentUser = reader.GetString(1);
                                result.ServerVersion = reader.GetString(2);
                                result.TransactionIsolation = reader.GetString(3);
                            }
                        }
                    }
                    ReportCheckpoint(checkpointCallback, "CHECKPOINT 5: Database identity verification");

                    using (NpgsqlCommand pingCmd = CreateCommand(conn, "SELECT 1;"))
                    {
                        object pingScalar = await pingCmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
                        result.SelectOneResult = Convert.ToInt32(pingScalar);
                    }
                    ReportCheckpoint(checkpointCallback, "CHECKPOINT 6: SELECT 1 verification");

                    using (NpgsqlCommand viewCmd = CreateCommand(conn, "SELECT COUNT(*) FROM vw_visible_listings;"))
                    {
                        object scalar = await viewCmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
                        result.VisibleListingsCount = Convert.ToInt64(scalar);
                    }
                    ReportCheckpoint(checkpointCallback, "CHECKPOINT 7: View query verification");
                }

                string expectedDatabase = _config.Database;
                result.IsSuccess =
                    !string.IsNullOrWhiteSpace(expectedDatabase) &&
                    string.Equals(result.DatabaseName, expectedDatabase, StringComparison.Ordinal) &&
                    string.Equals(result.CurrentUser, DatabaseConfig.DefaultApplicationRole, StringComparison.Ordinal) &&
                    result.SelectOneResult == 1 &&
                    string.Equals(result.TransactionIsolation, "read committed", StringComparison.OrdinalIgnoreCase);

                if (!result.IsSuccess && string.IsNullOrEmpty(result.ErrorMessage))
                {
                    result.ErrorMessage = "Bağlantı açıldı ancak beklenen veritabanı/rol/izolasyon koşulları tam eşleşmedi.";
                }
            }
            catch (Exception ex)
            {
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                result.IsSuccess = false;
                result.ErrorMessage = err.UserMessage;
            }

            return result;
        }

        private static void ReportCheckpoint(Action<string> callback, string message)
        {
            if (callback != null)
            {
                callback(message);
            }
        }

        private void ThrowIfDisposed()
        {
            if (Volatile.Read(ref _disposed) != 0)
            {
                throw new ObjectDisposedException("DbConnectionFactory");
            }
        }

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 0)
            {
                _dataSource.Dispose();
            }
        }
    }
}
