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
    /// Yönetici ilan yönetimi ve moderasyon işlemleri için PostgreSQL veri erişim katmanı.
    /// Tüm işlemlerde mevcut DbConnectionFactory havuzunu kullanır ve veri tabanı düzeyinde
    /// fn_assert_active_admin ile aktif yönetici yetkisini doğrular.
    /// </summary>
    public sealed class AdminListingRepository
    {
        private const int CoverBatchSize = 40;
        private readonly DbConnectionFactory _connectionFactory;

        public AdminListingRepository(DbConnectionFactory connectionFactory)
        {
            if (connectionFactory == null)
            {
                throw new ArgumentNullException("connectionFactory");
            }

            _connectionFactory = connectionFactory;
        }

        /// <summary>
        /// Tek bir RepeatableRead snapshot transaction içerisinde ilan özet istatistiklerini ve
        /// filtrelenmiş/sıralanmış ilan listesini (BYTEA ve password_hash olmadan) okur.
        /// </summary>
        public async Task<Tuple<AdminListingSummary, List<AdminListingItemModel>>> GetListingsForAdminAsync(
            int adminUserId,
            AdminListingFilterCriteria criteria,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (adminUserId <= 0)
            {
                throw new ArgumentOutOfRangeException("adminUserId", "Geçersiz yönetici kimliği.");
            }

            AdminListingFilterCriteria filter = criteria ?? new AdminListingFilterCriteria();

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.RepeatableRead))
            {
                try
                {
                    await AssertActiveAdminAsync(conn, tx, adminUserId, cancellationToken).ConfigureAwait(false);

                    AdminListingSummary summary = await ReadSummaryAsync(conn, tx, cancellationToken).ConfigureAwait(false);
                    List<AdminListingItemModel> listings = await ReadFilteredListingsAsync(conn, tx, filter, cancellationToken).ConfigureAwait(false);

                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    return Tuple.Create(summary, listings);
                }
                catch
                {
                    await SafeRollbackAsync(tx).ConfigureAwait(false);
                    throw;
                }
            }
        }

        /// <summary>
        /// Yönetici ilan listesi için yalnızca display_order = 1 kapak görsellerini toplu okur.
        /// </summary>
        public async Task<Dictionary<int, ListingBinaryImage>> GetCoverImagesByListingIdsAsync(
            int adminUserId,
            int[] listingIds,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (adminUserId <= 0)
            {
                throw new ArgumentOutOfRangeException("adminUserId", "Geçersiz yönetici kimliği.");
            }

            Dictionary<int, ListingBinaryImage> results = new Dictionary<int, ListingBinaryImage>();
            if (listingIds == null || listingIds.Length == 0)
            {
                return results;
            }

            List<int> distinctValidIds = new List<int>();
            HashSet<int> seen = new HashSet<int>();
            for (int i = 0; i < listingIds.Length; i++)
            {
                if (listingIds[i] > 0 && seen.Add(listingIds[i]))
                {
                    distinctValidIds.Add(listingIds[i]);
                }
            }

            if (distinctValidIds.Count == 0)
            {
                return results;
            }

            const string sql = @"
                SELECT
                    li.image_id,
                    li.listing_id,
                    li.image_data,
                    li.file_name,
                    li.mime_type,
                    li.display_order
                FROM public.listing_images li
                WHERE li.listing_id = ANY(@listing_ids)
                  AND li.display_order = 1;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    await AssertActiveAdminAsync(conn, tx, adminUserId, cancellationToken).ConfigureAwait(false);

                    for (int offset = 0; offset < distinctValidIds.Count; offset += CoverBatchSize)
                    {
                        int batchCount = Math.Min(CoverBatchSize, distinctValidIds.Count - offset);
                        int[] batch = new int[batchCount];
                        distinctValidIds.CopyTo(offset, batch, 0, batchCount);

                        using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
                        {
                            cmd.Parameters.Add("@listing_ids", NpgsqlDbType.Array | NpgsqlDbType.Integer).Value = batch;

                            using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                            {
                                while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                                {
                                    ListingBinaryImage img = ReadBinaryImage(reader);
                                    results[img.ListingId] = img;
                                }
                            }
                        }
                    }

                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    return results;
                }
                catch
                {
                    await SafeRollbackAsync(tx).ConfigureAwait(false);
                    throw;
                }
            }
        }

        /// <summary>
        /// Yönetici için ilanın tüm detayını (görünürlük/sahiplik kısıtı olmaksızın),
        /// tam fotoğraf galerisini, favori sayısını ve moderasyon geçmişini tek RepeatableRead
        /// snapshot transaction içerisinde okur.
        /// </summary>
        public async Task<Tuple<ListingDetailModel, List<ListingBinaryImage>, long, List<ModerationHistoryEntryModel>>> GetListingDetailForAdminAsync(
            int adminUserId,
            int listingId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (adminUserId <= 0)
            {
                throw new ArgumentOutOfRangeException("adminUserId", "Geçersiz yönetici kimliği.");
            }

            if (listingId <= 0)
            {
                return null;
            }

            const string detailSql = @"
                SELECT
                    d.listing_id,
                    d.owner_id,
                    d.vehicle_id,
                    d.brand_id,
                    d.brand_name,
                    d.model_id,
                    d.model_name,
                    d.category_id,
                    d.category_name,
                    d.title,
                    d.description,
                    d.price,
                    d.status,
                    d.moderation_status,
                    d.is_publicly_visible,
                    d.is_exchange_available,
                    d.has_warranty,
                    d.created_at,
                    d.updated_at,
                    d.trim_level,
                    d.model_year,
                    d.mileage,
                    d.fuel_type,
                    d.transmission,
                    d.body_type,
                    d.color,
                    d.vehicle_condition,
                    d.engine_displacement_cc,
                    d.engine_power_hp,
                    d.drive_type,
                    d.has_heavy_damage_record,
                    d.city_id,
                    d.city_name,
                    d.district_id,
                    d.district_name,
                    d.seller_full_name,
                    d.seller_phone,
                    d.seller_status,
                    d.seller_membership_date,
                    d.image_count,
                    d.cover_image_id,
                    rl.moderation_reason,
                    rl.moderation_note,
                    rl.moderated_at,
                    rl.admin_id,
                    COALESCE(fc.favorite_count, 0)::BIGINT AS favorite_count
                FROM public.vw_listing_details d
                LEFT JOIN public.vw_restricted_listings rl ON rl.listing_id = d.listing_id
                LEFT JOIN public.vw_listing_favorite_counts fc ON fc.listing_id = d.listing_id
                WHERE d.listing_id = @listing_id;";

            const string gallerySql = @"
                SELECT
                    li.image_id,
                    li.listing_id,
                    li.image_data,
                    li.file_name,
                    li.mime_type,
                    li.display_order
                FROM public.listing_images li
                WHERE li.listing_id = @listing_id
                ORDER BY li.display_order ASC, li.image_id ASC;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.RepeatableRead))
            {
                try
                {
                    await AssertActiveAdminAsync(conn, tx, adminUserId, cancellationToken).ConfigureAwait(false);

                    ListingDetailModel detail = null;
                    long favoriteCount = 0;

                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, detailSql, tx))
                    {
                        cmd.Parameters.Add("@listing_id", NpgsqlDbType.Integer).Value = listingId;

                        using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                        {
                            if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                            {
                                detail = ReadListingDetail(reader, out favoriteCount);
                            }
                        }
                    }

                    if (detail == null)
                    {
                        await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                        return null;
                    }

                    List<ListingBinaryImage> images = new List<ListingBinaryImage>();
                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, gallerySql, tx))
                    {
                        cmd.Parameters.Add("@listing_id", NpgsqlDbType.Integer).Value = listingId;

                        using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                            {
                                images.Add(ReadBinaryImage(reader));
                            }
                        }
                    }

                    List<ModerationHistoryEntryModel> history = await ReadModerationHistoryInternalAsync(conn, tx, listingId, cancellationToken).ConfigureAwait(false);

                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    return Tuple.Create(detail, images, favoriteCount, history);
                }
                catch
                {
                    await SafeRollbackAsync(tx).ConfigureAwait(false);
                    throw;
                }
            }
        }

        /// <summary>
        /// Belirtilen ilanın moderasyon geçmişini en yeniden eskiye okur.
        /// </summary>
        public async Task<List<ModerationHistoryEntryModel>> GetModerationHistoryAsync(
            int adminUserId,
            int listingId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (adminUserId <= 0)
            {
                throw new ArgumentOutOfRangeException("adminUserId", "Geçersiz yönetici kimliği.");
            }

            if (listingId <= 0)
            {
                return new List<ModerationHistoryEntryModel>();
            }

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    await AssertActiveAdminAsync(conn, tx, adminUserId, cancellationToken).ConfigureAwait(false);
                    List<ModerationHistoryEntryModel> history = await ReadModerationHistoryInternalAsync(conn, tx, listingId, cancellationToken).ConfigureAwait(false);
                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    return history;
                }
                catch
                {
                    await SafeRollbackAsync(tx).ConfigureAwait(false);
                    throw;
                }
            }
        }

        /// <summary>
        /// Yönetici ilan filtreleri için tüm markaları (pasifler dahil) ve şehirleri PostgreSQL'den okur.
        /// </summary>
        public async Task<Tuple<List<VehicleBrandModel>, List<CityModel>>> GetFilterBrandsAndCitiesAsync(
            int adminUserId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (adminUserId <= 0)
            {
                throw new ArgumentOutOfRangeException("adminUserId", "Geçersiz yönetici kimliği.");
            }

            const string brandsSql = @"
                SELECT b.brand_id, b.name, b.is_active, b.created_at, b.updated_at
                FROM public.brands b
                ORDER BY b.name ASC, b.brand_id ASC;";

            const string citiesSql = @"
                SELECT c.city_id, c.name, c.plate_code
                FROM public.cities c
                ORDER BY c.name ASC, c.city_id ASC;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.RepeatableRead))
            {
                try
                {
                    await AssertActiveAdminAsync(conn, tx, adminUserId, cancellationToken).ConfigureAwait(false);

                    List<VehicleBrandModel> brands = new List<VehicleBrandModel>();
                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, brandsSql, tx))
                    using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                    {
                        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                        {
                            DateTimeOffset createdAt = reader.GetFieldValue<DateTimeOffset>(3);
                            DateTimeOffset? updatedAt = reader.IsDBNull(4) ? (DateTimeOffset?)null : reader.GetFieldValue<DateTimeOffset>(4);
                            brands.Add(new VehicleBrandModel
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                IsActive = reader.GetBoolean(2),
                                CreatedAt = createdAt.UtcDateTime,
                                UpdatedAt = updatedAt.HasValue ? updatedAt.Value.UtcDateTime : (DateTime?)null
                            });
                        }
                    }

                    List<CityModel> cities = new List<CityModel>();
                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, citiesSql, tx))
                    using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                    {
                        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                        {
                            cities.Add(new CityModel
                            {
                                CityId = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                PlateCode = reader.GetString(2).Trim()
                            });
                        }
                    }

                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    return Tuple.Create(brands, cities);
                }
                catch
                {
                    await SafeRollbackAsync(tx).ConfigureAwait(false);
                    throw;
                }
            }
        }

        /// <summary>
        /// Yönetici ilan filtresi için seçili markanın tüm modellerini (pasifler dahil) PostgreSQL'den okur.
        /// </summary>
        public async Task<List<VehicleModelEntry>> GetModelsByBrandForFilterAsync(
            int adminUserId,
            int brandId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (adminUserId <= 0)
            {
                throw new ArgumentOutOfRangeException("adminUserId", "Geçersiz yönetici kimliği.");
            }

            List<VehicleModelEntry> models = new List<VehicleModelEntry>();
            if (brandId <= 0)
            {
                return models;
            }

            const string sql = @"
                SELECT vm.model_id, vm.brand_id, vm.name, vm.is_active, vm.created_at, vm.updated_at
                FROM public.vehicle_models vm
                WHERE vm.brand_id = @brand_id
                ORDER BY vm.name ASC, vm.model_id ASC;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    await AssertActiveAdminAsync(conn, tx, adminUserId, cancellationToken).ConfigureAwait(false);

                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
                    {
                        cmd.Parameters.Add("@brand_id", NpgsqlDbType.Integer).Value = brandId;

                        using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                        {
                            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                            {
                                DateTimeOffset createdAt = reader.GetFieldValue<DateTimeOffset>(4);
                                DateTimeOffset? updatedAt = reader.IsDBNull(5) ? (DateTimeOffset?)null : reader.GetFieldValue<DateTimeOffset>(5);
                                models.Add(new VehicleModelEntry
                                {
                                    Id = reader.GetInt32(0),
                                    BrandId = reader.GetInt32(1),
                                    Name = reader.GetString(2),
                                    IsActive = reader.GetBoolean(3),
                                    CreatedAt = createdAt.UtcDateTime,
                                    UpdatedAt = updatedAt.HasValue ? updatedAt.Value.UtcDateTime : (DateTime?)null
                                });
                            }
                        }
                    }

                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    return models;
                }
                catch
                {
                    await SafeRollbackAsync(tx).ConfigureAwait(false);
                    throw;
                }
            }
        }

        /// <summary>
        /// Yönetici yetkisiyle public.sp_update_listing (29 IN, 1 OUT) çağırarak ilanı
        /// optimistic concurrency korumasıyla günceller.
        /// </summary>
        public async Task<DateTimeOffset> UpdateListingAsAdminAsync(
            int adminUserId,
            UpdateListingDbCommand command,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (adminUserId <= 0)
            {
                throw new ArgumentOutOfRangeException("adminUserId", "Geçersiz yönetici kimliği.");
            }

            if (command == null)
            {
                throw new ArgumentNullException("command");
            }

            string validationError = command.Validate();
            if (validationError != null)
            {
                throw new ArgumentException(validationError, "command");
            }

            const string sql = @"
                CALL public.sp_update_listing(
                    @p_actor_user_id,
                    @p_listing_id,
                    @p_expected_updated_at,
                    @p_model_id,
                    @p_category_id,
                    @p_district_id,
                    @p_trim_level,
                    @p_model_year,
                    @p_mileage,
                    @p_fuel_type,
                    @p_transmission,
                    @p_body_type,
                    @p_color,
                    @p_vehicle_condition,
                    @p_engine_displacement_cc,
                    @p_engine_power_hp,
                    @p_drive_type,
                    @p_has_heavy_damage_record,
                    @p_title,
                    @p_description,
                    @p_price,
                    @p_is_exchange_available,
                    @p_has_warranty,
                    @p_replace_images,
                    @p_image_data,
                    @p_image_file_names,
                    @p_image_mime_types,
                    @p_image_display_orders,
                    @p_check_concurrency,
                    NULL
                );";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    await AssertActiveAdminAsync(conn, tx, adminUserId, cancellationToken).ConfigureAwait(false);

                    DateTimeOffset? newUpdatedAt = null;
                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Add("@p_actor_user_id", NpgsqlDbType.Integer).Value = adminUserId;
                        cmd.Parameters.Add("@p_listing_id", NpgsqlDbType.Integer).Value = command.ListingId;
                        cmd.Parameters.Add("@p_expected_updated_at", NpgsqlDbType.TimestampTz).Value =
                            command.ExpectedUpdatedAt.HasValue ? (object)command.ExpectedUpdatedAt.Value : DBNull.Value;
                        cmd.Parameters.Add("@p_model_id", NpgsqlDbType.Integer).Value = command.ModelId;
                        cmd.Parameters.Add("@p_category_id", NpgsqlDbType.Integer).Value = command.CategoryId;
                        cmd.Parameters.Add("@p_district_id", NpgsqlDbType.Integer).Value = command.DistrictId;
                        cmd.Parameters.Add("@p_trim_level", NpgsqlDbType.Varchar, 80).Value = ToNullableStringParam(command.TrimLevel);
                        cmd.Parameters.Add("@p_model_year", NpgsqlDbType.Smallint).Value = command.ModelYear;
                        cmd.Parameters.Add("@p_mileage", NpgsqlDbType.Integer).Value = command.Mileage;
                        cmd.Parameters.Add("@p_fuel_type", NpgsqlDbType.Varchar, 30).Value = command.FuelType.Trim();
                        cmd.Parameters.Add("@p_transmission", NpgsqlDbType.Varchar, 30).Value = command.Transmission.Trim();
                        cmd.Parameters.Add("@p_body_type", NpgsqlDbType.Varchar, 30).Value = command.BodyType.Trim();
                        cmd.Parameters.Add("@p_color", NpgsqlDbType.Varchar, 30).Value = command.Color.Trim();
                        cmd.Parameters.Add("@p_vehicle_condition", NpgsqlDbType.Varchar, 30).Value = command.VehicleCondition.Trim();
                        cmd.Parameters.Add("@p_engine_displacement_cc", NpgsqlDbType.Integer).Value = ToNullableIntParam(command.EngineDisplacementCc);
                        cmd.Parameters.Add("@p_engine_power_hp", NpgsqlDbType.Integer).Value = ToNullableIntParam(command.EnginePowerHp);
                        cmd.Parameters.Add("@p_drive_type", NpgsqlDbType.Varchar, 30).Value = ToNullableDriveTypeParam(command.DriveType);
                        cmd.Parameters.Add("@p_has_heavy_damage_record", NpgsqlDbType.Boolean).Value = ToNullableBoolParam(command.HasHeavyDamageRecord);
                        cmd.Parameters.Add("@p_title", NpgsqlDbType.Varchar, 150).Value = command.Title.Trim();
                        cmd.Parameters.Add("@p_description", NpgsqlDbType.Text).Value = command.Description.Trim();
                        cmd.Parameters.Add("@p_price", NpgsqlDbType.Numeric).Value = command.Price;
                        cmd.Parameters.Add("@p_is_exchange_available", NpgsqlDbType.Boolean).Value = ToNullableBoolParam(command.IsExchangeAvailable);
                        cmd.Parameters.Add("@p_has_warranty", NpgsqlDbType.Boolean).Value = ToNullableBoolParam(command.HasWarranty);
                        cmd.Parameters.Add("@p_replace_images", NpgsqlDbType.Boolean).Value = command.ReplaceImages;
                        cmd.Parameters.Add("@p_image_data", NpgsqlDbType.Array | NpgsqlDbType.Bytea).Value =
                            command.ReplaceImages ? (object)command.ImageData : DBNull.Value;
                        cmd.Parameters.Add("@p_image_file_names", NpgsqlDbType.Array | NpgsqlDbType.Varchar).Value =
                            command.ReplaceImages ? (object)command.ImageFileNames : DBNull.Value;
                        cmd.Parameters.Add("@p_image_mime_types", NpgsqlDbType.Array | NpgsqlDbType.Varchar).Value =
                            command.ReplaceImages ? (object)command.ImageMimeTypes : DBNull.Value;
                        cmd.Parameters.Add("@p_image_display_orders", NpgsqlDbType.Array | NpgsqlDbType.Smallint).Value =
                            command.ReplaceImages ? (object)command.ImageDisplayOrders : DBNull.Value;
                        cmd.Parameters.Add("@p_check_concurrency", NpgsqlDbType.Boolean).Value = command.CheckConcurrency;

                        using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                        {
                            if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false) && !reader.IsDBNull(0))
                            {
                                newUpdatedAt = reader.GetFieldValue<DateTimeOffset>(0);
                            }
                        }
                    }

                    if (!newUpdatedAt.HasValue)
                    {
                        throw new InvalidOperationException("İlan güncelleme prosedürü güncel zaman damgası döndürmedi.");
                    }

                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    return newUpdatedAt.Value;
                }
                catch
                {
                    await SafeRollbackAsync(tx).ConfigureAwait(false);
                    throw;
                }
            }
        }

        /// <summary>
        /// public.sp_restrict_listing çağırarak ilana yönetici kısıtlaması uygular.
        /// </summary>
        public async Task<int> RestrictListingAsync(
            int adminUserId,
            int listingId,
            string reason,
            string note,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (adminUserId <= 0)
            {
                throw new ArgumentOutOfRangeException("adminUserId", "Geçersiz yönetici kimliği.");
            }

            if (listingId <= 0)
            {
                throw new ArgumentOutOfRangeException("listingId", "Geçersiz ilan kimliği.");
            }

            const string sql = @"
                CALL public.sp_restrict_listing(
                    @p_admin_user_id,
                    @p_listing_id,
                    @p_reason,
                    @p_note,
                    NULL
                );";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    int? moderationId = null;
                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Add("@p_admin_user_id", NpgsqlDbType.Integer).Value = adminUserId;
                        cmd.Parameters.Add("@p_listing_id", NpgsqlDbType.Integer).Value = listingId;
                        cmd.Parameters.Add("@p_reason", NpgsqlDbType.Varchar, 100).Value = ToNullableStringParam(reason);
                        cmd.Parameters.Add("@p_note", NpgsqlDbType.Varchar, 500).Value = ToNullableStringParam(note);

                        using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                        {
                            if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false) && !reader.IsDBNull(0))
                            {
                                moderationId = reader.GetInt32(0);
                            }
                        }
                    }

                    if (!moderationId.HasValue || moderationId.Value <= 0)
                    {
                        throw new InvalidOperationException("Moderasyon prosedürü geçerli bir moderasyon kimliği döndürmedi.");
                    }

                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    return moderationId.Value;
                }
                catch
                {
                    await SafeRollbackAsync(tx).ConfigureAwait(false);
                    throw;
                }
            }
        }

        /// <summary>
        /// public.sp_remove_listing_restriction çağırarak ilanın yönetici kısıtlamasını kaldırır
        /// (listings.status korunur).
        /// </summary>
        public async Task<int> RemoveListingRestrictionAsync(
            int adminUserId,
            int listingId,
            string note,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (adminUserId <= 0)
            {
                throw new ArgumentOutOfRangeException("adminUserId", "Geçersiz yönetici kimliği.");
            }

            if (listingId <= 0)
            {
                throw new ArgumentOutOfRangeException("listingId", "Geçersiz ilan kimliği.");
            }

            const string sql = @"
                CALL public.sp_remove_listing_restriction(
                    @p_admin_user_id,
                    @p_listing_id,
                    @p_note,
                    NULL
                );";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    int? moderationId = null;
                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Add("@p_admin_user_id", NpgsqlDbType.Integer).Value = adminUserId;
                        cmd.Parameters.Add("@p_listing_id", NpgsqlDbType.Integer).Value = listingId;
                        cmd.Parameters.Add("@p_note", NpgsqlDbType.Varchar, 500).Value = ToNullableStringParam(note);

                        using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                        {
                            if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false) && !reader.IsDBNull(0))
                            {
                                moderationId = reader.GetInt32(0);
                            }
                        }
                    }

                    if (!moderationId.HasValue || moderationId.Value <= 0)
                    {
                        throw new InvalidOperationException("Kısıtlama kaldırma prosedürü geçerli bir moderasyon kimliği döndürmedi.");
                    }

                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    return moderationId.Value;
                }
                catch
                {
                    await SafeRollbackAsync(tx).ConfigureAwait(false);
                    throw;
                }
            }
        }

        /// <summary>
        /// Yönetici yetkisiyle public.sp_delete_listing çağırarak ilanı ve ilişkili kayıtları siler.
        /// </summary>
        public async Task DeleteListingAsAdminAsync(
            int adminUserId,
            int listingId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (adminUserId <= 0)
            {
                throw new ArgumentOutOfRangeException("adminUserId", "Geçersiz yönetici kimliği.");
            }

            if (listingId <= 0)
            {
                throw new ArgumentOutOfRangeException("listingId", "Geçersiz ilan kimliği.");
            }

            const string sql = "CALL public.sp_delete_listing(@p_actor_user_id, @p_listing_id);";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    await AssertActiveAdminAsync(conn, tx, adminUserId, cancellationToken).ConfigureAwait(false);

                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Add("@p_actor_user_id", NpgsqlDbType.Integer).Value = adminUserId;
                        cmd.Parameters.Add("@p_listing_id", NpgsqlDbType.Integer).Value = listingId;
                        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
                    }

                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                }
                catch
                {
                    await SafeRollbackAsync(tx).ConfigureAwait(false);
                    throw;
                }
            }
        }

        private async Task AssertActiveAdminAsync(
            NpgsqlConnection conn,
            NpgsqlTransaction tx,
            int adminUserId,
            CancellationToken cancellationToken)
        {
            const string sql = "SELECT public.fn_assert_active_admin(@admin_user_id);";
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
            {
                cmd.Parameters.Add("@admin_user_id", NpgsqlDbType.Integer).Value = adminUserId;
                await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            }
        }

        private async Task<AdminListingSummary> ReadSummaryAsync(
            NpgsqlConnection conn,
            NpgsqlTransaction tx,
            CancellationToken cancellationToken)
        {
            const string sql = @"
                SELECT
                    COUNT(*)::BIGINT AS total_listings,
                    COUNT(*) FILTER (WHERE l.status = 'Active')::BIGINT AS active_listings,
                    COUNT(*) FILTER (WHERE l.status = 'Inactive')::BIGINT AS inactive_listings,
                    COUNT(*) FILTER (WHERE l.status = 'Sold')::BIGINT AS sold_listings,
                    COUNT(*) FILTER (WHERE l.moderation_status = 'Restricted')::BIGINT AS restricted_listings,
                    COUNT(*) FILTER (
                        WHERE l.status = 'Active'
                          AND l.moderation_status = 'Unrestricted'
                          AND u.status = 'Active'
                    )::BIGINT AS visible_listings
                FROM public.listings l
                INNER JOIN public.users u ON u.user_id = l.owner_id;";

            AdminListingSummary summary = new AdminListingSummary();
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
            using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
            {
                if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                {
                    summary.TotalListings = reader.GetInt64(0);
                    summary.ActiveListings = reader.GetInt64(1);
                    summary.InactiveListings = reader.GetInt64(2);
                    summary.SoldListings = reader.GetInt64(3);
                    summary.RestrictedListings = reader.GetInt64(4);
                    summary.VisibleListings = reader.GetInt64(5);
                }
            }

            return summary;
        }

        private async Task<List<AdminListingItemModel>> ReadFilteredListingsAsync(
            NpgsqlConnection conn,
            NpgsqlTransaction tx,
            AdminListingFilterCriteria filter,
            CancellationToken cancellationToken)
        {
            StringBuilder sql = new StringBuilder(@"
                SELECT
                    d.listing_id,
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
                    d.city_id,
                    d.city_name,
                    d.district_id,
                    d.district_name,
                    d.status,
                    d.moderation_status,
                    d.is_publicly_visible,
                    d.created_at,
                    d.updated_at,
                    d.seller_full_name,
                    u.email AS seller_email,
                    d.seller_status,
                    COALESCE(fc.favorite_count, 0)::BIGINT AS favorite_count,
                    d.cover_image_id,
                    rl.moderation_reason,
                    rl.moderation_note,
                    rl.moderated_at,
                    rl.admin_id,
                    rl.admin_full_name
                FROM public.vw_listing_details d
                INNER JOIN public.users u ON u.user_id = d.owner_id
                LEFT JOIN public.vw_restricted_listings rl ON rl.listing_id = d.listing_id
                LEFT JOIN public.vw_listing_favorite_counts fc ON fc.listing_id = d.listing_id
                WHERE 1 = 1");

            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, string.Empty, tx))
            {
                switch (filter.Tab)
                {
                    case AdminListingTabFilter.Active:
                        sql.Append(" AND d.status = 'Active'");
                        break;
                    case AdminListingTabFilter.Inactive:
                        sql.Append(" AND d.status = 'Inactive'");
                        break;
                    case AdminListingTabFilter.Sold:
                        sql.Append(" AND d.status = 'Sold'");
                        break;
                    case AdminListingTabFilter.Restricted:
                        sql.Append(" AND d.moderation_status = 'Restricted'");
                        break;
                }

                string search = (filter.SearchText ?? string.Empty).Trim();
                if (!string.IsNullOrEmpty(search))
                {
                    string escaped = EscapeLikePattern(search);
                    string escapedId = EscapeLikePattern(search.TrimStart('#'));
                    sql.Append(@"
                        AND (
                            CAST(d.listing_id AS TEXT) ILIKE @search_id ESCAPE '\'
                            OR CAST(d.owner_id AS TEXT) ILIKE @search_id ESCAPE '\'
                            OR d.title ILIKE @search ESCAPE '\'
                            OR d.brand_name ILIKE @search ESCAPE '\'
                            OR d.model_name ILIKE @search ESCAPE '\'
                            OR d.seller_full_name ILIKE @search ESCAPE '\'
                            OR u.email ILIKE @search ESCAPE '\'
                        )");
                    cmd.Parameters.Add("@search", NpgsqlDbType.Text).Value = "%" + escaped + "%";
                    cmd.Parameters.Add("@search_id", NpgsqlDbType.Text).Value = "%" + escapedId + "%";
                }

                if (filter.BrandId.HasValue && filter.BrandId.Value > 0)
                {
                    sql.Append(" AND d.brand_id = @brand_id");
                    cmd.Parameters.Add("@brand_id", NpgsqlDbType.Integer).Value = filter.BrandId.Value;
                }

                if (filter.ModelId.HasValue && filter.ModelId.Value > 0)
                {
                    sql.Append(" AND d.model_id = @model_id");
                    cmd.Parameters.Add("@model_id", NpgsqlDbType.Integer).Value = filter.ModelId.Value;
                }

                if (filter.SellerStatus.HasValue)
                {
                    sql.Append(" AND d.seller_status = @seller_status");
                    cmd.Parameters.Add("@seller_status", NpgsqlDbType.Varchar, 20).Value =
                        filter.SellerStatus.Value == UserStatus.Inactive ? "Inactive" : "Active";
                }

                if (filter.CityId.HasValue && filter.CityId.Value > 0)
                {
                    sql.Append(" AND d.city_id = @city_id");
                    cmd.Parameters.Add("@city_id", NpgsqlDbType.Integer).Value = filter.CityId.Value;
                }

                if (filter.MinPrice.HasValue && filter.MinPrice.Value > 0m)
                {
                    sql.Append(" AND d.price >= @min_price");
                    cmd.Parameters.Add("@min_price", NpgsqlDbType.Numeric).Value = filter.MinPrice.Value;
                }

                if (filter.MaxPrice.HasValue && filter.MaxPrice.Value > 0m)
                {
                    sql.Append(" AND d.price <= @max_price");
                    cmd.Parameters.Add("@max_price", NpgsqlDbType.Numeric).Value = filter.MaxPrice.Value;
                }

                if (filter.StartDate.HasValue)
                {
                    DateTime startLocal = DateTime.SpecifyKind(filter.StartDate.Value.Date, DateTimeKind.Local);
                    sql.Append(" AND d.created_at >= @start_date");
                    cmd.Parameters.Add("@start_date", NpgsqlDbType.TimestampTz).Value = new DateTimeOffset(startLocal);
                }

                if (filter.EndDate.HasValue)
                {
                    DateTime endExclusiveLocal = DateTime.SpecifyKind(filter.EndDate.Value.Date.AddDays(1), DateTimeKind.Local);
                    sql.Append(" AND d.created_at < @end_date_exclusive");
                    cmd.Parameters.Add("@end_date_exclusive", NpgsqlDbType.TimestampTz).Value = new DateTimeOffset(endExclusiveLocal);
                }

                sql.Append(" ORDER BY ");
                sql.Append(BuildOrderByClause(filter.SortOption));
                sql.Append(';');

                cmd.CommandText = sql.ToString();

                List<AdminListingItemModel> results = new List<AdminListingItemModel>();
                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        DateTimeOffset createdAt = reader.GetFieldValue<DateTimeOffset>(20);
                        DateTimeOffset? updatedAt = reader.IsDBNull(21) ? (DateTimeOffset?)null : reader.GetFieldValue<DateTimeOffset>(21);
                        DateTimeOffset? moderatedAt = reader.IsDBNull(29) ? (DateTimeOffset?)null : reader.GetFieldValue<DateTimeOffset>(29);

                        results.Add(new AdminListingItemModel
                        {
                            ListingId = reader.GetInt32(0),
                            OwnerId = reader.GetInt32(1),
                            VehicleId = reader.GetInt32(2),
                            BrandId = reader.GetInt32(3),
                            Brand = reader.GetString(4),
                            ModelId = reader.GetInt32(5),
                            Model = reader.GetString(6),
                            CategoryId = reader.GetInt32(7),
                            CategoryName = reader.GetString(8),
                            Title = reader.GetString(9),
                            ModelYear = reader.GetInt16(10),
                            Mileage = reader.GetInt32(11),
                            Price = reader.GetDecimal(12),
                            CityId = reader.GetInt32(13),
                            City = reader.GetString(14),
                            DistrictId = reader.GetInt32(15),
                            District = reader.GetString(16),
                            Status = ParseListingStatus(reader.GetString(17)),
                            ModerationStatus = ParseModerationStatus(reader.GetString(18)),
                            IsPubliclyVisible = reader.GetBoolean(19),
                            ListingDate = createdAt.UtcDateTime,
                            UpdatedAt = updatedAt.HasValue ? updatedAt.Value.UtcDateTime : (DateTime?)null,
                            ConcurrencyUpdatedAt = updatedAt,
                            SellerName = reader.GetString(22),
                            SellerEmail = reader.GetString(23),
                            SellerStatus = ParseUserStatus(reader.GetString(24)),
                            FavoriteCount = reader.GetInt64(25),
                            CoverImageId = reader.IsDBNull(26) ? (int?)null : reader.GetInt32(26),
                            ModerationReason = reader.IsDBNull(27) ? null : reader.GetString(27),
                            ModerationNote = reader.IsDBNull(28) ? null : reader.GetString(28),
                            ModeratedAt = moderatedAt.HasValue ? moderatedAt.Value.UtcDateTime : (DateTime?)null,
                            ModeratedByUserId = reader.IsDBNull(30) ? (int?)null : reader.GetInt32(30),
                            ModeratedByAdminName = reader.IsDBNull(31) ? null : reader.GetString(31)
                        });
                    }
                }

                return results;
            }
        }

        private async Task<List<ModerationHistoryEntryModel>> ReadModerationHistoryInternalAsync(
            NpgsqlConnection conn,
            NpgsqlTransaction tx,
            int listingId,
            CancellationToken cancellationToken)
        {
            const string sql = @"
                SELECT
                    mh.moderation_id,
                    mh.listing_id,
                    mh.admin_id,
                    BTRIM(a.first_name || ' ' || a.last_name) AS admin_full_name,
                    mh.action_type,
                    mh.reason,
                    mh.note,
                    mh.created_at
                FROM public.moderation_history mh
                INNER JOIN public.users a ON a.user_id = mh.admin_id
                WHERE mh.listing_id = @listing_id
                ORDER BY mh.created_at DESC, mh.moderation_id DESC;";

            List<ModerationHistoryEntryModel> results = new List<ModerationHistoryEntryModel>();
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
            {
                cmd.Parameters.Add("@listing_id", NpgsqlDbType.Integer).Value = listingId;

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        DateTimeOffset createdAt = reader.GetFieldValue<DateTimeOffset>(7);
                        results.Add(new ModerationHistoryEntryModel
                        {
                            ModerationId = reader.GetInt32(0),
                            ListingId = reader.GetInt32(1),
                            AdminId = reader.GetInt32(2),
                            AdminFullName = reader.GetString(3),
                            ActionType = reader.GetString(4),
                            Reason = reader.IsDBNull(5) ? null : reader.GetString(5),
                            Note = reader.IsDBNull(6) ? null : reader.GetString(6),
                            CreatedAt = createdAt.UtcDateTime
                        });
                    }
                }
            }

            return results;
        }

        private static ListingDetailModel ReadListingDetail(NpgsqlDataReader reader, out long favoriteCount)
        {
            DateTimeOffset createdAtOffset = reader.GetFieldValue<DateTimeOffset>(17);
            DateTimeOffset? updatedAtOffset = reader.IsDBNull(18)
                ? (DateTimeOffset?)null
                : reader.GetFieldValue<DateTimeOffset>(18);
            DateTimeOffset? sellerMembershipOffset = reader.IsDBNull(38)
                ? (DateTimeOffset?)null
                : reader.GetFieldValue<DateTimeOffset>(38);
            DateTimeOffset? moderatedAtOffset = reader.IsDBNull(43)
                ? (DateTimeOffset?)null
                : reader.GetFieldValue<DateTimeOffset>(43);
            int? coverImageId = reader.IsDBNull(40) ? (int?)null : reader.GetInt32(40);
            bool isPubliclyVisible = reader.GetBoolean(14);
            favoriteCount = reader.GetInt64(45);

            ListingPreviewModel preview = new ListingPreviewModel
            {
                Id = reader.GetInt32(0),
                OwnerId = reader.GetInt32(1),
                VehicleId = reader.GetInt32(2),
                BrandId = reader.GetInt32(3),
                Brand = reader.GetString(4),
                VehicleModelId = reader.GetInt32(5),
                Model = reader.GetString(6),
                CategoryId = reader.GetInt32(7),
                CategoryName = reader.GetString(8),
                Title = reader.GetString(9),
                Price = reader.GetDecimal(11),
                Status = ParseListingStatus(reader.GetString(12)),
                ModerationStatus = ParseModerationStatus(reader.GetString(13)),
                IsPubliclyVisible = isPubliclyVisible,
                ListingDate = createdAtOffset.UtcDateTime,
                UpdatedAt = updatedAtOffset.HasValue ? updatedAtOffset.Value.UtcDateTime : (DateTime?)null,
                ConcurrencyUpdatedAt = updatedAtOffset,
                ModelYear = reader.GetInt16(20),
                Mileage = reader.GetInt32(21),
                FuelType = reader.GetString(22),
                Transmission = reader.GetString(23),
                BodyType = reader.GetString(24),
                Color = reader.GetString(25),
                VehicleCondition = reader.GetString(26),
                CityId = reader.GetInt32(31),
                City = reader.GetString(32),
                DistrictId = reader.GetInt32(33),
                District = reader.GetString(34),
                CoverImageId = coverImageId,
                ModerationReason = reader.IsDBNull(41) ? null : reader.GetString(41),
                ModerationNote = reader.IsDBNull(42) ? null : reader.GetString(42),
                ModeratedAt = moderatedAtOffset.HasValue ? moderatedAtOffset.Value.UtcDateTime : (DateTime?)null,
                ModeratedByUserId = reader.IsDBNull(44) ? (int?)null : reader.GetInt32(44)
            };

            return new ListingDetailModel
            {
                Preview = preview,
                Description = reader.GetString(10),
                IsPubliclyVisible = isPubliclyVisible,
                IsExchangeAvailable = reader.IsDBNull(15) ? (bool?)null : reader.GetBoolean(15),
                HasWarranty = reader.IsDBNull(16) ? (bool?)null : reader.GetBoolean(16),
                ConcurrencyUpdatedAt = updatedAtOffset,
                TrimLevel = reader.IsDBNull(19) ? null : reader.GetString(19),
                BodyType = preview.BodyType,
                Color = preview.Color,
                VehicleCondition = preview.VehicleCondition,
                EngineDisplacementCc = reader.IsDBNull(27) ? (int?)null : reader.GetInt32(27),
                EnginePowerHp = reader.IsDBNull(28) ? (int?)null : reader.GetInt32(28),
                DriveType = reader.IsDBNull(29) ? null : reader.GetString(29),
                HasHeavyDamageRecord = reader.IsDBNull(30) ? (bool?)null : reader.GetBoolean(30),
                District = preview.District,
                SellerName = reader.GetString(35),
                SellerType = "Bireysel Satıcı",
                SellerPhone = reader.GetString(36),
                SellerStatus = ParseUserStatus(reader.GetString(37)),
                SellerMembershipDate = sellerMembershipOffset.HasValue ? sellerMembershipOffset.Value.UtcDateTime : (DateTime?)null,
                ImageCount = reader.GetInt32(39),
                CoverImageId = coverImageId
            };
        }

        private static ListingBinaryImage ReadBinaryImage(NpgsqlDataReader reader)
        {
            return new ListingBinaryImage
            {
                ImageId = reader.GetInt32(0),
                ListingId = reader.GetInt32(1),
                ImageData = reader.IsDBNull(2) ? null : reader.GetFieldValue<byte[]>(2),
                FileName = reader.IsDBNull(3) ? null : reader.GetString(3),
                MimeType = reader.IsDBNull(4) ? null : reader.GetString(4),
                DisplayOrder = reader.GetInt16(5)
            };
        }

        private static string BuildOrderByClause(AdminListingSortOption sortOption)
        {
            switch (sortOption)
            {
                case AdminListingSortOption.Oldest:
                    return "d.created_at ASC, d.listing_id ASC";
                case AdminListingSortOption.PriceAsc:
                    return "d.price ASC, d.created_at DESC, d.listing_id DESC";
                case AdminListingSortOption.PriceDesc:
                    return "d.price DESC, d.created_at DESC, d.listing_id DESC";
                case AdminListingSortOption.YearAsc:
                    return "d.model_year ASC, d.created_at DESC, d.listing_id DESC";
                case AdminListingSortOption.YearDesc:
                    return "d.model_year DESC, d.created_at DESC, d.listing_id DESC";
                case AdminListingSortOption.MileageAsc:
                    return "d.mileage ASC, d.created_at DESC, d.listing_id DESC";
                case AdminListingSortOption.MileageDesc:
                    return "d.mileage DESC, d.created_at DESC, d.listing_id DESC";
                default:
                    return "d.created_at DESC, d.listing_id DESC";
            }
        }

        private static string EscapeLikePattern(string input)
        {
            return input.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
        }

        private static ListingStatus ParseListingStatus(string status)
        {
            if (string.Equals(status, "Inactive", StringComparison.OrdinalIgnoreCase))
            {
                return ListingStatus.Inactive;
            }

            if (string.Equals(status, "Sold", StringComparison.OrdinalIgnoreCase))
            {
                return ListingStatus.Sold;
            }

            return ListingStatus.Active;
        }

        private static ListingModerationStatus ParseModerationStatus(string status)
        {
            return string.Equals(status, "Restricted", StringComparison.OrdinalIgnoreCase)
                ? ListingModerationStatus.Restricted
                : ListingModerationStatus.Unrestricted;
        }

        private static UserStatus ParseUserStatus(string status)
        {
            return string.Equals(status, "Inactive", StringComparison.OrdinalIgnoreCase)
                ? UserStatus.Inactive
                : UserStatus.Active;
        }

        private static object ToNullableStringParam(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }

        private static object ToNullableDriveTypeParam(string value)
        {
            if (string.IsNullOrWhiteSpace(value) ||
                string.Equals(value.Trim(), "Belirtilmemiş", StringComparison.OrdinalIgnoreCase))
            {
                return DBNull.Value;
            }

            return value.Trim();
        }

        private static object ToNullableIntParam(int? value)
        {
            return value.HasValue ? (object)value.Value : DBNull.Value;
        }

        private static object ToNullableBoolParam(bool? value)
        {
            return value.HasValue ? (object)value.Value : DBNull.Value;
        }

        private static async Task SafeRollbackAsync(NpgsqlTransaction tx)
        {
            if (tx == null)
            {
                return;
            }

            try
            {
                await tx.RollbackAsync().ConfigureAwait(false);
            }
            catch
            {
                // Bağlantı koptuysa sunucu tarafı zaten transaction'ı geri alır.
            }
        }
    }
}
