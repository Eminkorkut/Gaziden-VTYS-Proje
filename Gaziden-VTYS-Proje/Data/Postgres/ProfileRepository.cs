using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using Gaziden_VTYS_Proje.Models;
using Npgsql;
using NpgsqlTypes;

namespace Gaziden_VTYS_Proje.Data.Postgres
{
    /// <summary>
    /// PostgreSQL public.users ve public.vw_user_listing_statistics nesneleri üzerinden
    /// standart kullanıcı profil okuma, istatistik okuma ve kişisel bilgi güncelleme işlemlerini yürütür.
    /// password_hash sütunu bu repository içerisinde kesinlikle okunmaz veya değiştirilmez.
    /// </summary>
    public sealed class ProfileRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public ProfileRepository(DbConnectionFactory connectionFactory)
        {
            if (connectionFactory == null)
            {
                throw new ArgumentNullException("connectionFactory");
            }

            _connectionFactory = connectionFactory;
        }

        /// <summary>
        /// Hedef kullanıcıya ait profil bilgilerini password_hash olmadan okur.
        /// </summary>
        public async Task<UserProfileModel> GetUserProfileAsync(
            int userId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (userId <= 0)
            {
                return null;
            }

            const string sql = @"
                SELECT
                    u.user_id,
                    u.first_name,
                    u.last_name,
                    u.email,
                    u.phone,
                    u.role,
                    u.status,
                    u.created_at,
                    u.updated_at
                FROM public.users u
                WHERE u.user_id = @user_id;";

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

                    return MapProfileRow(reader);
                }
            }
        }

        /// <summary>
        /// Kullanıcının ilan ve favori istatistiklerini public.vw_user_listing_statistics üzerinden okur.
        /// </summary>
        public async Task<UserProfileStatistics> GetUserStatisticsAsync(
            int userId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (userId <= 0)
            {
                return null;
            }

            const string sql = @"
                SELECT
                    s.user_id,
                    s.total_listings,
                    s.active_listings,
                    s.inactive_listings,
                    s.sold_listings,
                    s.restricted_listings,
                    s.visible_listings,
                    s.favorite_count
                FROM public.vw_user_listing_statistics s
                WHERE s.user_id = @user_id;";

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

                    return new UserProfileStatistics
                    {
                        UserId = reader.GetInt32(0),
                        TotalListings = reader.GetInt64(1),
                        ActiveListings = reader.GetInt64(2),
                        InactiveListings = reader.GetInt64(3),
                        SoldListings = reader.GetInt64(4),
                        RestrictedListings = reader.GetInt64(5),
                        VisibleListings = reader.GetInt64(6),
                        FavoriteCount = reader.GetInt64(7)
                    };
                }
            }
        }

        /// <summary>
        /// Yalnızca aktif standart kullanıcının (role = 'User', status = 'Active')
        /// first_name, last_name, email ve phone alanlarını günceller ve RETURNING ile güncel kaydı döndürür.
        /// created_at ve updated_at alanlarına dokunulmaz (updated_at mevcut trigger tarafından yönetilir).
        /// </summary>
        public async Task<ProfileUpdateDbResult> UpdateUserProfileAsync(
            int userId,
            string firstName,
            string lastName,
            string email,
            string normalizedPhone,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (userId <= 0)
            {
                throw new ArgumentOutOfRangeException("userId");
            }

            const string sql = @"
                UPDATE public.users
                SET
                    first_name = @first_name,
                    last_name = @last_name,
                    email = @email,
                    phone = @phone
                WHERE user_id = @user_id
                  AND status = 'Active'
                  AND role = 'User'
                RETURNING
                    user_id,
                    first_name,
                    last_name,
                    email,
                    phone,
                    role,
                    status,
                    created_at,
                    updated_at;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                bool committed = false;
                try
                {
                    UserProfileModel updatedProfile = null;
                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
                    {
                        cmd.Parameters.Add("@first_name", NpgsqlDbType.Varchar, 50).Value = firstName;
                        cmd.Parameters.Add("@last_name", NpgsqlDbType.Varchar, 50).Value = lastName;
                        cmd.Parameters.Add("@email", NpgsqlDbType.Varchar, 254).Value = email;
                        cmd.Parameters.Add("@phone", NpgsqlDbType.Varchar, 20).Value = normalizedPhone;
                        cmd.Parameters.Add("@user_id", NpgsqlDbType.Integer).Value = userId;

                        using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                        {
                            if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                            {
                                updatedProfile = MapProfileRow(reader);
                            }
                        }
                    }

                    if (updatedProfile == null)
                    {
                        await tx.RollbackAsync(CancellationToken.None).ConfigureAwait(false);
                        committed = true;
                        return new ProfileUpdateDbResult
                        {
                            Updated = false,
                            IsCommitOutcomeUncertain = false,
                            UpdatedProfile = null
                        };
                    }

                    try
                    {
                        await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                        committed = true;
                    }
                    catch (Exception)
                    {
                        return new ProfileUpdateDbResult
                        {
                            Updated = false,
                            IsCommitOutcomeUncertain = true,
                            UpdatedProfile = null
                        };
                    }

                    return new ProfileUpdateDbResult
                    {
                        Updated = true,
                        IsCommitOutcomeUncertain = false,
                        UpdatedProfile = updatedProfile
                    };
                }
                finally
                {
                    if (!committed)
                    {
                        try
                        {
                            await tx.RollbackAsync(CancellationToken.None).ConfigureAwait(false);
                        }
                        catch
                        {
                        }
                    }
                }
            }
        }

        private static UserProfileModel MapProfileRow(NpgsqlDataReader reader)
        {
            DateTimeOffset createdAtOffset = reader.GetFieldValue<DateTimeOffset>(7);
            DateTimeOffset? updatedAtOffset = reader.IsDBNull(8)
                ? (DateTimeOffset?)null
                : reader.GetFieldValue<DateTimeOffset>(8);

            return new UserProfileModel
            {
                UserId = reader.GetInt32(0),
                FirstName = reader.GetString(1),
                LastName = reader.GetString(2),
                Email = reader.GetString(3),
                Phone = reader.GetString(4),
                Role = ParseUserRole(reader.GetString(5)),
                Status = ParseUserStatus(reader.GetString(6)),
                CreatedAt = createdAtOffset.UtcDateTime,
                UpdatedAt = updatedAtOffset.HasValue ? updatedAtOffset.Value.UtcDateTime : (DateTime?)null
            };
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
}
