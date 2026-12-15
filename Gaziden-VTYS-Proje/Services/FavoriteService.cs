using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using Gaziden_VTYS_Proje.Data.Postgres;
using Gaziden_VTYS_Proje.Helpers;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.Models.Auth;
using Gaziden_VTYS_Proje.Security;

namespace Gaziden_VTYS_Proje.Services
{
    /// <summary>
    /// Standart kullanıcı favori yönetimi için PostgreSQL tabanlı merkezi servis katmanı.
    /// Kullanıcı kimliğini yalnızca doğrulanmış SessionContext üzerinden alır, her korumalı işlemde
    /// canlı oturumu doğrular ve idempotent ekleme/kaldırma semantiği uygular.
    /// </summary>
    public sealed class FavoriteService
    {
        private readonly FavoriteRepository _favoriteRepository;
        private readonly SessionManager _sessionManager;
        private readonly IAuthService _authService;

        public FavoriteService(
            FavoriteRepository favoriteRepository,
            SessionManager sessionManager,
            IAuthService authService)
        {
            if (favoriteRepository == null)
            {
                throw new ArgumentNullException("favoriteRepository");
            }

            if (sessionManager == null)
            {
                throw new ArgumentNullException("sessionManager");
            }

            if (authService == null)
            {
                throw new ArgumentNullException("authService");
            }

            _favoriteRepository = favoriteRepository;
            _sessionManager = sessionManager;
            _authService = authService;
        }

        public async Task<MyFavoritesReadResult> GetMyFavoritesAsync(
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            SessionContext session;
            string sessionError;
            bool sessionInvalidated;
            if (!await ValidateStandardUserSessionAsync(cancellationToken).ConfigureAwait(false))
            {
                session = _sessionManager.CurrentSession;
                bool isWrongRole = session != null && session.IsAuthenticated && session.Role != UserRole.User;
                sessionInvalidated = !isWrongRole;
                sessionError = isWrongRole
                    ? "Favori yönetimi yalnızca standart kullanıcı (User) oturumları için kullanılabilir."
                    : "Oturumunuz geçersiz hale geldi. Lütfen tekrar giriş yapın.";

                return new MyFavoritesReadResult
                {
                    IsSuccess = false,
                    SessionInvalidated = sessionInvalidated,
                    ErrorMessage = sessionError
                };
            }

            session = _sessionManager.CurrentSession;
            List<FavoriteListingItemModel> items = null;

            try
            {
                items = await _favoriteRepository
                    .GetUserFavoriteListingsAsync(session.UserId, cancellationToken)
                    .ConfigureAwait(false);

                string partialWarning = null;
                List<int> visibleCoverIds = new List<int>();
                for (int i = 0; i < items.Count; i++)
                {
                    FavoriteListingItemModel item = items[i];
                    if (item != null &&
                        item.Listing != null &&
                        item.CanOpenDetail &&
                        item.Listing.CoverImageId.HasValue)
                    {
                        visibleCoverIds.Add(item.Listing.Id);
                    }
                }

                if (visibleCoverIds.Count > 0)
                {
                    try
                    {
                        Dictionary<int, ListingBinaryImage> covers = await _favoriteRepository
                            .GetFavoriteCoverImagesByListingIdsAsync(session.UserId, visibleCoverIds.ToArray(), cancellationToken)
                            .ConfigureAwait(false);

                        if (covers.Count > 0)
                        {
                            Dictionary<int, Bitmap> decoded = await DecodeCoverBitmapsAsync(covers, cancellationToken).ConfigureAwait(false);
                            for (int i = 0; i < items.Count; i++)
                            {
                                FavoriteListingItemModel item = items[i];
                                if (item == null || item.Listing == null)
                                {
                                    continue;
                                }

                                Bitmap bmp;
                                if (decoded.TryGetValue(item.Listing.Id, out bmp))
                                {
                                    item.Listing.CoverImage = bmp;
                                }
                            }
                        }
                    }
                    catch (OperationCanceledException)
                    {
                        DisposeItemImages(items);
                        throw;
                    }
                    catch (Exception)
                    {
                        partialWarning = "Bazı favori ilanların kapak görselleri yüklenemedi; varsayılan önizleme gösteriliyor.";
                    }
                }

                if (!_sessionManager.IsSessionActive(session))
                {
                    DisposeItemImages(items);
                    return new MyFavoritesReadResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Oturumunuz sonlandırıldığı için favori verileri ekrana yansıtılmadı."
                    };
                }

                int activeCount = 0;
                int soldCount = 0;
                int unavailableCount = 0;
                for (int i = 0; i < items.Count; i++)
                {
                    FavoriteDisplayCategory cat = items[i].DisplayCategory;
                    if (cat == FavoriteDisplayCategory.Active)
                    {
                        activeCount++;
                    }
                    else if (cat == FavoriteDisplayCategory.Sold)
                    {
                        soldCount++;
                    }
                    else
                    {
                        unavailableCount++;
                    }
                }

                return new MyFavoritesReadResult
                {
                    IsSuccess = true,
                    Items = items,
                    TotalCount = items.Count,
                    ActiveCount = activeCount,
                    SoldCount = soldCount,
                    UnavailableCount = unavailableCount,
                    PartialWarning = partialWarning,
                    SessionId = session.SessionId
                };
            }
            catch (OperationCanceledException)
            {
                DisposeItemImages(items);
                throw;
            }
            catch (Exception ex)
            {
                DisposeItemImages(items);
                if (cancellationToken.IsCancellationRequested)
                {
                    throw new OperationCanceledException(cancellationToken);
                }

                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return new MyFavoritesReadResult
                {
                    IsSuccess = false,
                    ErrorMessage = err.UserMessage,
                    SessionId = session != null ? session.SessionId : Guid.Empty
                };
            }
        }

