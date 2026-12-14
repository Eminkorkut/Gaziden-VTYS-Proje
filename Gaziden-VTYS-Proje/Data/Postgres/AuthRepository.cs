using System;
using System.Threading;
using System.Threading.Tasks;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.Models.Auth;
using Npgsql;
using NpgsqlTypes;

namespace Gaziden_VTYS_Proje.Data.Postgres
{
    /// <summary>
    /// PostgreSQL users tablosu üzerinde yalnızca kimlik doğrulama, kayıt, rol/durum kontrolü
    /// ve parola güncelleme sorgularını yürütür.
    /// </summary>
    public sealed class AuthRepository
    {
        public const string SeedPasswordPlaceholder = "!PHASE4_SEED_PLACEHOLDER_NOT_FOR_AUTH!";

        private readonly DbConnectionFactory _connectionFactory;

        public AuthRepository(DbConnectionFactory connectionFactory)
        {
            if (connectionFactory == null)
            {
                throw new ArgumentNullException("connectionFactory");
            }

            _connectionFactory = connectionFactory;
        }

        /// <summary>
        /// E-posta adresine göre (uidx_users_email_lower ile uyumlu LOWER(BTRIM(email))) kullanıcı kaydını getirir.
        /// </summary>
        internal async Task<AuthUserRecord> GetByEmailAsync(string email, CancellationToken cancellationToken = default(CancellationToken))
        {
            const string sql = @"
                SELECT user_id, first_name, last_name, email, phone, role, status, password_hash
                FROM users
                WHERE LOWER(BTRIM(email)) = LOWER(BTRIM(@email))
                LIMIT 1;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql))
            {
                cmd.Parameters.Add("@email", NpgsqlDbType.Varchar, 254).Value = email ?? string.Empty;

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    if (!await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        return null;
                    }

                    return new AuthUserRecord
                    {
                        UserId = reader.GetInt32(0),
                        FirstName = reader.GetString(1),
                        LastName = reader.GetString(2),
                        Email = reader.GetString(3),
                        Phone = reader.GetString(4),
                        Role = ParseUserRole(reader.GetString(5)),
                        Status = ParseUserStatus(reader.GetString(6)),
                        PasswordHash = reader.GetString(7)
                    };
                }
            }
        }

        /// <summary>
        /// Yeni standart kullanıcı (role = 'User', status = 'Active') oluşturur ve üretilen user_id değerini döndürür.
        /// </summary>
        public async Task<int> CreateStandardUserAsync(
            string firstName,
            string lastName,
            string email,
            string normalizedPhone,
            string passwordHash,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            const string sql = @"
                INSERT INTO users (first_name, last_name, email, phone, password_hash, role, status)
                VALUES (@first_name, @last_name, @email, @phone, @password_hash, 'User', 'Active')
                RETURNING user_id;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql))
            {
                cmd.Parameters.Add("@first_name", NpgsqlDbType.Varchar, 50).Value = firstName;
                cmd.Parameters.Add("@last_name", NpgsqlDbType.Varchar, 50).Value = lastName;
                cmd.Parameters.Add("@email", NpgsqlDbType.Varchar, 254).Value = email;
                cmd.Parameters.Add("@phone", NpgsqlDbType.Varchar, 20).Value = normalizedPhone;
                cmd.Parameters.Add("@password_hash", NpgsqlDbType.Text).Value = passwordHash;

                object scalar = await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
                return Convert.ToInt32(scalar);
            }
        }

        /// <summary>
        /// Kullanıcının güncel rol ve hesap durumunu doğrudan PostgreSQL'den okur.
        /// </summary>
        public async Task<UserRoleStatusSnapshot> GetCurrentRoleAndStatusAsync(
            int userId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            const string sql = @"
                SELECT user_id, role, status
                FROM users
                WHERE user_id = @user_id;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql))
            {
                cmd.Parameters.Add("@user_id", NpgsqlDbType.Integer).Value = userId;

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    if (!await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        return null;
                    }

                    return new UserRoleStatusSnapshot
                    {
                        UserId = reader.GetInt32(0),
                        Role = ParseUserRole(reader.GetString(1)),
                        Status = ParseUserStatus(reader.GetString(2))
                    };
                }
            }
        }

        /// <summary>
        /// Parola değiştirme doğrulaması için kullanıcının mevcut parola hash ve durumunu getirir.
        /// </summary>
        internal async Task<AuthUserRecord> GetPasswordStateByUserIdAsync(
            int userId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            const string sql = @"
                SELECT user_id, role, status, password_hash
                FROM users
                WHERE user_id = @user_id;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql))
            {
                cmd.Parameters.Add("@user_id", NpgsqlDbType.Integer).Value = userId;

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    if (!await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        return null;
                    }

                    return new AuthUserRecord
                    {
                        UserId = reader.GetInt32(0),
                        Role = ParseUserRole(reader.GetString(1)),
                        Status = ParseUserStatus(reader.GetString(2)),
                        PasswordHash = reader.GetString(3)
                    };
                }
            }
        }

        /// <summary>
        /// Eşzamanlı parola değişikliklerinin birbirini ezmesini önlemek için mevcut password_hash
        /// eşleşmesiyle atomik koşullu UPDATE gerçekleştirir.
        /// </summary>
        public async Task<bool> UpdatePasswordHashAtomicAsync(
            int userId,
            string expectedCurrentPasswordHash,
            string newPasswordHash,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            const string sql = @"
                UPDATE users
                SET password_hash = @new_password_hash
                WHERE user_id = @user_id
                  AND status = 'Active'
                  AND password_hash = @expected_password_hash;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql))
            {
                cmd.Parameters.Add("@new_password_hash", NpgsqlDbType.Text).Value = newPasswordHash;
                cmd.Parameters.Add("@user_id", NpgsqlDbType.Integer).Value = userId;
                cmd.Parameters.Add("@expected_password_hash", NpgsqlDbType.Text).Value = expectedCurrentPasswordHash;

                int affected = await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
                return affected == 1;
            }
        }

        /// <summary>
        /// YALNIZCA Faz 4 seed placeholder (!PHASE4_SEED_PLACEHOLDER_NOT_FOR_AUTH!) taşıyan
        /// geliştirme hesaplarına ilk parola hash'ini atar. Gerçek kullanıcı parolalarını asla değiştirmez.
        /// </summary>
        public async Task<bool> ProvisionSeedPasswordAsync(
            string email,
            string newPasswordHash,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            const string sql = @"
                UPDATE users
                SET password_hash = @new_password_hash
                WHERE LOWER(BTRIM(email)) = LOWER(BTRIM(@email))
                  AND password_hash = @seed_placeholder;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql))
            {
                cmd.Parameters.Add("@new_password_hash", NpgsqlDbType.Text).Value = newPasswordHash;
                cmd.Parameters.Add("@email", NpgsqlDbType.Varchar, 254).Value = email ?? string.Empty;
                cmd.Parameters.Add("@seed_placeholder", NpgsqlDbType.Text).Value = SeedPasswordPlaceholder;

                int affected = await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
                return affected == 1;
            }
        }

        /// <summary>
        /// Seed parola hazırlama akışı için tamamen salt okunur PostgreSQL tanılaması çalıştırır.
        /// Gerçek UPDATE yürütmez; mevcut UPDATE sorgusundaki birebir aynı parametre tipleriyle
        /// e-posta ve placeholder eşleşme sayılarını raporlar.
        /// </summary>
        public async Task<SeedProvisioningDiagnosticInfo> DiagnoseSeedProvisioningAsync(
            string email,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            const string identitySql = @"
                SELECT
                    current_database(),
                    current_user,
                    COALESCE(current_schema(), '(null)'),
                    current_setting('search_path'),
                    COALESCE(inet_server_port(), 0);";

            const string emailOnlyCountSql = @"
                SELECT COUNT(*)
                FROM users
                WHERE LOWER(BTRIM(email)) = LOWER(BTRIM(@email));";

            const string emailAndPlaceholderCountSql = @"
                SELECT COUNT(*)
                FROM users
                WHERE LOWER(BTRIM(email)) = LOWER(BTRIM(@email))
                  AND password_hash = @seed_placeholder;";

            SeedProvisioningDiagnosticInfo info = new SeedProvisioningDiagnosticInfo();

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            {
                using (NpgsqlCommand idCmd = _connectionFactory.CreateCommand(conn, identitySql))
                using (NpgsqlDataReader reader = await idCmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        info.DatabaseName = reader.GetString(0);
                        info.CurrentUser = reader.GetString(1);
                        info.CurrentSchema = reader.GetString(2);
                        info.SearchPath = reader.GetString(3);
                        info.ServerPort = reader.GetInt32(4);
                    }
                }

                using (NpgsqlCommand emailCmd = _connectionFactory.CreateCommand(conn, emailOnlyCountSql))
                {
                    emailCmd.Parameters.Add("@email", NpgsqlDbType.Varchar, 254).Value = email ?? string.Empty;
                    object scalar = await emailCmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
                    info.EmailMatchCount = Convert.ToInt64(scalar);
                }

                using (NpgsqlCommand bothCmd = _connectionFactory.CreateCommand(conn, emailAndPlaceholderCountSql))
                {
                    bothCmd.Parameters.Add("@email", NpgsqlDbType.Varchar, 254).Value = email ?? string.Empty;
                    bothCmd.Parameters.Add("@seed_placeholder", NpgsqlDbType.Text).Value = SeedPasswordPlaceholder;
                    object scalar = await bothCmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
                    info.EmailAndPlaceholderMatchCount = Convert.ToInt64(scalar);
                }
            }

            return info;
        }

        private static UserRole ParseUserRole(string rawRole)
        {
            if (string.Equals(rawRole, "Admin", StringComparison.Ordinal))
            {
                return UserRole.Admin;
            }

            if (string.Equals(rawRole, "User", StringComparison.Ordinal))
            {
                return UserRole.User;
            }

            throw new InvalidOperationException("Veri tabanından geçersiz kullanıcı rolü okundu.");
        }

        private static UserStatus ParseUserStatus(string rawStatus)
        {
            if (string.Equals(rawStatus, "Active", StringComparison.Ordinal))
            {
                return UserStatus.Active;
            }

            if (string.Equals(rawStatus, "Inactive", StringComparison.Ordinal))
            {
                return UserStatus.Inactive;
            }

            throw new InvalidOperationException("Veri tabanından geçersiz kullanıcı durumu okundu.");
        }
    }

    /// <summary>
    /// Seed parola hazırlama salt okunur tanılama sonucu (parola, hash veya bağlantı dizesi içermez).
    /// </summary>
    public sealed class SeedProvisioningDiagnosticInfo
    {
        public string DatabaseName { get; set; }
        public string CurrentUser { get; set; }
        public string CurrentSchema { get; set; }
        public string SearchPath { get; set; }
        public int ServerPort { get; set; }
        public long EmailMatchCount { get; set; }
        public long EmailAndPlaceholderMatchCount { get; set; }
    }
}
