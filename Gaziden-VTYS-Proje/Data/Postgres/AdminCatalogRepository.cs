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
    /// Yönetici taşıt kataloğu (brands, vehicle_models, vw_brand_statistics) CRUD ve durum
    /// yönetimi için PostgreSQL veri erişim katmanı. Her işlemde fn_assert_active_admin doğrular.
    /// </summary>
    public sealed class AdminCatalogRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public AdminCatalogRepository(DbConnectionFactory connectionFactory)
        {
            if (connectionFactory == null)
            {
                throw new ArgumentNullException("connectionFactory");
            }

            _connectionFactory = connectionFactory;
        }

        /// <summary>
        /// Tek RepeatableRead snapshot transaction içinde özet istatistikleri (vw_brand_statistics),
        /// tüm marka referanslarını, filtrelenmiş markaları ve filtrelenmiş modelleri okur.
        /// </summary>
        public async Task<AdminCatalogSnapshotReadResult> GetCatalogSnapshotAsync(
            int adminUserId,
            AdminBrandFilterCriteria brandFilter,
            AdminModelFilterCriteria modelFilter,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (adminUserId <= 0)
            {
                throw new ArgumentOutOfRangeException("adminUserId", "Geçersiz yönetici kimliği.");
            }

            AdminBrandFilterCriteria bFilter = brandFilter ?? new AdminBrandFilterCriteria();
            AdminModelFilterCriteria mFilter = modelFilter ?? new AdminModelFilterCriteria();

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.RepeatableRead))
            {
                try
                {
                    await AssertActiveAdminAsync(conn, tx, adminUserId, cancellationToken).ConfigureAwait(false);

                    AdminCatalogSummary summary = await ReadSummaryFromViewAsync(conn, tx, cancellationToken).ConfigureAwait(false);
                    List<VehicleBrandModel> allBrands = await ReadAllBrandsBasicAsync(conn, tx, cancellationToken).ConfigureAwait(false);
                    List<AdminBrandStatisticsItem> brands = await ReadFilteredBrandsAsync(conn, tx, bFilter, cancellationToken).ConfigureAwait(false);
                    List<AdminModelListItem> models = await ReadFilteredModelsAsync(conn, tx, mFilter, cancellationToken).ConfigureAwait(false);

                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);

                    return new AdminCatalogSnapshotReadResult
                    {
                        IsSuccess = true,
                        Summary = summary,
                        AllBrands = allBrands,
                        Brands = brands,
                        Models = models
                    };
                }
                catch
                {
                    await SafeRollbackAsync(tx).ConfigureAwait(false);
                    throw;
                }
            }
        }

        public async Task<VehicleBrandModel> GetBrandByIdAsync(
            int adminUserId,
            int brandId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (adminUserId <= 0) throw new ArgumentOutOfRangeException("adminUserId");
            if (brandId <= 0) return null;

            const string sql = @"
                SELECT b.brand_id, b.name, b.is_active, b.created_at, b.updated_at
                FROM public.brands b
                WHERE b.brand_id = @brand_id;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    await AssertActiveAdminAsync(conn, tx, adminUserId, cancellationToken).ConfigureAwait(false);

                    VehicleBrandModel brand = null;
                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
                    {
                        cmd.Parameters.Add("@brand_id", NpgsqlDbType.Integer).Value = brandId;
                        using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                        {
                            if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                            {
                                brand = ReadBrand(reader);
                            }
                        }
                    }

                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    return brand;
                }
                catch
                {
                    await SafeRollbackAsync(tx).ConfigureAwait(false);
                    throw;
                }
            }
        }

        /// <summary>
        /// Model ekleme/düzenleme formu için aktif markaları, düzenlenecek model kaydını (varsa
        /// mevcut pasif markası dahil) ve modelin vehicles tablosundaki kullanım sayısını okur.
        /// </summary>
        public async Task<Tuple<VehicleModelEntry, List<VehicleBrandModel>, long>> GetModelEditContextAsync(
            int adminUserId,
            int? modelId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (adminUserId <= 0) throw new ArgumentOutOfRangeException("adminUserId");

            const string activeBrandsSql = @"
                SELECT b.brand_id, b.name, b.is_active, b.created_at, b.updated_at
                FROM public.brands b
                WHERE b.is_active = TRUE
                ORDER BY b.name ASC, b.brand_id ASC;";

            const string modelSql = @"
                SELECT vm.model_id, vm.brand_id, vm.name, vm.is_active, vm.created_at, vm.updated_at
                FROM public.vehicle_models vm
                WHERE vm.model_id = @model_id;";

            const string brandByIdSql = @"
                SELECT b.brand_id, b.name, b.is_active, b.created_at, b.updated_at
                FROM public.brands b
                WHERE b.brand_id = @brand_id;";

            const string usageSql = @"
                SELECT COUNT(*)::BIGINT
                FROM public.vehicles v
                WHERE v.model_id = @model_id;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.RepeatableRead))
            {
                try
                {
                    await AssertActiveAdminAsync(conn, tx, adminUserId, cancellationToken).ConfigureAwait(false);

                    List<VehicleBrandModel> brands = new List<VehicleBrandModel>();
                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, activeBrandsSql, tx))
                    using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                    {
                        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                        {
                            brands.Add(ReadBrand(reader));
                        }
                    }

                    VehicleModelEntry existingModel = null;
                    long usageCount = 0;

                    if (modelId.HasValue && modelId.Value > 0)
                    {
                        using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, modelSql, tx))
                        {
                            cmd.Parameters.Add("@model_id", NpgsqlDbType.Integer).Value = modelId.Value;
                            using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                            {
                                if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                                {
                                    existingModel = ReadModel(reader);
                                }
                            }
                        }

                        if (existingModel != null)
                        {
                            bool hasParentInList = false;
                            for (int i = 0; i < brands.Count; i++)
                            {
                                if (brands[i].Id == existingModel.BrandId)
                                {
                                    hasParentInList = true;
                                    break;
                                }
                            }

                            if (!hasParentInList)
                            {
                                using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, brandByIdSql, tx))
                                {
                                    cmd.Parameters.Add("@brand_id", NpgsqlDbType.Integer).Value = existingModel.BrandId;
                                    using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                                    {
                                        if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                                        {
                                            brands.Insert(0, ReadBrand(reader));
                                        }
                                    }
                                }
                            }

                            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, usageSql, tx))
                            {
                                cmd.Parameters.Add("@model_id", NpgsqlDbType.Integer).Value = modelId.Value;
                                object scalar = await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
                                usageCount = scalar != null && scalar != DBNull.Value ? Convert.ToInt64(scalar) : 0L;
                            }
                        }
                    }

                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    return Tuple.Create(existingModel, brands, usageCount);
                }
                catch
                {
                    await SafeRollbackAsync(tx).ConfigureAwait(false);
                    throw;
                }
            }
        }

        public async Task<VehicleBrandModel> CreateBrandAsync(
            int adminUserId,
            string name,
            bool isActive,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (adminUserId <= 0) throw new ArgumentOutOfRangeException("adminUserId");

            const string sql = @"
                INSERT INTO public.brands (name, is_active)
                VALUES (@name, @is_active)
                RETURNING brand_id, name, is_active, created_at, updated_at;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    await AssertActiveAdminAsync(conn, tx, adminUserId, cancellationToken).ConfigureAwait(false);

                    VehicleBrandModel created = null;
                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
                    {
                        cmd.Parameters.Add("@name", NpgsqlDbType.Varchar, 100).Value = name.Trim();
                        cmd.Parameters.Add("@is_active", NpgsqlDbType.Boolean).Value = isActive;

                        using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                        {
                            if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                            {
                                created = ReadBrand(reader);
                            }
                        }
                    }

                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    return created;
                }
                catch
                {
                    await SafeRollbackAsync(tx).ConfigureAwait(false);
                    throw;
                }
            }
        }

        public async Task<VehicleBrandModel> UpdateBrandNameAsync(
            int adminUserId,
            int brandId,
            string name,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (adminUserId <= 0) throw new ArgumentOutOfRangeException("adminUserId");
            if (brandId <= 0) throw new ArgumentOutOfRangeException("brandId");

            const string sql = @"
                UPDATE public.brands
                SET name = @name
                WHERE brand_id = @brand_id
                RETURNING brand_id, name, is_active, created_at, updated_at;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    await AssertActiveAdminAsync(conn, tx, adminUserId, cancellationToken).ConfigureAwait(false);

                    VehicleBrandModel updated = null;
                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
                    {
                        cmd.Parameters.Add("@name", NpgsqlDbType.Varchar, 100).Value = name.Trim();
                        cmd.Parameters.Add("@brand_id", NpgsqlDbType.Integer).Value = brandId;

                        using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                        {
                            if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                            {
                                updated = ReadBrand(reader);
                            }
                        }
                    }

                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    return updated;
                }
                catch
                {
                    await SafeRollbackAsync(tx).ConfigureAwait(false);
                    throw;
                }
            }
        }

        public async Task<VehicleBrandModel> SetBrandActiveAsync(
            int adminUserId,
            int brandId,
            bool isActive,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (adminUserId <= 0) throw new ArgumentOutOfRangeException("adminUserId");
            if (brandId <= 0) throw new ArgumentOutOfRangeException("brandId");

            const string sql = @"
                UPDATE public.brands
                SET is_active = @is_active
                WHERE brand_id = @brand_id
                RETURNING brand_id, name, is_active, created_at, updated_at;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    await AssertActiveAdminAsync(conn, tx, adminUserId, cancellationToken).ConfigureAwait(false);

                    VehicleBrandModel updated = null;
                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
                    {
                        cmd.Parameters.Add("@is_active", NpgsqlDbType.Boolean).Value = isActive;
                        cmd.Parameters.Add("@brand_id", NpgsqlDbType.Integer).Value = brandId;

                        using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                        {
                            if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                            {
                                updated = ReadBrand(reader);
                            }
                        }
                    }

                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    return updated;
                }
                catch
                {
                    await SafeRollbackAsync(tx).ConfigureAwait(false);
                    throw;
                }
            }
        }

        public async Task<bool> DeleteBrandAsync(
            int adminUserId,
            int brandId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (adminUserId <= 0) throw new ArgumentOutOfRangeException("adminUserId");
            if (brandId <= 0) throw new ArgumentOutOfRangeException("brandId");

            const string sql = "DELETE FROM public.brands WHERE brand_id = @brand_id;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    await AssertActiveAdminAsync(conn, tx, adminUserId, cancellationToken).ConfigureAwait(false);

                    int affected;
                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
                    {
                        cmd.Parameters.Add("@brand_id", NpgsqlDbType.Integer).Value = brandId;
                        affected = await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
                    }

                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    return affected > 0;
                }
                catch
                {
                    await SafeRollbackAsync(tx).ConfigureAwait(false);
                    throw;
                }
            }
        }

        public async Task<VehicleModelEntry> CreateModelAsync(
            int adminUserId,
            int brandId,
            string name,
            bool isActive,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (adminUserId <= 0) throw new ArgumentOutOfRangeException("adminUserId");
            if (brandId <= 0) throw new ArgumentOutOfRangeException("brandId");

            const string lockBrandSql = "SELECT b.is_active FROM public.brands b WHERE b.brand_id = @brand_id FOR SHARE;";
            const string insertSql = @"
                INSERT INTO public.vehicle_models (brand_id, name, is_active)
                VALUES (@brand_id, @name, @is_active)
                RETURNING model_id, brand_id, name, is_active, created_at, updated_at;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    await AssertActiveAdminAsync(conn, tx, adminUserId, cancellationToken).ConfigureAwait(false);

                    using (NpgsqlCommand lockCmd = _connectionFactory.CreateCommand(conn, lockBrandSql, tx))
                    {
                        lockCmd.Parameters.Add("@brand_id", NpgsqlDbType.Integer).Value = brandId;
                        object scalar = await lockCmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
                        if (scalar == null || scalar == DBNull.Value)
                        {
                            throw new InvalidOperationException("Seçilen marka bulunamadı.");
                        }

                        if (!Convert.ToBoolean(scalar))
                        {
                            throw new InvalidOperationException("Pasif bir markaya yeni model eklenemez.");
                        }
                    }

                    VehicleModelEntry created = null;
                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, insertSql, tx))
                    {
                        cmd.Parameters.Add("@brand_id", NpgsqlDbType.Integer).Value = brandId;
                        cmd.Parameters.Add("@name", NpgsqlDbType.Varchar, 100).Value = name.Trim();
                        cmd.Parameters.Add("@is_active", NpgsqlDbType.Boolean).Value = isActive;

                        using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                        {
                            if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                            {
                                created = ReadModel(reader);
                            }
                        }
                    }

                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    return created;
                }
                catch
                {
                    await SafeRollbackAsync(tx).ConfigureAwait(false);
                    throw;
                }
            }
        }

        public async Task<VehicleModelEntry> UpdateModelAsync(
            int adminUserId,
            int modelId,
            int newBrandId,
            string name,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (adminUserId <= 0) throw new ArgumentOutOfRangeException("adminUserId");
            if (modelId <= 0) throw new ArgumentOutOfRangeException("modelId");
            if (newBrandId <= 0) throw new ArgumentOutOfRangeException("newBrandId");

            const string lockModelSql = "SELECT vm.brand_id FROM public.vehicle_models vm WHERE vm.model_id = @model_id FOR UPDATE;";
            const string lockBrandSql = "SELECT b.is_active FROM public.brands b WHERE b.brand_id = @brand_id FOR SHARE;";
            const string updateSql = @"
                UPDATE public.vehicle_models
                SET brand_id = @brand_id,
                    name = @name
                WHERE model_id = @model_id
                RETURNING model_id, brand_id, name, is_active, created_at, updated_at;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    await AssertActiveAdminAsync(conn, tx, adminUserId, cancellationToken).ConfigureAwait(false);

                    int currentBrandId;
                    using (NpgsqlCommand lockModelCmd = _connectionFactory.CreateCommand(conn, lockModelSql, tx))
                    {
                        lockModelCmd.Parameters.Add("@model_id", NpgsqlDbType.Integer).Value = modelId;
                        object scalar = await lockModelCmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
                        if (scalar == null || scalar == DBNull.Value)
                        {
                            await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                            return null;
                        }

                        currentBrandId = Convert.ToInt32(scalar);
                    }

                    if (newBrandId != currentBrandId)
                    {
                        using (NpgsqlCommand lockBrandCmd = _connectionFactory.CreateCommand(conn, lockBrandSql, tx))
                        {
                            lockBrandCmd.Parameters.Add("@brand_id", NpgsqlDbType.Integer).Value = newBrandId;
                            object scalar = await lockBrandCmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
                            if (scalar == null || scalar == DBNull.Value)
                            {
                                throw new InvalidOperationException("Seçilen hedef marka bulunamadı.");
                            }

                            if (!Convert.ToBoolean(scalar))
                            {
                                throw new InvalidOperationException("Model pasif bir markaya taşınamaz.");
                            }
                        }
                    }

                    // Kullanılan modelin brand_id değişikliği PostgreSQL'de trg_vehicle_model_brand_change_guard (P0001) ile engellenir.
                    VehicleModelEntry updated = null;
                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, updateSql, tx))
                    {
                        cmd.Parameters.Add("@brand_id", NpgsqlDbType.Integer).Value = newBrandId;
                        cmd.Parameters.Add("@name", NpgsqlDbType.Varchar, 100).Value = name.Trim();
                        cmd.Parameters.Add("@model_id", NpgsqlDbType.Integer).Value = modelId;

                        using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                        {
                            if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                            {
                                updated = ReadModel(reader);
                            }
                        }
                    }

                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    return updated;
                }
                catch
                {
                    await SafeRollbackAsync(tx).ConfigureAwait(false);
                    throw;
                }
            }
        }

        public async Task<VehicleModelEntry> SetModelActiveAsync(
            int adminUserId,
            int modelId,
            bool isActive,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (adminUserId <= 0) throw new ArgumentOutOfRangeException("adminUserId");
            if (modelId <= 0) throw new ArgumentOutOfRangeException("modelId");

            const string sql = @"
                UPDATE public.vehicle_models
                SET is_active = @is_active
                WHERE model_id = @model_id
                RETURNING model_id, brand_id, name, is_active, created_at, updated_at;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    await AssertActiveAdminAsync(conn, tx, adminUserId, cancellationToken).ConfigureAwait(false);

                    VehicleModelEntry updated = null;
                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
                    {
                        cmd.Parameters.Add("@is_active", NpgsqlDbType.Boolean).Value = isActive;
                        cmd.Parameters.Add("@model_id", NpgsqlDbType.Integer).Value = modelId;

                        using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                        {
                            if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                            {
                                updated = ReadModel(reader);
                            }
                        }
                    }

                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    return updated;
                }
                catch
                {
                    await SafeRollbackAsync(tx).ConfigureAwait(false);
                    throw;
                }
            }
        }

        public async Task<bool> DeleteModelAsync(
            int adminUserId,
            int modelId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (adminUserId <= 0) throw new ArgumentOutOfRangeException("adminUserId");
            if (modelId <= 0) throw new ArgumentOutOfRangeException("modelId");

            const string sql = "DELETE FROM public.vehicle_models WHERE model_id = @model_id;";

            using (NpgsqlConnection conn = await _connectionFactory.OpenConnectionAsync(cancellationToken).ConfigureAwait(false))
            using (NpgsqlTransaction tx = conn.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    await AssertActiveAdminAsync(conn, tx, adminUserId, cancellationToken).ConfigureAwait(false);

                    int affected;
                    using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
                    {
                        cmd.Parameters.Add("@model_id", NpgsqlDbType.Integer).Value = modelId;
                        affected = await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
                    }

                    await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
                    return affected > 0;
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

        private async Task<AdminCatalogSummary> ReadSummaryFromViewAsync(
            NpgsqlConnection conn,
            NpgsqlTransaction tx,
            CancellationToken cancellationToken)
        {
            const string sql = @"
                SELECT
                    COUNT(*)::BIGINT AS total_brands,
                    COUNT(*) FILTER (WHERE bs.is_active)::BIGINT AS active_brands,
                    COALESCE(SUM(bs.model_count), 0)::BIGINT AS total_models,
                    COALESCE(SUM(bs.usable_model_count), 0)::BIGINT AS available_models
                FROM public.vw_brand_statistics bs;";

            AdminCatalogSummary summary = new AdminCatalogSummary();
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
            using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
            {
                if (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                {
                    summary.TotalBrands = reader.GetInt64(0);
                    summary.ActiveBrands = reader.GetInt64(1);
                    summary.TotalModels = reader.GetInt64(2);
                    summary.AvailableModels = reader.GetInt64(3);
                }
            }

            return summary;
        }

        private async Task<List<VehicleBrandModel>> ReadAllBrandsBasicAsync(
            NpgsqlConnection conn,
            NpgsqlTransaction tx,
            CancellationToken cancellationToken)
        {
            const string sql = @"
                SELECT b.brand_id, b.name, b.is_active, b.created_at, b.updated_at
                FROM public.brands b
                ORDER BY b.name ASC, b.brand_id ASC;";

            List<VehicleBrandModel> results = new List<VehicleBrandModel>();
            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, sql, tx))
            using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
            {
                while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                {
                    results.Add(ReadBrand(reader));
                }
            }

            return results;
        }

        private async Task<List<AdminBrandStatisticsItem>> ReadFilteredBrandsAsync(
            NpgsqlConnection conn,
            NpgsqlTransaction tx,
            AdminBrandFilterCriteria filter,
            CancellationToken cancellationToken)
        {
            StringBuilder sql = new StringBuilder(@"
                SELECT
                    bs.brand_id,
                    bs.brand_name,
                    bs.is_active,
                    bs.created_at,
                    bs.updated_at,
                    bs.model_count,
                    bs.active_model_count,
                    bs.usable_model_count,
                    bs.listing_count,
                    bs.visible_listing_count,
                    bs.sold_listing_count
                FROM public.vw_brand_statistics bs
                WHERE 1 = 1");

            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, string.Empty, tx))
            {
                string search = (filter.SearchText ?? string.Empty).Trim();
                if (!string.IsNullOrEmpty(search))
                {
                    string escaped = EscapeLikePattern(search);
                    string escapedId = EscapeLikePattern(search.TrimStart('#'));
                    sql.Append(@"
                        AND (
                            CAST(bs.brand_id AS TEXT) ILIKE @search_id ESCAPE '\'
                            OR bs.brand_name ILIKE @search ESCAPE '\'
                        )");
                    cmd.Parameters.Add("@search", NpgsqlDbType.Text).Value = "%" + escaped + "%";
                    cmd.Parameters.Add("@search_id", NpgsqlDbType.Text).Value = "%" + escapedId + "%";
                }

                if (filter.IsActiveFilter.HasValue)
                {
                    sql.Append(" AND bs.is_active = @is_active");
                    cmd.Parameters.Add("@is_active", NpgsqlDbType.Boolean).Value = filter.IsActiveFilter.Value;
                }

                sql.Append(" ORDER BY ");
                sql.Append(BuildBrandOrderBy(filter.SortOption));
                sql.Append(';');

                cmd.CommandText = sql.ToString();

                List<AdminBrandStatisticsItem> results = new List<AdminBrandStatisticsItem>();
                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        DateTimeOffset createdAt = reader.GetFieldValue<DateTimeOffset>(3);
                        DateTimeOffset? updatedAt = reader.IsDBNull(4) ? (DateTimeOffset?)null : reader.GetFieldValue<DateTimeOffset>(4);
                        results.Add(new AdminBrandStatisticsItem
                        {
                            BrandId = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            IsActive = reader.GetBoolean(2),
                            CreatedAt = createdAt.UtcDateTime,
                            UpdatedAt = updatedAt.HasValue ? updatedAt.Value.UtcDateTime : (DateTime?)null,
                            ModelCount = reader.GetInt64(5),
                            ActiveModelCount = reader.GetInt64(6),
                            UsableModelCount = reader.GetInt64(7),
                            ListingCount = reader.GetInt64(8),
                            VisibleListingCount = reader.GetInt64(9),
                            SoldListingCount = reader.GetInt64(10)
                        });
                    }
                }

                return results;
            }
        }

        private async Task<List<AdminModelListItem>> ReadFilteredModelsAsync(
            NpgsqlConnection conn,
            NpgsqlTransaction tx,
            AdminModelFilterCriteria filter,
            CancellationToken cancellationToken)
        {
            StringBuilder sql = new StringBuilder(@"
                WITH model_listing_agg AS (
                    SELECT
                        v.model_id,
                        COUNT(l.listing_id)::BIGINT AS listing_count
                    FROM public.vehicles v
                    INNER JOIN public.listings l ON l.vehicle_id = v.vehicle_id
                    GROUP BY v.model_id
                )
                SELECT
                    vm.model_id,
                    vm.brand_id,
                    b.name AS brand_name,
                    b.is_active AS brand_is_active,
                    vm.name AS model_name,
                    vm.is_active AS model_is_active,
                    (vm.is_active AND b.is_active) AS is_available,
                    COALESCE(mla.listing_count, 0)::BIGINT AS listing_count,
                    vm.created_at,
                    vm.updated_at
                FROM public.vehicle_models vm
                INNER JOIN public.brands b ON b.brand_id = vm.brand_id
                LEFT JOIN model_listing_agg mla ON mla.model_id = vm.model_id
                WHERE 1 = 1");

            using (NpgsqlCommand cmd = _connectionFactory.CreateCommand(conn, string.Empty, tx))
            {
                string search = (filter.SearchText ?? string.Empty).Trim();
                if (!string.IsNullOrEmpty(search))
                {
                    string escaped = EscapeLikePattern(search);
                    string escapedId = EscapeLikePattern(search.TrimStart('#'));
                    sql.Append(@"
                        AND (
                            CAST(vm.model_id AS TEXT) ILIKE @search_id ESCAPE '\'
                            OR vm.name ILIKE @search ESCAPE '\'
                            OR b.name ILIKE @search ESCAPE '\'
                        )");
                    cmd.Parameters.Add("@search", NpgsqlDbType.Text).Value = "%" + escaped + "%";
                    cmd.Parameters.Add("@search_id", NpgsqlDbType.Text).Value = "%" + escapedId + "%";
                }

                if (filter.BrandId.HasValue && filter.BrandId.Value > 0)
                {
                    sql.Append(" AND vm.brand_id = @brand_id");
                    cmd.Parameters.Add("@brand_id", NpgsqlDbType.Integer).Value = filter.BrandId.Value;
                }

                if (filter.IsActiveFilter.HasValue)
                {
                    sql.Append(" AND vm.is_active = @model_active");
                    cmd.Parameters.Add("@model_active", NpgsqlDbType.Boolean).Value = filter.IsActiveFilter.Value;
                }

                if (filter.IsAvailableFilter.HasValue)
                {
                    sql.Append(filter.IsAvailableFilter.Value
                        ? " AND (vm.is_active AND b.is_active)"
                        : " AND NOT (vm.is_active AND b.is_active)");
                }

                sql.Append(" ORDER BY ");
                sql.Append(BuildModelOrderBy(filter.SortOption));
                sql.Append(';');

                cmd.CommandText = sql.ToString();

                List<AdminModelListItem> results = new List<AdminModelListItem>();
                using (NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                    {
                        DateTimeOffset createdAt = reader.GetFieldValue<DateTimeOffset>(8);
                        DateTimeOffset? updatedAt = reader.IsDBNull(9) ? (DateTimeOffset?)null : reader.GetFieldValue<DateTimeOffset>(9);
                        results.Add(new AdminModelListItem
                        {
                            ModelId = reader.GetInt32(0),
                            BrandId = reader.GetInt32(1),
                            BrandName = reader.GetString(2),
                            BrandIsActive = reader.GetBoolean(3),
                            Name = reader.GetString(4),
                            IsActive = reader.GetBoolean(5),
                            IsAvailable = reader.GetBoolean(6),
                            ListingCount = reader.GetInt64(7),
                            CreatedAt = createdAt.UtcDateTime,
                            UpdatedAt = updatedAt.HasValue ? updatedAt.Value.UtcDateTime : (DateTime?)null
                        });
                    }
                }

                return results;
            }
        }

        private static string BuildBrandOrderBy(AdminBrandSortOption sort)
        {
            switch (sort)
            {
                case AdminBrandSortOption.NameDesc:
                    return "bs.brand_name DESC, bs.brand_id DESC";
                case AdminBrandSortOption.Newest:
                    return "bs.created_at DESC, bs.brand_id DESC";
                case AdminBrandSortOption.Oldest:
                    return "bs.created_at ASC, bs.brand_id ASC";
                case AdminBrandSortOption.ModelCountAsc:
                    return "bs.model_count ASC, bs.brand_name ASC";
                case AdminBrandSortOption.ModelCountDesc:
                    return "bs.model_count DESC, bs.brand_name ASC";
                default:
                    return "bs.brand_name ASC, bs.brand_id ASC";
            }
        }

        private static string BuildModelOrderBy(AdminModelSortOption sort)
        {
            switch (sort)
            {
                case AdminModelSortOption.NameDesc:
                    return "vm.name DESC, vm.model_id DESC";
                case AdminModelSortOption.BrandNameAsc:
                    return "b.name ASC, vm.name ASC";
                case AdminModelSortOption.Newest:
                    return "vm.created_at DESC, vm.model_id DESC";
                case AdminModelSortOption.Oldest:
                    return "vm.created_at ASC, vm.model_id ASC";
                case AdminModelSortOption.ListingCountAsc:
                    return "COALESCE(mla.listing_count, 0) ASC, vm.name ASC";
                case AdminModelSortOption.ListingCountDesc:
                    return "COALESCE(mla.listing_count, 0) DESC, vm.name ASC";
                default:
                    return "vm.name ASC, vm.model_id ASC";
            }
        }

        private static VehicleBrandModel ReadBrand(NpgsqlDataReader reader)
        {
            DateTimeOffset createdAt = reader.GetFieldValue<DateTimeOffset>(3);
            DateTimeOffset? updatedAt = reader.IsDBNull(4) ? (DateTimeOffset?)null : reader.GetFieldValue<DateTimeOffset>(4);
            return new VehicleBrandModel
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                IsActive = reader.GetBoolean(2),
                CreatedAt = createdAt.UtcDateTime,
                UpdatedAt = updatedAt.HasValue ? updatedAt.Value.UtcDateTime : (DateTime?)null
            };
        }

        private static VehicleModelEntry ReadModel(NpgsqlDataReader reader)
        {
            DateTimeOffset createdAt = reader.GetFieldValue<DateTimeOffset>(4);
            DateTimeOffset? updatedAt = reader.IsDBNull(5) ? (DateTimeOffset?)null : reader.GetFieldValue<DateTimeOffset>(5);
            return new VehicleModelEntry
            {
                Id = reader.GetInt32(0),
                BrandId = reader.GetInt32(1),
                Name = reader.GetString(2),
                IsActive = reader.GetBoolean(3),
                CreatedAt = createdAt.UtcDateTime,
                UpdatedAt = updatedAt.HasValue ? updatedAt.Value.UtcDateTime : (DateTime?)null
            };
        }

        private static string EscapeLikePattern(string input)
        {
            return input.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
        }

        private static async Task SafeRollbackAsync(NpgsqlTransaction tx)
        {
            if (tx == null) return;
            try { await tx.RollbackAsync().ConfigureAwait(false); }
            catch { }
        }
    }
}
