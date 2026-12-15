using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Npgsql;
using NpgsqlTypes;

namespace Gaziden_VTYS_Proje.Data.Postgres
{
    /// <summary>
    /// PostgreSQL public.favorites tablosu üzerinde Faz 6.4.3 kapsamındaki
    /// yalnızca salt okunur favori sorgularını yürütür. Yazma işlemleri Faz 6.4.5 kapsamındadır.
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
    }
}
