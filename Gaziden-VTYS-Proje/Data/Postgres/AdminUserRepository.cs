using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Gaziden_VTYS_Proje.Models;
using Npgsql;
using NpgsqlTypes;

namespace Gaziden_VTYS_Proje.Data.Postgres
{
    /// <summary>
    /// Yönetici kullanıcı yönetimi için PostgreSQL public.users, public.vw_user_listing_statistics,
    /// public.vw_listing_details ve mevcut Stored Procedure'ler (sp_change_user_role,
    /// sp_change_user_status, sp_delete_user) üzerinden veri erişimi sağlar.
    /// password_hash hiçbir okuma sorgusunda SELECT edilmez.
    /// </summary>
    public sealed class AdminUserRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public AdminUserRepository(DbConnectionFactory connectionFactory)
        {
            if (connectionFactory == null)
            {
                throw new ArgumentNullException("connectionFactory");
            }

            _connectionFactory = connectionFactory;
        }

        public async Task<Tuple<AdminUserListSummary, List<AdminUserListItemModel>>> GetUsersAsync(
            int actingAdminUserId,
            AdminUserFilterCriteria criteria,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            const string assertAdminSql = "SELECT public.fn_assert_active_admin(@admin_user_id);";

            const string summarySql = @"
                SELECT
                    COUNT(*)::BIGINT AS total_users,
                    COUNT(*) FILTER (WHERE role = 'User')::BIGINT AS standard_users,
                    COUNT(*) FILTER (WHERE role = 'Admin')::BIGINT AS admin_users,
                    COUNT(*) FILTER (WHERE status = 'Inactive')::BIGINT AS inactive_users
                FROM public.users;";

            StringBuilder sql = new StringBuilder(@"
                SELECT
                    s.user_id,
                    s.first_name,
                    s.last_name,
                    s.email,
                    u.phone,
                    s.role,
                    s.status,
                    s.total_listings,
                    s.active_listings,
                    s.inactive_listings,
                    s.sold_listings,
                    s.visible_listings,
                    s.favorite_count,
                    s.created_at,
                    u.updated_at
                FROM public.vw_user_listing_statistics s
                INNER JOIN public.users u ON u.user_id = s.user_id
                WHERE 1 = 1");

            AdminUserFilterCriteria filter = criteria ?? new AdminUserFilterCriteria();
            string cleanSearch = (filter.SearchQuery ?? string.Empty).Trim();
            string cleanIdSearch = cleanSearch.TrimStart('#');
            string cleanPhoneSearch = cleanSearch.Replace(" ", string.Empty);

            if (!string.IsNullOrEmpty(cleanSearch))
            {
                sql.Append(@"
                  AND (
                        CAST(s.user_id AS TEXT) ILIKE @id_pattern
                     OR s.first_name ILIKE @search_pattern
                     OR s.last_name ILIKE @search_pattern
                     OR s.full_name ILIKE @search_pattern
                     OR s.email ILIKE @search_pattern
                     OR REPLACE(u.phone, ' ', '') ILIKE @phone_pattern
                  )");
            }

            if (filter.Role.HasValue)
            {
                sql.Append(" AND s.role = @role");
            }

            if (filter.Status.HasValue)
            {
                sql.Append(" AND s.status = @status");
            }

            if (filter.CreatedFrom.HasValue)
            {
                sql.Append(" AND s.created_at::date >= @created_from");
            }

            if (filter.CreatedTo.HasValue)
            {
                sql.Append(" AND s.created_at::date <= @created_to");
            }

            sql.Append(" ORDER BY ");
            switch (filter.SortBy)
            {
                case AdminUserSortOption.Oldest:
                    sql.Append("s.created_at ASC, s.user_id ASC;");
                    break;
                case AdminUserSortOption.FullNameAsc:
                    sql.Append("s.full_name ASC, s.user_id ASC;");
                    break;
                case AdminUserSortOption.FullNameDesc:
                    sql.Append("s.full_name DESC, s.user_id DESC;");
                    break;
                case AdminUserSortOption.ListingCountAsc:
                    sql.Append("s.total_listings ASC, s.full_name ASC, s.user_id ASC;");
                    break;
                case AdminUserSortOption.ListingCountDesc:
                    sql.Append("s.total_listings DESC, s.full_name ASC, s.user_id ASC;");
                    break;
                default:
                    sql.Append("s.created_at DESC, s.user_id DESC;");
                    break;
            }

            AdminUserListSummary summary = new AdminUserListSummary();
            List<AdminUserListItemModel> users = new List<AdminUserListItemModel>();

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.RepeatableRead))
            {
                using (NpgsqlCommand authCmd = _connectionFactory.CreateCommand(conn, assertAdminSql, tx))
                {
                    authCmd.Parameters.Add("@admin_user_id", NpgsqlDbType.Integer).Value = actingAdminUserId;
                    await authCmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
                }

                using (NpgsqlCommand sumCmd = _connectionFactory.CreateCommand(conn, summarySql, tx))
                using (NpgsqlDataReader r = await sumCmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    if (await r.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        summary.TotalUsers = r.GetInt64(0);
                        summary.StandardUsers = r.GetInt64(1);
                        summary.AdminUsers = r.GetInt64(2);
                        summary.InactiveUsers = r.GetInt64(3);
                    }
                }

                using (NpgsqlCommand listCmd = _connectionFactory.CreateCommand(conn, sql.ToString(), tx))
                {
                    if (!string.IsNullOrEmpty(cleanSearch))
                    {
                        listCmd.Parameters.Add("@id_pattern", NpgsqlDbType.Text).Value = "%" + EscapeLike(cleanIdSearch) + "%";
                        listCmd.Parameters.Add("@search_pattern", NpgsqlDbType.Text).Value = "%" + EscapeLike(cleanSearch) + "%";
                        listCmd.Parameters.Add("@phone_pattern", NpgsqlDbType.Text).Value = "%" + EscapeLike(cleanPhoneSearch) + "%";
                    }

                    if (filter.Role.HasValue)
                    {
                        listCmd.Parameters.Add("@role", NpgsqlDbType.Varchar, 20).Value = filter.Role.Value == UserRole.Admin ? "Admin" : "User";
                    }

                    if (filter.Status.HasValue)
                    {
                        listCmd.Parameters.Add("@status", NpgsqlDbType.Varchar, 20).Value = filter.Status.Value == UserStatus.Inactive ? "Inactive" : "Active";
                    }

                    if (filter.CreatedFrom.HasValue)
                    {
                        listCmd.Parameters.Add("@created_from", NpgsqlDbType.Date).Value = filter.CreatedFrom.Value.Date;
                    }

                    if (filter.CreatedTo.HasValue)
                    {
                        listCmd.Parameters.Add("@created_to", NpgsqlDbType.Date).Value = filter.CreatedTo.Value.Date;
                    }

                    using (NpgsqlDataReader reader = await listCmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                    {
                        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                        {
                            users.Add(MapUserListRow(reader));
                        }
                    }
                }

                await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
            }

            return Tuple.Create(summary, users);
        }

        public async Task<AdminUserDetailModel> GetUserDetailAsync(
            int actingAdminUserId,
            int targetUserId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (targetUserId <= 0)
            {
                return null;
            }

            const string assertAdminSql = "SELECT public.fn_assert_active_admin(@admin_user_id);";

            const string userSql = @"
                SELECT
                    s.user_id,
                    s.first_name,
                    s.last_name,
                    s.email,
                    u.phone,
                    s.role,
                    s.status,
                    s.total_listings,
                    s.active_listings,
                    s.inactive_listings,
                    s.sold_listings,
                    s.visible_listings,
                    s.favorite_count,
                    s.created_at,
                    u.updated_at
                FROM public.vw_user_listing_statistics s
                INNER JOIN public.users u ON u.user_id = s.user_id
                WHERE s.user_id = @target_user_id;";

            const string listingsSql = @"
                SELECT
                    d.listing_id,
                    d.title,
                    d.brand_name,
                    d.model_name,
                    d.price,
                    d.created_at,
                    d.status,
                    d.moderation_status
                FROM public.vw_listing_details d
                WHERE d.owner_id = @target_user_id
                ORDER BY d.created_at DESC, d.listing_id DESC;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.RepeatableRead))
            {
                using (NpgsqlCommand authCmd = _connectionFactory.CreateCommand(conn, assertAdminSql, tx))
                {
                    authCmd.Parameters.Add("@admin_user_id", NpgsqlDbType.Integer).Value = actingAdminUserId;
                    await authCmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
                }

                AdminUserListItemModel user = null;
                using (NpgsqlCommand uCmd = _connectionFactory.CreateCommand(conn, userSql, tx))
                {
                    uCmd.Parameters.Add("@target_user_id", NpgsqlDbType.Integer).Value = targetUserId;
                    using (NpgsqlDataReader reader = await uCmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                    {
                        if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                        {
                            user = MapUserListRow(reader);
                        }
                    }
                }

                if (user == null)
                {
                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    return null;
                }

                AdminUserDetailModel detail = new AdminUserDetailModel { User = user };
                using (NpgsqlCommand lCmd = _connectionFactory.CreateCommand(conn, listingsSql, tx))
                {
                    lCmd.Parameters.Add("@target_user_id", NpgsqlDbType.Integer).Value = targetUserId;
                    using (NpgsqlDataReader reader = await lCmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                    {
                        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                        {
                            DateTimeOffset createdOffset = reader.GetFieldValue<DateTimeOffset>(5);
                            detail.Listings.Add(new AdminUserListingSummaryItem
                            {
                                ListingId = reader.GetInt32(0),
                                Title = reader.GetString(1),
                                BrandName = reader.GetString(2),
                                ModelName = reader.GetString(3),
                                Price = reader.GetDecimal(4),
                                CreatedAt = createdOffset.UtcDateTime,
                                Status = ParseListingStatus(reader.GetString(6)),
                                ModerationStatus = ParseModerationStatus(reader.GetString(7))
                            });
                        }
                    }
                }

                await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                return detail;
            }
        }

        /// <summary>
        /// Aynı ReadCommitted transaction içinde fn_assert_active_admin doğrulaması yaparak yeni kullanıcı oluşturur.
        /// </summary>
        public async Task<int> CreateUserAsync(
            int actingAdminUserId,
            string firstName,
            string lastName,
            string email,
            string normalizedPhone,
            UserRole role,
            UserStatus status,
            string passwordHash,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            const string assertAdminSql = "SELECT public.fn_assert_active_admin(@admin_user_id);";
            const string insertSql = @"
                INSERT INTO public.users (first_name, last_name, email, phone, password_hash, role, status)
                VALUES (@first_name, @last_name, @email, @phone, @password_hash, @role, @status)
                RETURNING user_id;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                bool committed = false;
                try
                {
                    using (NpgsqlCommand authCmd = _connectionFactory.CreateCommand(conn, assertAdminSql, tx))
                    {
                        authCmd.Parameters.Add("@admin_user_id", NpgsqlDbType.Integer).Value = actingAdminUserId;
                        await authCmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
                    }

                    int createdId;
                    using (NpgsqlCommand insCmd = _connectionFactory.CreateCommand(conn, insertSql, tx))
                    {
                        insCmd.Parameters.Add("@first_name", NpgsqlDbType.Varchar, 50).Value = firstName;
                        insCmd.Parameters.Add("@last_name", NpgsqlDbType.Varchar, 50).Value = lastName;
                        insCmd.Parameters.Add("@email", NpgsqlDbType.Varchar, 254).Value = email;
                        insCmd.Parameters.Add("@phone", NpgsqlDbType.Varchar, 20).Value = normalizedPhone;
                        insCmd.Parameters.Add("@password_hash", NpgsqlDbType.Text).Value = passwordHash;
                        insCmd.Parameters.Add("@role", NpgsqlDbType.Varchar, 20).Value = role == UserRole.Admin ? "Admin" : "User";
                        insCmd.Parameters.Add("@status", NpgsqlDbType.Varchar, 20).Value = status == UserStatus.Inactive ? "Inactive" : "Active";

                        object scalar = await insCmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
                        createdId = Convert.ToInt32(scalar);
                    }

                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    committed = true;
                    return createdId;
                }
                finally
                {
                    if (!committed)
                    {
                        try { await tx.RollbackAsync(CancellationToken.None).ConfigureAwait(false); } catch { }
                    }
                }
            }
        }