        public async Task<FavoriteMutationResult> AddFavoriteAsync(
            int listingId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (listingId <= 0)
            {
                return new FavoriteMutationResult
                {
                    IsSuccess = false,
                    AddOutcome = FavoriteAddOutcome.Failed,
                    ErrorMessage = "Geçersiz ilan kimliği."
                };
            }

            FavoriteMutationResult guardFailure = await GuardStandardUserMutationAsync(cancellationToken).ConfigureAwait(false);
            if (guardFailure != null)
            {
                guardFailure.AddOutcome = FavoriteAddOutcome.Failed;
                return guardFailure;
            }

            SessionContext session = _sessionManager.CurrentSession;

            try
            {
                FavoriteWriteDbResult dbResult = await _favoriteRepository
                    .AddFavoriteAsync(session.UserId, listingId, cancellationToken)
                    .ConfigureAwait(false);

                if (dbResult.IsCommitOutcomeUncertain)
                {
                    bool authoritative = await TryReadAuthoritativeFavoriteStateAsync(session.UserId, listingId).ConfigureAwait(false);
                    return new FavoriteMutationResult
                    {
                        IsSuccess = false,
                        IsFavorite = authoritative,
                        IsCommitOutcomeUncertain = true,
                        AddOutcome = FavoriteAddOutcome.Failed,
                        ErrorMessage = "Favori ekleme işleminin veri tabanı sonucu doğrulanamadı. Ekran güncel duruma göre yenilendi.",
                        SessionId = session.SessionId
                    };
                }

                if (!_sessionManager.IsSessionActive(session))
                {
                    return new FavoriteMutationResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        AddOutcome = FavoriteAddOutcome.Failed,
                        ErrorMessage = "Oturumunuz sonlandırıldığı için işlem tamamlanamadı."
                    };
                }

                if (dbResult.AddOutcome == FavoriteAddOutcome.ListingNotVisible)
                {
                    return new FavoriteMutationResult
                    {
                        IsSuccess = false,
                        IsFavorite = false,
                        WasChanged = false,
                        ListingNotVisible = true,
                        AddOutcome = FavoriteAddOutcome.ListingNotVisible,
                        ErrorMessage = "Bu ilan şu anda yayında olmadığı için favorilere eklenemez.",
                        SessionId = session.SessionId
                    };
                }

                return new FavoriteMutationResult
                {
                    IsSuccess = true,
                    IsFavorite = true,
                    WasChanged = dbResult.WasChanged,
                    AddOutcome = dbResult.AddOutcome,
                    SessionId = session.SessionId
                };
            }
            catch (OperationCanceledException)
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
                bool authoritative = await TryReadAuthoritativeFavoriteStateAsync(session.UserId, listingId).ConfigureAwait(false);
                return new FavoriteMutationResult
                {
                    IsSuccess = false,
                    IsFavorite = authoritative,
                    AddOutcome = FavoriteAddOutcome.Failed,
                    ErrorMessage = err.UserMessage,
                    SessionId = session.SessionId
                };
            }
        }

        public async Task<FavoriteMutationResult> RemoveFavoriteAsync(
            int listingId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (listingId <= 0)
            {
                return new FavoriteMutationResult
                {
                    IsSuccess = false,
                    RemoveOutcome = FavoriteRemoveOutcome.Failed,
                    ErrorMessage = "Geçersiz ilan kimliği."
                };
            }

            FavoriteMutationResult guardFailure = await GuardStandardUserMutationAsync(cancellationToken).ConfigureAwait(false);
            if (guardFailure != null)
            {
                guardFailure.RemoveOutcome = FavoriteRemoveOutcome.Failed;
                return guardFailure;
            }

            SessionContext session = _sessionManager.CurrentSession;

            try
            {
                FavoriteWriteDbResult dbResult = await _favoriteRepository
                    .RemoveFavoriteAsync(session.UserId, listingId, cancellationToken)
                    .ConfigureAwait(false);

                if (dbResult.IsCommitOutcomeUncertain)
                {
                    bool authoritative = await TryReadAuthoritativeFavoriteStateAsync(session.UserId, listingId).ConfigureAwait(false);
                    return new FavoriteMutationResult
                    {
                        IsSuccess = false,
                        IsFavorite = authoritative,
                        IsCommitOutcomeUncertain = true,
                        RemoveOutcome = FavoriteRemoveOutcome.Failed,
                        ErrorMessage = "Favori kaldırma işleminin veri tabanı sonucu doğrulanamadı. Ekran güncel duruma göre yenilendi.",
                        SessionId = session.SessionId
                    };
                }

                if (!_sessionManager.IsSessionActive(session))
                {
                    return new FavoriteMutationResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        RemoveOutcome = FavoriteRemoveOutcome.Failed,
                        ErrorMessage = "Oturumunuz sonlandırıldığı için işlem tamamlanamadı."
                    };
                }

                return new FavoriteMutationResult
                {
                    IsSuccess = true,
                    IsFavorite = false,
                    WasChanged = dbResult.WasChanged,
                    RemoveOutcome = dbResult.RemoveOutcome,
                    SessionId = session.SessionId
                };
            }
            catch (OperationCanceledException)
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
                bool authoritative = await TryReadAuthoritativeFavoriteStateAsync(session.UserId, listingId).ConfigureAwait(false);
                return new FavoriteMutationResult
                {
                    IsSuccess = false,
                    IsFavorite = authoritative,
                    RemoveOutcome = FavoriteRemoveOutcome.Failed,
                    ErrorMessage = err.UserMessage,
                    SessionId = session.SessionId
                };
            }
        }

        /// <summary>
        /// UI'dan gelen mevcut kalp durumunu körlemesine çevirmek yerine açık ekleme/kaldırma
        /// niyetine göre idempotent favori mutasyonu yürütür.
        /// </summary>
        public Task<FavoriteMutationResult> SetFavoriteAsync(
            int listingId,
            bool desiredFavoriteState,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            return desiredFavoriteState
                ? AddFavoriteAsync(listingId, cancellationToken)
                : RemoveFavoriteAsync(listingId, cancellationToken);
        }

        /// <summary>
        /// Mevcut PostgreSQL durumunu okuyarak tersine çevirir (gerekli durumlarda kullanım için).
        /// </summary>
        public async Task<FavoriteMutationResult> ToggleFavoriteAsync(
            int listingId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (listingId <= 0)
            {
                return new FavoriteMutationResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Geçersiz ilan kimliği."
                };
            }

            FavoriteMutationResult guardFailure = await GuardStandardUserMutationAsync(cancellationToken).ConfigureAwait(false);
            if (guardFailure != null)
            {
                return guardFailure;
            }

            SessionContext session = _sessionManager.CurrentSession;
            bool currentlyFavorite = await _favoriteRepository
                .IsFavoriteAsync(session.UserId, listingId, cancellationToken)
                .ConfigureAwait(false);

            return currentlyFavorite
                ? await RemoveFavoriteAsync(listingId, cancellationToken).ConfigureAwait(false)
                : await AddFavoriteAsync(listingId, cancellationToken).ConfigureAwait(false);
        }

        private async Task<FavoriteMutationResult> GuardStandardUserMutationAsync(CancellationToken cancellationToken)
        {
            SessionContext session = _sessionManager.CurrentSession;
            if (session == null || !session.IsAuthenticated || session.UserId <= 0)
            {
                return new FavoriteMutationResult
                {
                    IsSuccess = false,
                    SessionInvalidated = true,
                    ErrorMessage = "Oturumunuz sona ermiş. Lütfen tekrar giriş yapın."
                };
            }

            if (session.Role != UserRole.User)
            {
                return new FavoriteMutationResult
                {
                    IsSuccess = false,
                    SessionInvalidated = false,
                    ErrorMessage = "Favori işlemleri yalnızca standart kullanıcı (User) hesapları için kullanılabilir."
                };
            }

            UserRoleStatusSnapshot snapshot = await _authService
                .ValidateCurrentSessionAsync(cancellationToken)
                .ConfigureAwait(false);

            if (snapshot == null ||
                snapshot.Status != UserStatus.Active ||
                snapshot.Role != UserRole.User ||
                !_sessionManager.IsSessionActive(session))
            {
                return new FavoriteMutationResult
                {
                    IsSuccess = false,
                    SessionInvalidated = true,
                    ErrorMessage = "Oturumunuz geçersiz hale geldi. Lütfen tekrar giriş yapın."
                };
            }

            return null;
        }

        private async Task<bool> ValidateStandardUserSessionAsync(CancellationToken cancellationToken)
        {
            SessionContext session = _sessionManager.CurrentSession;
            if (session == null || !session.IsAuthenticated || session.UserId <= 0 || session.Role != UserRole.User)
            {
                return false;
            }

            UserRoleStatusSnapshot snapshot = await _authService
                .ValidateCurrentSessionAsync(cancellationToken)
                .ConfigureAwait(false);

            return snapshot != null &&
                   snapshot.Status == UserStatus.Active &&
                   snapshot.Role == UserRole.User &&
                   _sessionManager.IsSessionActive(session);
        }

        private async Task<bool> TryReadAuthoritativeFavoriteStateAsync(int userId, int listingId)
        {
            try
            {
                return await _favoriteRepository
                    .IsFavoriteAsync(userId, listingId, CancellationToken.None)
                    .ConfigureAwait(false);
            }
            catch
            {
                return false;
            }
        }

        private static Task<Dictionary<int, Bitmap>> DecodeCoverBitmapsAsync(
            Dictionary<int, ListingBinaryImage> rawCovers,
            CancellationToken cancellationToken)
        {
            return Task.Run(() =>
            {
                Dictionary<int, Bitmap> decoded = new Dictionary<int, Bitmap>(rawCovers.Count);
                try
                {
                    foreach (KeyValuePair<int, ListingBinaryImage> kvp in rawCovers)
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        if (kvp.Value == null || kvp.Value.ImageData == null || kvp.Value.ImageData.Length == 0)
                        {
                            continue;
                        }

                        Bitmap bmp = ListingImageDecoder.DecodeToOwnedBitmap(
                            kvp.Value.ImageData,
                            ListingImageDecoder.DefaultCardMaxWidth,
                            ListingImageDecoder.DefaultCardMaxHeight);

                        if (bmp != null)
                        {
                            decoded[kvp.Key] = bmp;
                        }
                    }

                    return decoded;
                }
                catch
                {
                    foreach (Bitmap bmp in decoded.Values)
                    {
                        if (bmp != null)
                        {
                            bmp.Dispose();
                        }
                    }

                    throw;
                }
            }, cancellationToken);
        }

        private static void DisposeItemImages(List<FavoriteListingItemModel> items)
        {
            if (items == null)
            {
                return;
            }

            for (int i = 0; i < items.Count; i++)
            {
                FavoriteListingItemModel item = items[i];
                if (item != null && item.Listing != null && item.Listing.CoverImage != null)
                {
                    item.Listing.CoverImage.Dispose();
                    item.Listing.CoverImage = null;
                }
            }
        }
    }
}
