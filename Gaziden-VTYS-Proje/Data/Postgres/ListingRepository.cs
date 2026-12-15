using System;
using System.Collections.Generic;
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
