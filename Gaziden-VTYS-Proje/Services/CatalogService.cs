using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Gaziden_VTYS_Proje.Data.Postgres;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.Security;

namespace Gaziden_VTYS_Proje.Services
{
    /// <summary>
    /// Standart kullanıcı ekranları için salt okunur katalog ve konum servisidir.
    /// Her çağrıda bellek içi oturum varlığını SessionManager üzerinden doğrular;
    /// ekran açılışında birden fazla katalog sorgusu yürütüldüğünden gereksiz tekrarlı
    /// veri tabanı oturum sorgusu üretmez (canlı DB oturum kontrolü ekran/yazma sınırında
    /// IAuthService.ValidateCurrentSessionAsync ile yapılır).
    /// </summary>
    public sealed class CatalogService
    {
        private readonly CatalogRepository _catalogRepository;
        private readonly SessionManager _sessionManager;

        public CatalogService(CatalogRepository catalogRepository, SessionManager sessionManager)
        {
            if (catalogRepository == null)
            {
                throw new ArgumentNullException("catalogRepository");
            }

            if (sessionManager == null)
            {
                throw new ArgumentNullException("sessionManager");
            }

            _catalogRepository = catalogRepository;
            _sessionManager = sessionManager;
        }

        public async Task<List<VehicleBrandModel>> GetActiveBrandsAsync(
            bool requireActiveModel = false,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            EnsureAccess(cancellationToken);
            return await ExecuteSafeAsync(
                () => _catalogRepository.GetActiveBrandsAsync(requireActiveModel, cancellationToken),
                cancellationToken).ConfigureAwait(false);
        }

        public async Task<List<VehicleModelEntry>> GetActiveModelsAsync(
            int brandId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            EnsureAccess(cancellationToken);
            if (brandId <= 0)
            {
                return new List<VehicleModelEntry>();
            }

            return await ExecuteSafeAsync(
                () => _catalogRepository.GetActiveModelsByBrandIdAsync(brandId, cancellationToken),
                cancellationToken).ConfigureAwait(false);
        }

        public async Task<List<VehicleCategoryModel>> GetActiveCategoriesAsync(
            CancellationToken cancellationToken = default(CancellationToken))
        {
            EnsureAccess(cancellationToken);
            return await ExecuteSafeAsync(
                () => _catalogRepository.GetActiveCategoriesAsync(cancellationToken),
                cancellationToken).ConfigureAwait(false);
        }

        public async Task<List<CityModel>> GetCitiesAsync(
            CancellationToken cancellationToken = default(CancellationToken))
        {
            EnsureAccess(cancellationToken);
            return await ExecuteSafeAsync(
                () => _catalogRepository.GetCitiesAsync(cancellationToken),
                cancellationToken).ConfigureAwait(false);
        }

        public async Task<List<DistrictModel>> GetDistrictsAsync(
            int cityId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            EnsureAccess(cancellationToken);
            if (cityId <= 0)
            {
                return new List<DistrictModel>();
            }

            return await ExecuteSafeAsync(
                () => _catalogRepository.GetDistrictsByCityIdAsync(cityId, cancellationToken),
                cancellationToken).ConfigureAwait(false);
        }

        public async Task<List<VehicleBrandModel>> GetFilterBrandsAsync(
            CancellationToken cancellationToken = default(CancellationToken))
        {
            EnsureAccess(cancellationToken);
            return await ExecuteSafeAsync(
                () => _catalogRepository.GetFilterBrandsAsync(cancellationToken),
                cancellationToken).ConfigureAwait(false);
        }

        public async Task<List<VehicleModelEntry>> GetFilterModelsAsync(
            int brandId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            EnsureAccess(cancellationToken);
            if (brandId <= 0)
            {
                return new List<VehicleModelEntry>();
            }

            return await ExecuteSafeAsync(
                () => _catalogRepository.GetFilterModelsByBrandIdAsync(brandId, cancellationToken),
                cancellationToken).ConfigureAwait(false);
        }

        public async Task<VehicleBrandModel> GetBrandByIdAsync(
            int brandId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            EnsureAccess(cancellationToken);
            if (brandId <= 0)
            {
                return null;
            }

            return await ExecuteSafeAsync(
                () => _catalogRepository.GetBrandByIdAsync(brandId, cancellationToken),
                cancellationToken).ConfigureAwait(false);
        }

        public async Task<VehicleModelEntry> GetModelByIdAsync(
            int modelId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            EnsureAccess(cancellationToken);
            if (modelId <= 0)
            {
                return null;
            }

            return await ExecuteSafeAsync(
                () => _catalogRepository.GetModelByIdAsync(modelId, cancellationToken),
                cancellationToken).ConfigureAwait(false);
        }

        public async Task<VehicleCategoryModel> GetCategoryByIdAsync(
            int categoryId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            EnsureAccess(cancellationToken);
            if (categoryId <= 0)
            {
                return null;
            }

            return await ExecuteSafeAsync(
                () => _catalogRepository.GetCategoryByIdAsync(categoryId, cancellationToken),
                cancellationToken).ConfigureAwait(false);
        }

        private void EnsureAccess(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            _sessionManager.RequireAuthenticatedSession();
        }

        private static async Task<T> ExecuteSafeAsync<T>(
            Func<Task<T>> operation,
            CancellationToken cancellationToken)
        {
            try
            {
                return await operation().ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (UnauthorizedAccessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    throw new OperationCanceledException(cancellationToken);
                }

                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                throw new InvalidOperationException(err.UserMessage, ex);
            }
        }
    }
}
