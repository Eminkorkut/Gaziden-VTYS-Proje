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
    /// PostgreSQL vw_visible_listings, vw_listing_details ve listing_images üzerinde
    /// Faz 6.4.3 kapsamındaki salt okunur ilan listeleme, detay ve görsel sorgularını yürütür.
    /// </summary>
    public sealed class ListingRepository
    {
        private const int CoverBatchSize = 50;

        private readonly DbConnectionFactory _connectionFactory;

        public ListingRepository(DbConnectionFactory connectionFactory)
        {
            if (connectionFactory == null)
            {
                throw new ArgumentNullException("connectionFactory");
            }

            _connectionFactory = connectionFactory;
        }

        /// <summary>
        /// public.vw_visible_listings üzerinden toplam görünür ilan sayısını döndürür.
        /// </summary>
        public async Task<long> GetVisibleListingsCountAsync(
            CancellationToken cancellationToken = default(CancellationToken))
        {
            const string sql = "SELECT COUNT(*) FROM public.vw_visible_listings;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql))
            {
                object scalar = await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
                return Convert.ToInt64(scalar);
            }
        }

        /// <summary>
        /// public.vw_visible_listings üzerinden arama, filtreleme ve beyaz listeli sıralama ile
        /// görünür ilanları döndürür (BYTEA içermez).
        /// </summary>
        public async Task<List<ListingPreviewModel>> GetVisibleListingsAsync(
            ListingFilterCriteria criteria = null,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            ListingFilterCriteria filter = criteria ?? new ListingFilterCriteria();
            string validationError = filter.Validate();
            if (validationError != null)
            {
                throw new ArgumentException(validationError, "criteria");
            }

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(@"
                SELECT
                    vl.listing_id,
                    vl.owner_id,
                    vl.vehicle_id,
                    vl.brand_id,
                    vl.brand_name,
                    vl.model_id,
                    vl.model_name,
                    vl.category_id,
                    vl.category_name,
                    vl.title,
                    vl.model_year,
                    vl.mileage,
                    vl.price,
                    vl.fuel_type,
                    vl.transmission,
                    vl.body_type,
                    vl.color,
                    vl.vehicle_condition,
                    vl.city_id,
                    vl.city_name,
                    vl.district_id,
                    vl.district_name,
                    vl.status,
                    vl.moderation_status,
                    vl.created_at,
                    vl.updated_at,
                    vl.cover_image_id
                FROM public.vw_visible_listings vl
                WHERE 1 = 1");

            List<NpgsqlParameter> parameters = new List<NpgsqlParameter>();

            if (!string.IsNullOrWhiteSpace(filter.SearchQuery))
            {
                string escaped = EscapeLikePattern(filter.SearchQuery.Trim());
                sql.AppendLine(@"
                  AND (
                      LOWER(TRANSLATE(vl.title, 'Iİ', 'ıi')) LIKE LOWER(TRANSLATE(@search_pattern, 'Iİ', 'ıi')) ESCAPE '\'
                      OR LOWER(TRANSLATE(vl.brand_name, 'Iİ', 'ıi')) LIKE LOWER(TRANSLATE(@search_pattern, 'Iİ', 'ıi')) ESCAPE '\'
                      OR LOWER(TRANSLATE(vl.model_name, 'Iİ', 'ıi')) LIKE LOWER(TRANSLATE(@search_pattern, 'Iİ', 'ıi')) ESCAPE '\'
                  )");
                NpgsqlParameter p = new NpgsqlParameter("@search_pattern", NpgsqlDbType.Text);
                p.Value = "%" + escaped + "%";
                parameters.Add(p);
            }

            if (filter.BrandId.HasValue)
            {
                sql.AppendLine("  AND vl.brand_id = @brand_id");
                NpgsqlParameter p = new NpgsqlParameter("@brand_id", NpgsqlDbType.Integer);
                p.Value = filter.BrandId.Value;
                parameters.Add(p);
            }

            if (filter.ModelId.HasValue)
            {
                sql.AppendLine("  AND vl.model_id = @model_id");
                NpgsqlParameter p = new NpgsqlParameter("@model_id", NpgsqlDbType.Integer);
                p.Value = filter.ModelId.Value;
                parameters.Add(p);
            }

            if (filter.MinPrice.HasValue && filter.MinPrice.Value > 0)
            {
                sql.AppendLine("  AND vl.price >= @min_price");
                NpgsqlParameter p = new NpgsqlParameter("@min_price", NpgsqlDbType.Numeric);
                p.Value = filter.MinPrice.Value;
                parameters.Add(p);
            }

            if (filter.MaxPrice.HasValue && filter.MaxPrice.Value > 0)
            {
                sql.AppendLine("  AND vl.price <= @max_price");
                NpgsqlParameter p = new NpgsqlParameter("@max_price", NpgsqlDbType.Numeric);
                p.Value = filter.MaxPrice.Value;
                parameters.Add(p);
            }

            if (filter.MinModelYear.HasValue)
            {
                sql.AppendLine("  AND vl.model_year >= @min_year");
                NpgsqlParameter p = new NpgsqlParameter("@min_year", NpgsqlDbType.Smallint);
                p.Value = (short)filter.MinModelYear.Value;
                parameters.Add(p);
            }

            if (filter.MaxModelYear.HasValue)
            {
                sql.AppendLine("  AND vl.model_year <= @max_year");
                NpgsqlParameter p = new NpgsqlParameter("@max_year", NpgsqlDbType.Smallint);
                p.Value = (short)filter.MaxModelYear.Value;
                parameters.Add(p);
            }

            if (!string.IsNullOrWhiteSpace(filter.FuelType))
            {
                sql.AppendLine("  AND vl.fuel_type = @fuel_type");
                NpgsqlParameter p = new NpgsqlParameter("@fuel_type", NpgsqlDbType.Varchar, 30);
                p.Value = filter.FuelType.Trim();
                parameters.Add(p);
            }

            if (!string.IsNullOrWhiteSpace(filter.Transmission))
            {
                sql.AppendLine("  AND vl.transmission = @transmission");
                NpgsqlParameter p = new NpgsqlParameter("@transmission", NpgsqlDbType.Varchar, 30);
                p.Value = filter.Transmission.Trim();
                parameters.Add(p);
            }

            if (filter.CityId.HasValue)
            {
                sql.AppendLine("  AND vl.city_id = @city_id");
                NpgsqlParameter p = new NpgsqlParameter("@city_id", NpgsqlDbType.Integer);
                p.Value = filter.CityId.Value;
                parameters.Add(p);
            }

            if (filter.DistrictId.HasValue)
            {
                sql.AppendLine("  AND vl.district_id = @district_id");
                NpgsqlParameter p = new NpgsqlParameter("@district_id", NpgsqlDbType.Integer);
                p.Value = filter.DistrictId.Value;
                parameters.Add(p);
            }

            sql.AppendLine(ResolveOrderByClause(filter.SortBy));

            List<ListingPreviewModel> results = new List<ListingPreviewModel>();

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql.ToString()))
            {
                for (int i = 0; i < parameters.Count; i++)
                {
                    cmd.Parameters.Add(parameters[i]);
                }

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        DateTimeOffset createdAtOffset = reader.GetFieldValue<DateTimeOffset>(24);
                        DateTimeOffset? updatedAtOffset = reader.IsDBNull(25)
                            ? (DateTimeOffset?)null
                            : reader.GetFieldValue<DateTimeOffset>(25);

                        results.Add(new ListingPreviewModel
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
                            ModelYear = reader.GetInt16(10),
                            Mileage = reader.GetInt32(11),
                            Price = reader.GetDecimal(12),
                            FuelType = reader.GetString(13),
                            Transmission = reader.GetString(14),
                            BodyType = reader.GetString(15),
                            Color = reader.GetString(16),
                            VehicleCondition = reader.GetString(17),
                            CityId = reader.GetInt32(18),
                            City = reader.GetString(19),
                            DistrictId = reader.GetInt32(20),
                            District = reader.GetString(21),
                            Status = ParseListingStatus(reader.GetString(22)),
                            ModerationStatus = ParseModerationStatus(reader.GetString(23)),
                            IsPubliclyVisible = true,
                            ListingDate = createdAtOffset.UtcDateTime,
                            UpdatedAt = updatedAtOffset.HasValue ? updatedAtOffset.Value.UtcDateTime : (DateTime?)null,
                            ConcurrencyUpdatedAt = updatedAtOffset,
                            CoverImageId = reader.IsDBNull(26) ? (int?)null : reader.GetInt32(26)
                        });
                    }
                }
            }

            return results;
        }

        /// <summary>
        /// Yalnızca güncel olarak görünür (is_publicly_visible = TRUE) ilanların detayını
        /// public.vw_listing_details üzerinden okur; görünür olmayan ilanlarda null döner.
        /// </summary>
        public async Task<ListingDetailModel> GetVisibleListingDetailByIdAsync(
            int listingId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (listingId <= 0)
            {
                return null;
            }

            const string sql = @"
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
                    d.cover_image_id
                FROM public.vw_listing_details d
                WHERE d.listing_id = @listing_id
                  AND d.is_publicly_visible = TRUE;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql))
            {
                cmd.Parameters.Add("@listing_id", NpgsqlDbType.Integer).Value = listingId;

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    if (!await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        return null;
                    }

                    DateTimeOffset createdAtOffset = reader.GetFieldValue<DateTimeOffset>(17);
                    DateTimeOffset? updatedAtOffset = reader.IsDBNull(18)
                        ? (DateTimeOffset?)null
                        : reader.GetFieldValue<DateTimeOffset>(18);
                    DateTimeOffset? sellerMembershipOffset = reader.IsDBNull(38)
                        ? (DateTimeOffset?)null
                        : reader.GetFieldValue<DateTimeOffset>(38);
                    int? coverImageId = reader.IsDBNull(40) ? (int?)null : reader.GetInt32(40);
                    bool isPubliclyVisible = reader.GetBoolean(14);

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
                        CoverImageId = coverImageId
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
            }
        }

        /// <summary>
        /// Verilen görünür ilan kimlikleri için yalnızca display_order = 1 kapak görsellerini
        /// kontrollü parçalar halinde (N+1 olmadan) okur; vw_visible_listings JOIN ile görünürlüğü doğrular.
        /// </summary>
        public async Task<Dictionary<int, ListingBinaryImage>> GetCoverImagesByListingIdsAsync(
            int[] listingIds,
            CancellationToken cancellationToken = default(CancellationToken))
        {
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
                INNER JOIN public.vw_visible_listings vl ON vl.listing_id = li.listing_id
                WHERE li.listing_id = ANY(@listing_ids)
                  AND li.display_order = 1;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            {
                for (int offset = 0; offset < distinctValidIds.Count; offset += CoverBatchSize)
                {
                    int batchCount = Math.Min(CoverBatchSize, distinctValidIds.Count - offset);
                    int[] batch = new int[batchCount];
                    distinctValidIds.CopyTo(offset, batch, 0, batchCount);

                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql))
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
            }

            return results;
        }

        /// <summary>
        /// Yalnızca güncel olarak görünür bir ilanın tüm galeri görsellerini display_order sırasıyla okur.
        /// </summary>
        public async Task<List<ListingBinaryImage>> GetVisibleGalleryImagesByListingIdAsync(
            int listingId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            List<ListingBinaryImage> results = new List<ListingBinaryImage>();
            if (listingId <= 0)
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
                INNER JOIN public.vw_visible_listings vl ON vl.listing_id = li.listing_id
                WHERE li.listing_id = @listing_id
                ORDER BY li.display_order ASC, li.image_id ASC;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql))
            {
                cmd.Parameters.Add("@listing_id", NpgsqlDbType.Integer).Value = listingId;

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        results.Add(ReadBinaryImage(reader));
                    }
                }
            }

            return results;
        }

        /// <summary>
        /// Yalnızca ilgili sahibine (owner_id = @owner_id) ait tüm durumlardaki (Active, Inactive, Sold, Restricted)
        /// ilanları moderasyon nedeni ve kapak metadata bilgisiyle birlikte listeler (BYTEA içermez).
        /// </summary>
        public async Task<List<ListingPreviewModel>> GetOwnerListingsAsync(
            int ownerId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            List<ListingPreviewModel> results = new List<ListingPreviewModel>();
            if (ownerId <= 0)
            {
                return results;
            }

            const string sql = @"
                SELECT
                    l.listing_id,
                    l.owner_id,
                    l.vehicle_id,
                    b.brand_id,
                    b.name                       AS brand_name,
                    vm.model_id,
                    vm.name                      AS model_name,
                    vc.category_id,
                    vc.name                      AS category_name,
                    l.title,
                    v.model_year,
                    v.mileage,
                    l.price,
                    v.fuel_type,
                    v.transmission,
                    v.body_type,
                    v.color,
                    v.vehicle_condition,
                    c.city_id,
                    c.name                       AS city_name,
                    d.district_id,
                    d.name                       AS district_name,
                    l.status,
                    l.moderation_status,
                    l.created_at,
                    l.updated_at,
                    ci.image_id                  AS cover_image_id,
                    rl.moderation_reason,
                    rl.moderation_note,
                    rl.moderated_at,
                    rl.admin_id,
                    (l.status = 'Active' AND l.moderation_status = 'Unrestricted' AND u.status = 'Active') AS is_publicly_visible
                FROM public.listings l
                INNER JOIN public.users u               ON u.user_id      = l.owner_id
                INNER JOIN public.vehicles v            ON v.vehicle_id   = l.vehicle_id
                INNER JOIN public.vehicle_models vm     ON vm.model_id    = v.model_id
                INNER JOIN public.brands b              ON b.brand_id     = vm.brand_id
                INNER JOIN public.vehicle_categories vc ON vc.category_id = v.category_id
                INNER JOIN public.districts d           ON d.district_id  = l.district_id
                INNER JOIN public.cities c              ON c.city_id      = d.city_id
                LEFT JOIN public.listing_images ci
                    ON ci.listing_id = l.listing_id
                   AND ci.display_order = 1
                LEFT JOIN public.vw_restricted_listings rl
                    ON rl.listing_id = l.listing_id
                WHERE l.owner_id = @owner_id
                ORDER BY l.created_at DESC, l.listing_id DESC;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql))
            {
                cmd.Parameters.Add("@owner_id", NpgsqlDbType.Integer).Value = ownerId;

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        DateTimeOffset createdAtOffset = reader.GetFieldValue<DateTimeOffset>(24);
                        DateTimeOffset? updatedAtOffset = reader.IsDBNull(25)
                            ? (DateTimeOffset?)null
                            : reader.GetFieldValue<DateTimeOffset>(25);
                        DateTimeOffset? moderatedAtOffset = reader.IsDBNull(29)
                            ? (DateTimeOffset?)null
                            : reader.GetFieldValue<DateTimeOffset>(29);

                        results.Add(new ListingPreviewModel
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
                            ModelYear = reader.GetInt16(10),
                            Mileage = reader.GetInt32(11),
                            Price = reader.GetDecimal(12),
                            FuelType = reader.GetString(13),
                            Transmission = reader.GetString(14),
                            BodyType = reader.GetString(15),
                            Color = reader.GetString(16),
                            VehicleCondition = reader.GetString(17),
                            CityId = reader.GetInt32(18),
                            City = reader.GetString(19),
                            DistrictId = reader.GetInt32(20),
                            District = reader.GetString(21),
                            Status = ParseListingStatus(reader.GetString(22)),
                            ModerationStatus = ParseModerationStatus(reader.GetString(23)),
                            ListingDate = createdAtOffset.UtcDateTime,
                            UpdatedAt = updatedAtOffset.HasValue ? updatedAtOffset.Value.UtcDateTime : (DateTime?)null,
                            ConcurrencyUpdatedAt = updatedAtOffset,
                            CoverImageId = reader.IsDBNull(26) ? (int?)null : reader.GetInt32(26),
                            ModerationReason = reader.IsDBNull(27) ? null : reader.GetString(27),
                            ModerationNote = reader.IsDBNull(28) ? null : reader.GetString(28),
                            ModeratedAt = moderatedAtOffset.HasValue ? moderatedAtOffset.Value.UtcDateTime : (DateTime?)null,
                            ModeratedByUserId = reader.IsDBNull(30) ? (int?)null : reader.GetInt32(30),
                            IsPubliclyVisible = reader.GetBoolean(31)
                        });
                    }
                }
            }

            return results;
        }

        /// <summary>
        /// Yalnızca ilgili sahibine (owner_id = @owner_id) ait ilanların display_order = 1 kapak görsellerini toplu okur.
        /// </summary>
        public async Task<Dictionary<int, ListingBinaryImage>> GetOwnerCoverImagesByListingIdsAsync(
            int ownerId,
            int[] listingIds,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            Dictionary<int, ListingBinaryImage> results = new Dictionary<int, ListingBinaryImage>();
            if (ownerId <= 0 || listingIds == null || listingIds.Length == 0)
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
                INNER JOIN public.listings l ON l.listing_id = li.listing_id
                WHERE l.owner_id = @owner_id
                  AND li.listing_id = ANY(@listing_ids)
                  AND li.display_order = 1;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            {
                for (int offset = 0; offset < distinctValidIds.Count; offset += CoverBatchSize)
                {
                    int batchCount = Math.Min(CoverBatchSize, distinctValidIds.Count - offset);
                    int[] batch = new int[batchCount];
                    distinctValidIds.CopyTo(offset, batch, 0, batchCount);

                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql))
                    {
                        cmd.Parameters.Add("@owner_id", NpgsqlDbType.Integer).Value = ownerId;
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
            }

            return results;
        }

        /// <summary>
        /// Yalnızca ilgili sahibine (owner_id = @owner_id) ait bir ilanın tam detayını
        /// (pasif/satılmış/kısıtlı olsa dahi) public.vw_listing_details üzerinden okur.
        /// </summary>
        public async Task<ListingDetailModel> GetOwnerListingDetailByIdAsync(
            int ownerId,
            int listingId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (ownerId <= 0 || listingId <= 0)
            {
                return null;
            }

            const string sql = @"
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
                    rl.admin_id
                FROM public.vw_listing_details d
                LEFT JOIN public.vw_restricted_listings rl ON rl.listing_id = d.listing_id
                WHERE d.listing_id = @listing_id
                  AND d.owner_id = @owner_id;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql))
            {
                cmd.Parameters.Add("@listing_id", NpgsqlDbType.Integer).Value = listingId;
                cmd.Parameters.Add("@owner_id", NpgsqlDbType.Integer).Value = ownerId;

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    if (!await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        return null;
                    }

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
            }
        }

        /// <summary>
        /// Yalnızca ilgili sahibine (owner_id = @owner_id) ait ilanın galeri görsellerini display_order sırasıyla okur.
        /// </summary>
        public async Task<List<ListingBinaryImage>> GetOwnerGalleryImagesByListingIdAsync(
            int ownerId,
            int listingId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            List<ListingBinaryImage> results = new List<ListingBinaryImage>();
            if (ownerId <= 0 || listingId <= 0)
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
                INNER JOIN public.listings l ON l.listing_id = li.listing_id
                WHERE li.listing_id = @listing_id
                  AND l.owner_id = @owner_id
                ORDER BY li.display_order ASC, li.image_id ASC;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql))
            {
                cmd.Parameters.Add("@listing_id", NpgsqlDbType.Integer).Value = listingId;
                cmd.Parameters.Add("@owner_id", NpgsqlDbType.Integer).Value = ownerId;

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        results.Add(ReadBinaryImage(reader));
                    }
                }
            }

            return results;
        }

        /// <summary>
        /// public.sp_create_listing (25 IN, 2 OUT) çağırarak vehicles + listings + listing_images
        /// kayıtlarını tek atomik transaction içinde oluşturur ve CommitAsync tamamlandıktan sonra döner.
        /// </summary>
        public async Task<CreateListingDbResult> CreateListingAsync(
            int actorUserId,
            CreateListingDbCommand command,
            CancellationToken cancellationToken = default(CancellationToken),
            NpgsqlConnection existingConnection = null,
            NpgsqlTransaction existingTransaction = null)
        {
            if (actorUserId <= 0)
            {
                throw new ArgumentOutOfRangeException("actorUserId", "Geçersiz kullanıcı kimliği.");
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
                CALL public.sp_create_listing(
                    @p_actor_user_id,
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
                    @p_image_data,
                    @p_image_file_names,
                    @p_image_mime_types,
                    @p_image_display_orders,
                    NULL,
                    NULL
                );";

            bool ownsConnection = existingConnection == null;
            NpgsqlConnection conn = ownsConnection
                ? await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false)
                : existingConnection;

            try
            {
                bool ownsTransaction = existingTransaction == null;
                NpgsqlTransaction tx = ownsTransaction
                    ? conn.BeginTransaction(IsolationLevel.ReadCommitted)
                    : existingTransaction;

                try
                {
                    CreateListingDbResult result = null;

                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Add("@p_actor_user_id", NpgsqlDbType.Integer).Value = actorUserId;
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
                        cmd.Parameters.Add("@p_image_data", NpgsqlDbType.Array | NpgsqlDbType.Bytea).Value = command.ImageData;
                        cmd.Parameters.Add("@p_image_file_names", NpgsqlDbType.Array | NpgsqlDbType.Varchar).Value = command.ImageFileNames;
                        cmd.Parameters.Add("@p_image_mime_types", NpgsqlDbType.Array | NpgsqlDbType.Varchar).Value = command.ImageMimeTypes;
                        cmd.Parameters.Add("@p_image_display_orders", NpgsqlDbType.Array | NpgsqlDbType.Smallint).Value = command.ImageDisplayOrders;

                        using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                        {
                            if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                            {
                                result = new CreateListingDbResult
                                {
                                    ListingId = reader.GetInt32(0),
                                    VehicleId = reader.GetInt32(1)
                                };
                            }
                        }
                    }

                    if (result == null || result.ListingId <= 0)
                    {
                        throw new InvalidOperationException("İlan oluşturma prosedürü geçerli bir ilan kimliği döndürmedi.");
                    }

                    if (ownsTransaction)
                    {
                        await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    }

                    return result;
                }
                catch
                {
                    if (ownsTransaction)
                    {
                        await SafeRollbackAsync(tx).ConfigureAwait(false);
                    }
                    throw;
                }
                finally
                {
                    if (ownsTransaction)
                    {
                        tx.Dispose();
                    }
                }
            }
            finally
            {
                if (ownsConnection)
                {
                    conn.Dispose();
                }
            }
        }

        /// <summary>
        /// public.sp_update_listing (29 IN, 1 OUT) çağırarak ilanı, taşıtı ve isteğe bağlı
        /// fotoğraf koleksiyonunu optimistic concurrency korumasıyla atomik günceller.
        /// </summary>
        public async Task<DateTimeOffset> UpdateListingAsync(
            int actorUserId,
            UpdateListingDbCommand command,
            CancellationToken cancellationToken = default(CancellationToken),
            NpgsqlConnection existingConnection = null,
            NpgsqlTransaction existingTransaction = null)
        {
            if (actorUserId <= 0)
            {
                throw new ArgumentOutOfRangeException("actorUserId", "Geçersiz kullanıcı kimliği.");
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

            bool ownsConnection = existingConnection == null;
            NpgsqlConnection conn = ownsConnection
                ? await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false)
                : existingConnection;

            try
            {
                bool ownsTransaction = existingTransaction == null;
                NpgsqlTransaction tx = ownsTransaction
                    ? conn.BeginTransaction(IsolationLevel.ReadCommitted)
                    : existingTransaction;

                try
                {
                    DateTimeOffset? newUpdatedAt = null;

                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Add("@p_actor_user_id", NpgsqlDbType.Integer).Value = actorUserId;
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

                    if (ownsTransaction)
                    {
                        await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    }

                    return newUpdatedAt.Value;
                }
                catch
                {
                    if (ownsTransaction)
                    {
                        await SafeRollbackAsync(tx).ConfigureAwait(false);
                    }
                    throw;
                }
                finally
                {
                    if (ownsTransaction)
                    {
                        tx.Dispose();
                    }
                }
            }
            finally
            {
                if (ownsConnection)
                {
                    conn.Dispose();
                }
            }
        }

        /// <summary>
        /// public.sp_delete_listing çağırarak ilanı (CASCADE ilişkileriyle) ve bağlı taşıtı atomik siler.
        /// </summary>
        public async Task DeleteListingAsync(
            int actorUserId,
            int listingId,
            CancellationToken cancellationToken = default(CancellationToken),
            NpgsqlConnection existingConnection = null,
            NpgsqlTransaction existingTransaction = null)
        {
            if (actorUserId <= 0)
            {
                throw new ArgumentOutOfRangeException("actorUserId", "Geçersiz kullanıcı kimliği.");
            }

            if (listingId <= 0)
            {
                throw new ArgumentOutOfRangeException("listingId", "Geçersiz ilan kimliği.");
            }

            const string sql = "CALL public.sp_delete_listing(@p_actor_user_id, @p_listing_id);";

            bool ownsConnection = existingConnection == null;
            NpgsqlConnection conn = ownsConnection
                ? await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false)
                : existingConnection;

            try
            {
                bool ownsTransaction = existingTransaction == null;
                NpgsqlTransaction tx = ownsTransaction
                    ? conn.BeginTransaction(IsolationLevel.ReadCommitted)
                    : existingTransaction;

                try
                {
                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Add("@p_actor_user_id", NpgsqlDbType.Integer).Value = actorUserId;
                        cmd.Parameters.Add("@p_listing_id", NpgsqlDbType.Integer).Value = listingId;
                        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
                    }

                    if (ownsTransaction)
                    {
                        await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    }
                }
                catch
                {
                    if (ownsTransaction)
                    {
                        await SafeRollbackAsync(tx).ConfigureAwait(false);
                    }
                    throw;
                }
                finally
                {
                    if (ownsTransaction)
                    {
                        tx.Dispose();
                    }
                }
            }
            finally
            {
                if (ownsConnection)
                {
                    conn.Dispose();
                }
            }
        }

        /// <summary>
        /// public.sp_change_listing_status çağırarak ilan sahibinin Active/Inactive/Sold geçişini atomik uygular.
        /// </summary>
        public async Task ChangeListingStatusAsync(
            int actorUserId,
            int listingId,
            ListingStatus newStatus,
            CancellationToken cancellationToken = default(CancellationToken),
            NpgsqlConnection existingConnection = null,
            NpgsqlTransaction existingTransaction = null)
        {
            if (actorUserId <= 0)
            {
                throw new ArgumentOutOfRangeException("actorUserId", "Geçersiz kullanıcı kimliği.");
            }

            if (listingId <= 0)
            {
                throw new ArgumentOutOfRangeException("listingId", "Geçersiz ilan kimliği.");
            }

            string statusText = FormatListingStatusForDb(newStatus);
            const string sql = "CALL public.sp_change_listing_status(@p_actor_user_id, @p_listing_id, @p_new_status);";

            bool ownsConnection = existingConnection == null;
            NpgsqlConnection conn = ownsConnection
                ? await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false)
                : existingConnection;

            try
            {
                bool ownsTransaction = existingTransaction == null;
                NpgsqlTransaction tx = ownsTransaction
                    ? conn.BeginTransaction(IsolationLevel.ReadCommitted)
                    : existingTransaction;

                try
                {
                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.Add("@p_actor_user_id", NpgsqlDbType.Integer).Value = actorUserId;
                        cmd.Parameters.Add("@p_listing_id", NpgsqlDbType.Integer).Value = listingId;
                        cmd.Parameters.Add("@p_new_status", NpgsqlDbType.Varchar, 20).Value = statusText;
                        await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
                    }

                    if (ownsTransaction)
                    {
                        await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    }
                }
                catch
                {
                    if (ownsTransaction)
                    {
                        await SafeRollbackAsync(tx).ConfigureAwait(false);
                    }
                    throw;
                }
                finally
                {
                    if (ownsTransaction)
                    {
                        tx.Dispose();
                    }
                }
            }
            finally
            {
                if (ownsConnection)
                {
                    conn.Dispose();
                }
            }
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

        public static string FormatListingStatusForDb(ListingStatus status)
        {
            switch (status)
            {
                case ListingStatus.Active:
                    return "Active";
                case ListingStatus.Inactive:
                    return "Inactive";
                case ListingStatus.Sold:
                    return "Sold";
                default:
                    throw new ArgumentOutOfRangeException("status", "Desteklenmeyen ilan durumu.");
            }
        }

        public static string EscapeLikePattern(string raw)
        {
            if (string.IsNullOrEmpty(raw))
            {
                return string.Empty;
            }

            return raw
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_");
        }

        public static string ResolveOrderByClause(ListingSortOption sortOption)
        {
            switch (sortOption)
            {
                case ListingSortOption.PriceAsc:
                    return "ORDER BY vl.price ASC, vl.created_at DESC, vl.listing_id DESC;";
                case ListingSortOption.PriceDesc:
                    return "ORDER BY vl.price DESC, vl.created_at DESC, vl.listing_id DESC;";
                case ListingSortOption.ModelYearAsc:
                    return "ORDER BY vl.model_year ASC, vl.created_at DESC, vl.listing_id DESC;";
                case ListingSortOption.ModelYearDesc:
                    return "ORDER BY vl.model_year DESC, vl.created_at DESC, vl.listing_id DESC;";
                case ListingSortOption.MileageAsc:
                    return "ORDER BY vl.mileage ASC, vl.created_at DESC, vl.listing_id DESC;";
                case ListingSortOption.MileageDesc:
                    return "ORDER BY vl.mileage DESC, vl.created_at DESC, vl.listing_id DESC;";
                case ListingSortOption.Newest:
                default:
                    return "ORDER BY vl.created_at DESC, vl.listing_id DESC;";
            }
        }

        private static ListingBinaryImage ReadBinaryImage(NpgsqlDataReader reader)
        {
            return new ListingBinaryImage
            {
                ImageId = reader.GetInt32(0),
                ListingId = reader.GetInt32(1),
                ImageData = reader.IsDBNull(2) ? null : reader.GetFieldValue<byte[]>(2),
                FileName = reader.GetString(3),
                MimeType = reader.GetString(4),
                DisplayOrder = reader.GetInt16(5)
            };
        }

        private static ListingStatus ParseListingStatus(string raw)
        {
            if (string.Equals(raw, "Inactive", StringComparison.Ordinal))
            {
                return ListingStatus.Inactive;
            }

            if (string.Equals(raw, "Sold", StringComparison.Ordinal))
            {
                return ListingStatus.Sold;
            }

            return ListingStatus.Active;
        }

        private static ListingModerationStatus ParseModerationStatus(string raw)
        {
            return string.Equals(raw, "Restricted", StringComparison.Ordinal)
                ? ListingModerationStatus.Restricted
                : ListingModerationStatus.Unrestricted;
        }

        private static UserStatus ParseUserStatus(string raw)
        {
            return string.Equals(raw, "Inactive", StringComparison.Ordinal)
                ? UserStatus.Inactive
                : UserStatus.Active;
        }
    }
}