        /// <summary>
        /// Aynı ReadCommitted transaction içinde fn_assert_active_admin doğrulaması yaparak
        /// yalnızca first_name, last_name, email ve phone alanlarını günceller.
        /// </summary>
        public async Task<bool> UpdateUserProfileByAdminAsync(
            int actingAdminUserId,
            int targetUserId,
            string firstName,
            string lastName,
            string email,
            string normalizedPhone,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            const string assertAdminSql = "SELECT public.fn_assert_active_admin(@admin_user_id);";
            const string updateSql = @"
                UPDATE public.users
                SET
                    first_name = @first_name,
                    last_name = @last_name,
                    email = @email,
                    phone = @phone
                WHERE user_id = @target_user_id
                RETURNING user_id;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                bool committed = false;
                try
                {
                    using (NpgsqlCommand authCmd = _connectionFactory.CreateCommand(conn, assertAdminSql, tx))
                    {
                        authCmd.Parameters.Add("@admin_user_id", NpgsqlDbType.Integer).Value = actingAdminUserId;
                        await authCmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
                    }

                    bool updated;
                    using (NpgsqlCommand updCmd = _connectionFactory.CreateCommand(conn, updateSql, tx))
                    {
                        updCmd.Parameters.Add("@first_name", NpgsqlDbType.Varchar, 50).Value = firstName;
                        updCmd.Parameters.Add("@last_name", NpgsqlDbType.Varchar, 50).Value = lastName;
                        updCmd.Parameters.Add("@email", NpgsqlDbType.Varchar, 254).Value = email;
                        updCmd.Parameters.Add("@phone", NpgsqlDbType.Varchar, 20).Value = normalizedPhone;
                        updCmd.Parameters.Add("@target_user_id", NpgsqlDbType.Integer).Value = targetUserId;

                        object scalar = await updCmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
                        updated = scalar != null && scalar != DBNull.Value;
                    }

                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    committed = true;
                    return updated;
                }
                finally
                {
                    if (!committed)
                    {
                        try { await tx.RollbackAsync(CancellationToken.None).ConfigureAwait(false); } catch { }
                    }
                }
            }
        }

        public async Task ChangeUserRoleAsync(
            int actingAdminUserId,
            int targetUserId,
            UserRole newRole,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            const string callSql = "CALL public.sp_change_user_role(@admin_user_id, @target_user_id, @new_role);";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                bool committed = false;
                try
                {
                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, callSql, tx))
                    {
                        cmd.Parameters.Add("@admin_user_id", NpgsqlDbType.Integer).Value = actingAdminUserId;
                        cmd.Parameters.Add("@target_user_id", NpgsqlDbType.Integer).Value = targetUserId;
                        cmd.Parameters.Add("@new_role", NpgsqlDbType.Varchar, 20).Value = newRole == UserRole.Admin ? "Admin" : "User";
                        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
                    }

                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    committed = true;
                }
                finally
                {
                    if (!committed)
                    {
                        try { await tx.RollbackAsync(CancellationToken.None).ConfigureAwait(false); } catch { }
                    }
                }
            }
        }

        public async Task ChangeUserStatusAsync(
            int actingAdminUserId,
            int targetUserId,
            UserStatus newStatus,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            const string callSql = "CALL public.sp_change_user_status(@admin_user_id, @target_user_id, @new_status);";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                bool committed = false;
                try
                {
                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, callSql, tx))
                    {
                        cmd.Parameters.Add("@admin_user_id", NpgsqlDbType.Integer).Value = actingAdminUserId;
                        cmd.Parameters.Add("@target_user_id", NpgsqlDbType.Integer).Value = targetUserId;
                        cmd.Parameters.Add("@new_status", NpgsqlDbType.Varchar, 20).Value = newStatus == UserStatus.Inactive ? "Inactive" : "Active";
                        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
                    }

                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    committed = true;
                }
                finally
                {
                    if (!committed)
                    {
                        try { await tx.RollbackAsync(CancellationToken.None).ConfigureAwait(false); } catch { }
                    }
                }
            }
        }

        public async Task DeleteUserAsync(
            int actingAdminUserId,
            int targetUserId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            const string callSql = "CALL public.sp_delete_user(@admin_user_id, @target_user_id);";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                bool committed = false;
                try
                {
                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, callSql, tx))
                    {
                        cmd.Parameters.Add("@admin_user_id", NpgsqlDbType.Integer).Value = actingAdminUserId;
                        cmd.Parameters.Add("@target_user_id", NpgsqlDbType.Integer).Value = targetUserId;
                        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
                    }

                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    committed = true;
                }
                finally
                {
                    if (!committed)
                    {
                        try { await tx.RollbackAsync(CancellationToken.None).ConfigureAwait(false); } catch { }
                    }
                }
            }
        }

        private static AdminUserListItemModel MapUserListRow(NpgsqlDataReader reader)
        {
            DateTimeOffset createdOffset = reader.GetFieldValue<DateTimeOffset>(13);
            DateTimeOffset? updatedOffset = reader.IsDBNull(14)
                ? (DateTimeOffset?)null
                : reader.GetFieldValue<DateTimeOffset>(14);

            return new AdminUserListItemModel
            {
                UserId = reader.GetInt32(0),
                FirstName = reader.GetString(1),
                LastName = reader.GetString(2),
                Email = reader.GetString(3),
                Phone = reader.GetString(4),
                Role = ParseUserRole(reader.GetString(5)),
                Status = ParseUserStatus(reader.GetString(6)),
                TotalListings = reader.GetInt64(7),
                ActiveListings = reader.GetInt64(8),
                InactiveListings = reader.GetInt64(9),
                SoldListings = reader.GetInt64(10),
                VisibleListings = reader.GetInt64(11),
                FavoriteCount = reader.GetInt64(12),
                CreatedAt = createdOffset.UtcDateTime,
                UpdatedAt = updatedOffset.HasValue ? updatedOffset.Value.UtcDateTime : (DateTime?)null
            };
        }

        private static string EscapeLike(string value)
        {
            return (value ?? string.Empty).Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
        }

        private static UserRole ParseUserRole(string raw)
        {
            if (string.Equals(raw, "Admin", StringComparison.Ordinal)) return UserRole.Admin;
            if (string.Equals(raw, "User", StringComparison.Ordinal)) return UserRole.User;
            throw new InvalidOperationException("Veri tabanından geçersiz kullanıcı rolü okundu.");
        }

        private static UserStatus ParseUserStatus(string raw)
        {
            if (string.Equals(raw, "Active", StringComparison.Ordinal)) return UserStatus.Active;
            if (string.Equals(raw, "Inactive", StringComparison.Ordinal)) return UserStatus.Inactive;
            throw new InvalidOperationException("Veri tabanından geçersiz kullanıcı durumu okundu.");
        }

        private static ListingStatus ParseListingStatus(string raw)
        {
            if (string.Equals(raw, "Inactive", StringComparison.OrdinalIgnoreCase)) return ListingStatus.Inactive;
            if (string.Equals(raw, "Sold", StringComparison.OrdinalIgnoreCase)) return ListingStatus.Sold;
            return ListingStatus.Active;
        }

        private static ListingModerationStatus ParseModerationStatus(string raw)
        {
            return string.Equals(raw, "Restricted", StringComparison.OrdinalIgnoreCase)
                ? ListingModerationStatus.Restricted
                : ListingModerationStatus.Unrestricted;
        }
    }
}
