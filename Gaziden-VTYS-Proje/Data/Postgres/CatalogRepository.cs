using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Gaziden_VTYS_Proje.Models;
using Npgsql;
using NpgsqlTypes;

namespace Gaziden_VTYS_Proje.Data.Postgres
{
    /// <summary>
    /// PostgreSQL katalog ve konum tabloları (brands, vehicle_models, vehicle_categories,
    /// cities, districts) ile vw_visible_listings üzerinde yalnızca salt okunur sorgular yürütür.
    /// </summary>
    public sealed class CatalogRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public CatalogRepository(DbConnectionFactory connectionFactory)
        {
            if (connectionFactory == null)
            {
                throw new ArgumentNullException("connectionFactory");
            }

            _connectionFactory = connectionFactory;
        }

        /// <summary>
        /// Aktif markaları deterministik sırayla döndürür.
        /// requireActiveModel = true ise en az bir aktif modele sahip aktif markaları seçer.
        /// </summary>
        public async Task<List<VehicleBrandModel>> GetActiveBrandsAsync(
            bool requireActiveModel = false,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            const string sqlAllActive = @"
                SELECT b.brand_id, b.name, b.is_active, b.created_at, b.updated_at
                FROM public.brands b
                WHERE b.is_active = TRUE
                ORDER BY b.name ASC, b.brand_id ASC;";

            const string sqlWithActiveModel = @"
                SELECT b.brand_id, b.name, b.is_active, b.created_at, b.updated_at
                FROM public.brands b
                WHERE b.is_active = TRUE
                  AND EXISTS (
                      SELECT 1
                      FROM public.vehicle_models vm
                      WHERE vm.brand_id = b.brand_id
                        AND vm.is_active = TRUE
                  )
                ORDER BY b.name ASC, b.brand_id ASC;";

            string sql = requireActiveModel ? sqlWithActiveModel : sqlAllActive;
            List<VehicleBrandModel> results = new List<VehicleBrandModel>();

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql))
            using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
            {
                while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                {
                    results.Add(ReadBrand(reader));
                }
            }

            return results;
        }

        /// <summary>
        /// Yalnızca hem kendisi hem de bağlı markası aktif olan modelleri döndürür.
        /// </summary>
        public async Task<List<VehicleModelEntry>> GetActiveModelsByBrandIdAsync(
            int brandId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            List<VehicleModelEntry> results = new List<VehicleModelEntry>();
            if (brandId <= 0)
            {
                return results;
            }

            const string sql = @"
                SELECT vm.model_id, vm.brand_id, vm.name, vm.is_active, vm.created_at, vm.updated_at
                FROM public.vehicle_models vm
                INNER JOIN public.brands b ON b.brand_id = vm.brand_id
                WHERE vm.brand_id = @brand_id
                  AND b.is_active = TRUE
                  AND vm.is_active = TRUE
                ORDER BY vm.name ASC, vm.model_id ASC;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql))
            {
                cmd.Parameters.Add("@brand_id", NpgsqlDbType.Integer).Value = brandId;

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        results.Add(ReadVehicleModel(reader));
                    }
                }
            }

            return results;
        }

        /// <summary>
        /// Aktif araç kategorilerini deterministik sırayla döndürür.
        /// </summary>
        public async Task<List<VehicleCategoryModel>> GetActiveCategoriesAsync(
            CancellationToken cancellationToken = default(CancellationToken))
        {
            const string sql = @"
                SELECT vc.category_id, vc.name, vc.is_active
                FROM public.vehicle_categories vc
                WHERE vc.is_active = TRUE
                ORDER BY vc.name ASC, vc.category_id ASC;";

            List<VehicleCategoryModel> results = new List<VehicleCategoryModel>();

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql))
            using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
            {
                while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                {
                    results.Add(ReadCategory(reader));
                }
            }

            return results;
        }

        /// <summary>
        /// Tüm şehirleri ada göre deterministik sırayla döndürür (plaka kodu baştaki sıfırlarla korunur).
        /// </summary>
        public async Task<List<CityModel>> GetCitiesAsync(
            CancellationToken cancellationToken = default(CancellationToken))
        {
            const string sql = @"
                SELECT c.city_id, c.name, c.plate_code
                FROM public.cities c
                ORDER BY c.name ASC, c.city_id ASC;";

            List<CityModel> results = new List<CityModel>();

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql))
            using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
            {
                while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                {
                    results.Add(new CityModel
                    {
                        CityId = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        PlateCode = reader.GetString(2).Trim()
                    });
                }
            }

            return results;
        }

        /// <summary>
        /// Yalnızca seçilen şehre bağlı ilçeleri deterministik sırayla döndürür.
        /// </summary>
        public async Task<List<DistrictModel>> GetDistrictsByCityIdAsync(
            int cityId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            List<DistrictModel> results = new List<DistrictModel>();
            if (cityId <= 0)
            {
                return results;
            }

            const string sql = @"
                SELECT d.district_id, d.city_id, d.name
                FROM public.districts d
                WHERE d.city_id = @city_id
                ORDER BY d.name ASC, d.district_id ASC;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql))
            {
                cmd.Parameters.Add("@city_id", NpgsqlDbType.Integer).Value = cityId;

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        results.Add(new DistrictModel
                        {
                            DistrictId = reader.GetInt32(0),
                            CityId = reader.GetInt32(1),
                            Name = reader.GetString(2)
                        });
                    }
                }
            }

            return results;
        }

        /// <summary>
        /// Ana sayfa filtreleri için yalnızca vw_visible_listings içinde karşılığı bulunan
        /// benzersiz markaları (pasif olsa dahi görünür ilanı varsa dahil ederek) döndürür.
        /// </summary>
        public async Task<List<VehicleBrandModel>> GetFilterBrandsAsync(
            CancellationToken cancellationToken = default(CancellationToken))
        {
            const string sql = @"
                SELECT b.brand_id, b.name, b.is_active, b.created_at, b.updated_at
                FROM public.brands b
                WHERE EXISTS (
                    SELECT 1
                    FROM public.vw_visible_listings vl
                    WHERE vl.brand_id = b.brand_id
                )
                ORDER BY b.name ASC, b.brand_id ASC;";

            List<VehicleBrandModel> results = new List<VehicleBrandModel>();

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql))
            using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
            {
                while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                {
                    results.Add(ReadBrand(reader));
                }
            }

            return results;
        }

        /// <summary>
        /// Ana sayfa filtreleri için seçilen markanın vw_visible_listings içinde karşılığı bulunan
        /// benzersiz modellerini (pasif olsa dahi görünür ilanı varsa dahil ederek) döndürür.
        /// </summary>
        public async Task<List<VehicleModelEntry>> GetFilterModelsByBrandIdAsync(
            int brandId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            List<VehicleModelEntry> results = new List<VehicleModelEntry>();
            if (brandId <= 0)
            {
                return results;
            }

            const string sql = @"
                SELECT vm.model_id, vm.brand_id, vm.name, vm.is_active, vm.created_at, vm.updated_at
                FROM public.vehicle_models vm
                WHERE vm.brand_id = @brand_id
                  AND EXISTS (
                      SELECT 1
                      FROM public.vw_visible_listings vl
                      WHERE vl.brand_id = @brand_id
                        AND vl.model_id = vm.model_id
                  )
                ORDER BY vm.name ASC, vm.model_id ASC;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql))
            {
                cmd.Parameters.Add("@brand_id", NpgsqlDbType.Integer).Value = brandId;

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        results.Add(ReadVehicleModel(reader));
                    }
                }
            }

            return results;
        }

        /// <summary>
        /// Aktiflik durumundan bağımsız olarak tekil marka referansını ID ile getirir (EditListingForm için).
        /// </summary>
        public async Task<VehicleBrandModel> GetBrandByIdAsync(
            int brandId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (brandId <= 0)
            {
                return null;
            }

            const string sql = @"
                SELECT b.brand_id, b.name, b.is_active, b.created_at, b.updated_at
                FROM public.brands b
                WHERE b.brand_id = @brand_id;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql))
            {
                cmd.Parameters.Add("@brand_id", NpgsqlDbType.Integer).Value = brandId;

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    if (!await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        return null;
                    }

                    return ReadBrand(reader);
                }
            }
        }

        /// <summary>
        /// Aktiflik durumundan bağımsız olarak tekil model referansını ID ile getirir (EditListingForm için).
        /// </summary>
        public async Task<VehicleModelEntry> GetModelByIdAsync(
            int modelId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (modelId <= 0)
            {
                return null;
            }

            const string sql = @"
                SELECT vm.model_id, vm.brand_id, vm.name, vm.is_active, vm.created_at, vm.updated_at
                FROM public.vehicle_models vm
                WHERE vm.model_id = @model_id;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql))
            {
                cmd.Parameters.Add("@model_id", NpgsqlDbType.Integer).Value = modelId;

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    if (!await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        return null;
                    }

                    return ReadVehicleModel(reader);
                }
            }
        }

        /// <summary>
        /// Aktiflik durumundan bağımsız olarak tekil kategori referansını ID ile getirir (EditListingForm için).
        /// </summary>
        public async Task<VehicleCategoryModel> GetCategoryByIdAsync(
            int categoryId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (categoryId <= 0)
            {
                return null;
            }

            const string sql = @"
                SELECT vc.category_id, vc.name, vc.is_active
                FROM public.vehicle_categories vc
                WHERE vc.category_id = @category_id;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql))
            {
                cmd.Parameters.Add("@category_id", NpgsqlDbType.Integer).Value = categoryId;

                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    if (!await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        return null;
                    }

                    return ReadCategory(reader);
                }
            }
        }

        private static VehicleBrandModel ReadBrand(NpgsqlDataReader reader)
        {
            return new VehicleBrandModel
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                IsActive = reader.GetBoolean(2),
                CreatedAt = reader.GetFieldValue<DateTimeOffset>(3).UtcDateTime,
                UpdatedAt = reader.IsDBNull(4)
                    ? (DateTime?)null
                    : reader.GetFieldValue<DateTimeOffset>(4).UtcDateTime
            };
        }

        private static VehicleModelEntry ReadVehicleModel(NpgsqlDataReader reader)
        {
            return new VehicleModelEntry
            {
                Id = reader.GetInt32(0),
                BrandId = reader.GetInt32(1),
                Name = reader.GetString(2),
                IsActive = reader.GetBoolean(3),
                CreatedAt = reader.GetFieldValue<DateTimeOffset>(4).UtcDateTime,
                UpdatedAt = reader.IsDBNull(5)
                    ? (DateTime?)null
                    : reader.GetFieldValue<DateTimeOffset>(5).UtcDateTime
            };
        }

        private static VehicleCategoryModel ReadCategory(NpgsqlDataReader reader)
        {
            return new VehicleCategoryModel
            {
                CategoryId = reader.GetInt32(0),
                Name = reader.GetString(1),
                IsActive = reader.GetBoolean(2)
            };
        }
    }
}
