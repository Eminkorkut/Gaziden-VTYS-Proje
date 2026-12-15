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
    /// PostgreSQL public.favorites tablosu üzerinde kullanıcı bazlı favori okuma ve yazma işlemlerini yürütür.
    /// Tüm sorgular parametreli, asenkron ve erişim kontrollüdür.
    /// </summary>
    public sealed class FavoriteRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public FavoriteRepository(DbConnectionFactory connectionFactory)
        {
            if (connectionFactory == null)
            {
                throw new ArgumentNullException("connectionFactory");
            }

            _connectionFactory = connectionFactory;
        }

        /// <summary>
        /// Verilen aday ilan kimlikleri arasından kullanıcının favorisinde bulunanları tek sorguda döndürür.
        /// </summary>
        public async Task<HashSet<int>> GetFavoriteListingIdsAsync(
            int userId,
            int[] candidateListingIds,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            HashSet<int> results = new HashSet<int>();
            if (userId <= 0 || candidateListingIds == null || candidateListingIds.Length == 0)
            {
                return results;
            }

            const string sql = @"
                SELECT f.listing_id
                FROM public.favorites f
                WHERE f.user_id = @user_id
                  AND f.listing_id = ANY(@listing_ids);";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql))
            {
                cmd.Parameters.Add("@user_id", NpgsqlDbType.Integer).Value = userId;
                cmd.Parameters.Add("@listing_ids", NpgsqlDbType.Array | NpgsqlDbType.Integer).Value = candidateListingIds;

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        results.Add(reader.GetInt32(0));
                    }
                }
            }

            return results;
        }

        /// <summary>
        /// Belirli bir ilanın ilgili kullanıcı tarafından favoriye eklenip eklenmediğini döndürür.
        /// </summary>
        public async Task<bool> IsFavoriteAsync(
            int userId,
            int listingId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (userId <= 0 || listingId <= 0)
            {
                return false;
            }

            const string sql = @"
                SELECT EXISTS (
                    SELECT 1
                    FROM public.favorites f
                    WHERE f.user_id = @user_id
                      AND f.listing_id = @listing_id
                );";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql))
            {
                cmd.Parameters.Add("@user_id", NpgsqlDbType.Integer).Value = userId;
                cmd.Parameters.Add("@listing_id", NpgsqlDbType.Integer).Value = listingId;

                object scalar = await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
                return scalar != null && scalar != DBNull.Value && Convert.ToBoolean(scalar);
            }
        }

        /// <summary>
        /// Kullanıcının tüm favori ilanlarını yalnızca özet kart bilgileriyle döndürür.
        /// Görünür olmayan ilanlar için açıklama, satıcı telefonu, moderasyon notu veya galeri verisi çekilmez.
        /// </summary>
        public async Task<List<FavoriteListingItemModel>> GetUserFavoriteListingsAsync(
            int userId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            List<FavoriteListingItemModel> results = new List<FavoriteListingItemModel>();
            if (userId <= 0)
            {
                return results;
            }

            const string sql = @"
                SELECT
                    f.listing_id,
                    f.created_at AS favorited_at,
                    d.owner_id,
                    d.vehicle_id,
                    d.brand_id,
                    d.brand_name,
                    d.model_id,
                    d.model_name,
                    d.category_id,
                    d.category_name,
                    d.title,
                    d.model_year,
                    d.mileage,
                    d.price,
                    d.fuel_type,
                    d.transmission,
                    d.body_type,
                    d.color,
                    d.vehicle_condition,
                    d.city_id,
                    d.city_name,
                    d.district_id,
                    d.district_name,
                    d.status,
                    d.moderation_status,
                    d.is_publicly_visible,
                    d.created_at,
                    d.updated_at,
                    d.cover_image_id
                FROM public.favorites f
                INNER JOIN public.vw_listing_details d
                    ON d.listing_id = f.listing_id
                WHERE f.user_id = @user_id
                ORDER BY f.created_at DESC, f.listing_id DESC;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql))
            {
                cmd.Parameters.Add("@user_id", NpgsqlDbType.Integer).Value = userId;

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        DateTimeOffset favoritedAtOffset = reader.GetFieldValue<DateTimeOffset>(1);
                        ListingStatus status = ParseListingStatus(reader.GetString(23));
                        ListingModerationStatus moderationStatus = ParseModerationStatus(reader.GetString(24));
                        bool isPubliclyVisible = reader.GetBoolean(25);
                        DateTimeOffset createdAtOffset = reader.GetFieldValue<DateTimeOffset>(26);
                        DateTimeOffset? updatedAtOffset = reader.IsDBNull(27)
                            ? (DateTimeOffset?)null
                            : reader.GetFieldValue<DateTimeOffset>(27);

                        FavoriteDisplayCategory category = FavoriteDisplayClassifier.Classify(status, isPubliclyVisible);

                        ListingPreviewModel preview = new ListingPreviewModel
                        {
                            Id = reader.GetInt32(0),
                            OwnerId = reader.GetInt32(2),
                            VehicleId = reader.GetInt32(3),
                            BrandId = reader.GetInt32(4),
                            Brand = reader.GetString(5),
                            VehicleModelId = reader.GetInt32(6),
                            Model = reader.GetString(7),
                            CategoryId = reader.GetInt32(8),
                            CategoryName = reader.GetString(9),
                            Title = reader.GetString(10),
                            ModelYear = reader.GetInt16(11),
                            Mileage = reader.GetInt32(12),
                            Price = reader.GetDecimal(13),
                            FuelType = reader.GetString(14),
                            Transmission = reader.GetString(15),
                            BodyType = reader.GetString(16),
                            Color = reader.GetString(17),
                            VehicleCondition = reader.GetString(18),
                            CityId = reader.GetInt32(19),
                            City = reader.GetString(20),
                            DistrictId = reader.GetInt32(21),
                            District = reader.GetString(22),
                            Status = status,
                            ModerationStatus = moderationStatus,
                            IsPubliclyVisible = isPubliclyVisible,
                            IsFavorite = true,
                            ListingDate = createdAtOffset.UtcDateTime,
                            UpdatedAt = updatedAtOffset.HasValue ? updatedAtOffset.Value.UtcDateTime : (DateTime?)null,
                            ConcurrencyUpdatedAt = updatedAtOffset,
                            CoverImageId = isPubliclyVisible && !reader.IsDBNull(28) ? reader.GetInt32(28) : (int?)null
                        };

                        results.Add(new FavoriteListingItemModel
                        {
                            Listing = preview,
                            AddedAt = favoritedAtOffset.UtcDateTime,
                            DisplayCategory = category
                        });
                    }
                }
            }

            return results;
        }

        /// <summary>
        /// Kullanıcının favorilerinde bulunan ve güncel olarak görünür (vw_visible_listings)
        /// ilanların kapak görsellerini (display_order = 1) tek toplu sorguda döndürür.
        /// Görünür olmayan ilanların görsellerine erişim sağlamaz.
        /// </summary>
        public async Task<Dictionary<int, ListingBinaryImage>> GetFavoriteCoverImagesByListingIdsAsync(
            int userId,
            int[] listingIds,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            Dictionary<int, ListingBinaryImage> results = new Dictionary<int, ListingBinaryImage>();
            if (userId <= 0 || listingIds == null || listingIds.Length == 0)
            {
                return results;
            }

            const string sql = @"
                SELECT
                    li.listing_id,
                    li.image_id,
                    li.image_data,
                    li.file_name,
                    li.mime_type,
                    li.display_order
                FROM public.listing_images li
                INNER JOIN public.favorites f
                    ON f.listing_id = li.listing_id
                   AND f.user_id = @user_id
                INNER JOIN public.vw_visible_listings v
                    ON v.listing_id = li.listing_id
                WHERE li.display_order = 1
                  AND li.listing_id = ANY(@listing_ids);";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql))
            {
                cmd.Parameters.Add("@user_id", NpgsqlDbType.Integer).Value = userId;
                cmd.Parameters.Add("@listing_ids", NpgsqlDbType.Array | NpgsqlDbType.Integer).Value = listingIds;

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        int listingId = reader.GetInt32(0);
                        results[listingId] = new ListingBinaryImage
                        {
                            ListingId = listingId,
                            ImageId = reader.GetInt32(1),
                            ImageData = reader.GetFieldValue<byte[]>(2),
                            FileName = reader.GetString(3),
                            MimeType = reader.GetString(4),
                            DisplayOrder = reader.GetInt16(5)
                        };
                    }
                }
            }

            return results;
        }

        /// <summary>
        /// Aktif kullanıcı ve güncel olarak görünür ilan (vw_visible_listings) koşullarını SQL içinde
        /// doğrulayarak favori kaydı ekler. ON CONFLICT DO NOTHING ile mükerrer kayıt engellenir;
        /// yeni ekleme, zaten mevcut olma ve ilan görünmezliği durumları kesin olarak ayrılır.
        /// </summary>
        public async Task<FavoriteWriteDbResult> AddFavoriteAsync(
            int userId,
            int listingId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (userId <= 0 || listingId <= 0)
            {
                throw new ArgumentOutOfRangeException(userId <= 0 ? "userId" : "listingId");
            }

            const string insertSql = @"
                INSERT INTO public.favorites (user_id, listing_id)
                SELECT u.user_id, v.listing_id
                FROM public.users u
                INNER JOIN public.vw_visible_listings v
                    ON v.listing_id = @listing_id
                WHERE u.user_id = @user_id
                  AND u.status = 'Active'
                ON CONFLICT (user_id, listing_id) DO NOTHING
                RETURNING listing_id;";

            const string existsSql = @"
                SELECT EXISTS (
                    SELECT 1
                    FROM public.favorites f
                    WHERE f.user_id = @user_id
                      AND f.listing_id = @listing_id
                );";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                bool committed = false;
                try
                {
                    object insertedObj;
                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, insertSql, tx))
                    {
                        cmd.Parameters.Add("@user_id", NpgsqlDbType.Integer).Value = userId;
                        cmd.Parameters.Add("@listing_id", NpgsqlDbType.Integer).Value = listingId;
                        insertedObj = await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
                    }

                    bool inserted = insertedObj != null && insertedObj != DBNull.Value;
                    FavoriteAddOutcome outcome;
                    bool isFavorite;

                    if (inserted)
                    {
                        outcome = FavoriteAddOutcome.Added;
                        isFavorite = true;
                    }
                    else
                    {
                        bool alreadyExists;
                        using (NpgsqlCommand existsCmd = _connectionFactory.CreateCommand(conn, existsSql, tx))
                        {
                            existsCmd.Parameters.Add("@user_id", NpgsqlDbType.Integer).Value = userId;
                            existsCmd.Parameters.Add("@listing_id", NpgsqlDbType.Integer).Value = listingId;
                            object existsObj = await existsCmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
                            alreadyExists = existsObj != null && existsObj != DBNull.Value && Convert.ToBoolean(existsObj);
                        }

                        if (alreadyExists)
                        {
                            outcome = FavoriteAddOutcome.AlreadyExists;
                            isFavorite = true;
                        }
                        else
                        {
                            outcome = FavoriteAddOutcome.ListingNotVisible;
                            isFavorite = false;
                        }
                    }

                    try
                    {
                        await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                        committed = true;
                    }
                    catch (Exception) when (inserted)
                    {
                        return new FavoriteWriteDbResult
                        {
                            AddOutcome = FavoriteAddOutcome.Failed,
                            IsFavorite = false,
                            WasChanged = false,
                            IsCommitOutcomeUncertain = true
                        };
                    }

                    return new FavoriteWriteDbResult
                    {
                        AddOutcome = outcome,
                        IsFavorite = isFavorite,
                        WasChanged = inserted,
                        IsCommitOutcomeUncertain = false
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

        /// <summary>
        /// Yalnızca ilgili kullanıcıya ait favori kaydını (user_id + listing_id) siler.
        /// İlanın güncel görünürlük durumundan bağımsız çalışır ve idempotent davranır.
        /// </summary>
        public async Task<FavoriteWriteDbResult> RemoveFavoriteAsync(
            int userId,
            int listingId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (userId <= 0 || listingId <= 0)
            {
                throw new ArgumentOutOfRangeException(userId <= 0 ? "userId" : "listingId");
            }

            const string deleteSql = @"
                DELETE FROM public.favorites
                WHERE user_id = @user_id
                  AND listing_id = @listing_id
                RETURNING listing_id;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                bool committed = false;
                try
                {
                    object deletedObj;
                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, deleteSql, tx))
                    {
                        cmd.Parameters.Add("@user_id", NpgsqlDbType.Integer).Value = userId;
                        cmd.Parameters.Add("@listing_id", NpgsqlDbType.Integer).Value = listingId;
                        deletedObj = await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
                    }

                    bool deleted = deletedObj != null && deletedObj != DBNull.Value;

                    try
                    {
                        await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                        committed = true;
                    }
                    catch (Exception) when (deleted)
                    {
                        return new FavoriteWriteDbResult
                        {
                            RemoveOutcome = FavoriteRemoveOutcome.Failed,
                            IsFavorite = false,
                            WasChanged = false,
                            IsCommitOutcomeUncertain = true
                        };
                    }

                    return new FavoriteWriteDbResult
                    {
                        RemoveOutcome = deleted ? FavoriteRemoveOutcome.Removed : FavoriteRemoveOutcome.AlreadyAbsent,
                        IsFavorite = false,
                        WasChanged = deleted,
                        IsCommitOutcomeUncertain = false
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
    }
}
