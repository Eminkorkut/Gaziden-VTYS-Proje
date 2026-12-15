using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using Gaziden_VTYS_Proje.Models;
using Npgsql;
using NpgsqlTypes;

namespace Gaziden_VTYS_Proje.Data.Postgres
{
    /// <summary>
    /// Yönetici Dashboard ekranı için gerekli dört veri grubunu (sayaçlar, top-5 aktif marka,
    /// son 5 ilan, son 5 kullanıcı) tek PostgreSQL bağlantısı ve tutarlı RepeatableRead snapshot
    /// üzerinden salt okunur olarak çeker. password_hash ve BYTEA verileri kesinlikle okunmaz.
    /// </summary>
    public sealed class AdminDashboardRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public AdminDashboardRepository(DbConnectionFactory connectionFactory)
        {
            if (connectionFactory == null)
            {
                throw new ArgumentNullException("connectionFactory");
            }

            _connectionFactory = connectionFactory;
        }

        /// <summary>
        /// Dashboard verilerini tek bağlantı ve RepeatableRead transaction snapshot'ında okur.
        /// actingAdminUserId verilmişse aynı transaction içinde fn_assert_active_admin doğrulanır.
        /// </summary>
        public async Task<AdminDashboardData> GetDashboardDataAsync(
            int? actingAdminUserId = null,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            const string assertAdminSql = "SELECT public.fn_assert_active_admin(@admin_user_id);";

            const string countersSql = @"
                SELECT
                    (SELECT COUNT(*)::BIGINT FROM public.users) AS total_users,
                    (SELECT COUNT(*)::BIGINT FROM public.listings) AS total_listings,
                    (SELECT COUNT(*)::BIGINT FROM public.listings WHERE status = 'Active') AS active_listings,
                    (SELECT COUNT(*)::BIGINT FROM public.listings WHERE status = 'Inactive') AS inactive_listings,
                    (SELECT COUNT(*)::BIGINT FROM public.listings WHERE status = 'Sold') AS sold_listings,
                    (SELECT COUNT(*)::BIGINT FROM public.favorites) AS total_favorites,
                    (SELECT COUNT(*)::BIGINT FROM public.vw_visible_listings) AS visible_listings;";

            const string topBrandsSql = @"
                SELECT
                    b.brand_id,
                    b.name AS brand_name,
                    COUNT(l.listing_id)::BIGINT AS active_count
                FROM public.listings l
                INNER JOIN public.vehicles v ON v.vehicle_id = l.vehicle_id
                INNER JOIN public.vehicle_models vm ON vm.model_id = v.model_id
                INNER JOIN public.brands b ON b.brand_id = vm.brand_id
                WHERE l.status = 'Active'
                GROUP BY b.brand_id, b.name
                ORDER BY active_count DESC, b.name ASC, b.brand_id ASC
                LIMIT 5;";

            const string recentListingsSql = @"
                SELECT
                    d.listing_id,
                    d.title,
                    d.seller_full_name,
                    d.price,
                    d.created_at,
                    d.status,
                    d.moderation_status,
                    d.is_publicly_visible
                FROM public.vw_listing_details d
                ORDER BY d.created_at DESC, d.listing_id DESC
                LIMIT 5;";

            const string recentUsersSql = @"
                SELECT
                    u.user_id,
                    u.first_name,
                    u.last_name,
                    u.email,
                    u.role,
                    u.status,
                    u.created_at
                FROM public.users u
                ORDER BY u.created_at DESC, u.user_id DESC
                LIMIT 5;";

            AdminDashboardData data = new AdminDashboardData();

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.RepeatableRead))
            {
                if (actingAdminUserId.HasValue)
                {
                    using (NpgsqlCommand authCmd = _connectionFactory.CreateCommand(conn, assertAdminSql, tx))
                    {
                        authCmd.Parameters.Add("@admin_user_id", NpgsqlDbType.Integer).Value = actingAdminUserId.Value;
                        await authCmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
                    }
                }

                // A. Dashboard sayaçları
                using (NpgsqlCommand cntCmd = _connectionFactory.CreateCommand(conn, countersSql, tx))
                using (NpgsqlDataReader reader = await cntCmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        data.TotalUsers = reader.GetInt64(0);
                        data.TotalListings = reader.GetInt64(1);
                        data.ActiveListings = reader.GetInt64(2);
                        data.InactiveListings = reader.GetInt64(3);
                        data.SoldListings = reader.GetInt64(4);
                        data.TotalFavorites = reader.GetInt64(5);
                        data.VisibleListings = reader.GetInt64(6);
                    }
                }

                // B. Top-5 aktif marka dağılımı (fan-out yok, deterministik sıralama)
                using (NpgsqlCommand brandCmd = _connectionFactory.CreateCommand(conn, topBrandsSql, tx))
                using (NpgsqlDataReader reader = await brandCmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        data.TopActiveBrands.Add(new AdminDashboardBrandItem
                        {
                            BrandId = reader.GetInt32(0),
                            BrandName = reader.GetString(1),
                            ActiveListingCount = reader.GetInt64(2)
                        });
                    }
                }

                // C. Son 5 ilan (vw_listing_details üzerinden, N+1 ve BYTEA yok)
                using (NpgsqlCommand listCmd = _connectionFactory.CreateCommand(conn, recentListingsSql, tx))
                using (NpgsqlDataReader reader = await listCmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        DateTimeOffset createdOffset = reader.GetFieldValue<DateTimeOffset>(4);
                        data.RecentListings.Add(new AdminDashboardRecentListingItem
                        {
                            ListingId = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            SellerFullName = reader.IsDBNull(2) ? "Belirtilmemiş" : reader.GetString(2),
                            Price = reader.GetDecimal(3),
                            CreatedAt = createdOffset.UtcDateTime,
                            Status = ParseListingStatus(reader.GetString(5)),
                            ModerationStatus = ParseModerationStatus(reader.GetString(6)),
                            IsPubliclyVisible = reader.GetBoolean(7)
                        });
                    }
                }

                // D. Son 5 kullanıcı (password_hash kesinlikle SELECT edilmez)
                using (NpgsqlCommand userCmd = _connectionFactory.CreateCommand(conn, recentUsersSql, tx))
                using (NpgsqlDataReader reader = await userCmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        DateTimeOffset createdOffset = reader.GetFieldValue<DateTimeOffset>(6);
                        data.RecentUsers.Add(new AdminDashboardRecentUserItem
                        {
                            UserId = reader.GetInt32(0),
                            FirstName = reader.GetString(1),
                            LastName = reader.GetString(2),
                            Email = reader.GetString(3),
                            Role = ParseUserRole(reader.GetString(4)),
                            Status = ParseUserStatus(reader.GetString(5)),
                            CreatedAt = createdOffset.UtcDateTime
                        });
                    }
                }

                await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
            }

            return data;
        }

        private static ListingStatus ParseListingStatus(string raw)
        {
            if (string.Equals(raw, "Inactive", StringComparison.OrdinalIgnoreCase))
            {
                return ListingStatus.Inactive;
            }

            if (string.Equals(raw, "Sold", StringComparison.OrdinalIgnoreCase))
            {
                return ListingStatus.Sold;
            }

            return ListingStatus.Active;
        }

        private static ListingModerationStatus ParseModerationStatus(string raw)
        {
            if (string.Equals(raw, "Restricted", StringComparison.OrdinalIgnoreCase))
            {
                return ListingModerationStatus.Restricted;
            }

            return ListingModerationStatus.Unrestricted;
        }

        private static UserRole ParseUserRole(string raw)
        {
            if (string.Equals(raw, "Admin", StringComparison.Ordinal))
            {
                return UserRole.Admin;
            }

            if (string.Equals(raw, "User", StringComparison.Ordinal))
            {
                return UserRole.User;
            }

            throw new InvalidOperationException("Veri tabanından geçersiz kullanıcı rolü okundu.");
        }

        private static UserStatus ParseUserStatus(string raw)
        {
            if (string.Equals(raw, "Active", StringComparison.Ordinal))
            {
                return UserStatus.Active;
            }

            if (string.Equals(raw, "Inactive", StringComparison.Ordinal))
            {
                return UserStatus.Inactive;
            }

            throw new InvalidOperationException("Veri tabanından geçersiz kullanıcı durumu okundu.");
        }
    }
}
