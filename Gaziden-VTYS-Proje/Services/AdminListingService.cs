using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using Gaziden_VTYS_Proje.Data.Postgres;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.Models.Auth;
using Gaziden_VTYS_Proje.Security;

namespace Gaziden_VTYS_Proje.Services
{
    /// <summary>
    /// Yönetici ilan yönetimi ve moderasyon işlemleri için merkezi servis katmanı.
    /// Her korumalı işlemde RequireAdminSession, canlı ValidateCurrentSessionAsync ve
    /// SessionId doğrulaması uygular; görsel çözümlemelerini UI thread dışında yürütür.
    /// </summary>
    public sealed class AdminListingService
    {
        private readonly AdminListingRepository _repository;
        private readonly SessionManager _sessionManager;
        private readonly IAuthService _authService;

        public AdminListingService(
            AdminListingRepository repository,
            SessionManager sessionManager,
            IAuthService authService)
        {
            if (repository == null) throw new ArgumentNullException("repository");
            if (sessionManager == null) throw new ArgumentNullException("sessionManager");
            if (authService == null) throw new ArgumentNullException("authService");

            _repository = repository;
            _sessionManager = sessionManager;
            _authService = authService;
        }

        public async Task<AdminListingListReadResult> GetListingsAsync(
            AdminListingFilterCriteria criteria = null,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            AdminListingFilterCriteria filter = criteria ?? new AdminListingFilterCriteria();
            string validationError = filter.Validate();
            if (validationError != null)
            {
                return new AdminListingListReadResult
                {
                    IsSuccess = false,
                    ErrorMessage = validationError
                };
            }

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new AdminListingListReadResult
                {
                    IsSuccess = false,
                    SessionInvalidated = invalidated,
                    AccessDenied = denied,
                    ErrorMessage = guardError
                };
            }

            SessionContext adminSession = _sessionManager.CurrentSession;
            List<AdminListingItemModel> listings = null;
            try
            {
                Tuple<AdminListingSummary, List<AdminListingItemModel>> data = await _repository
                    .GetListingsForAdminAsync(adminSession.UserId, filter, cancellationToken)
                    .ConfigureAwait(false);

                AdminListingSummary summary = data.Item1;
                listings = data.Item2;

                string partialWarning = null;
                if (listings.Count > 0)
                {
                    int[] ids = new int[listings.Count];
                    for (int i = 0; i < listings.Count; i++)
                    {
                        ids[i] = listings[i].ListingId;
                    }

                    try
                    {
                        Dictionary<int, ListingBinaryImage> covers = await _repository
                            .GetCoverImagesByListingIdsAsync(adminSession.UserId, ids, cancellationToken)
                            .ConfigureAwait(false);

                        Dictionary<int, Bitmap> decoded = await DecodeCoverBitmapsAsync(covers, cancellationToken).ConfigureAwait(false);
                        for (int i = 0; i < listings.Count; i++)
                        {
                            Bitmap bmp;
                            if (decoded.TryGetValue(listings[i].ListingId, out bmp))
                            {
                                listings[i].CoverImage = bmp;
                            }
                        }
                    }
                    catch (OperationCanceledException)
                    {
                        DisposeItemCovers(listings);
                        throw;
                    }
                    catch (Exception)
                    {
                        partialWarning = "Bazı ilan kapak görselleri yüklenemedi.";
                    }
                }

                if (!_sessionManager.IsSessionActive(adminSession))
                {
                    DisposeItemCovers(listings);
                    return new AdminListingListReadResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Oturumunuz sonlandırıldığı için ilan listesi ekrana yansıtılmadı."
                    };
                }

                return new AdminListingListReadResult
                {
                    IsSuccess = true,
                    SessionId = adminSession.SessionId,
                    Summary = summary,
                    Listings = listings,
                    PartialWarning = partialWarning
                };
            }
            catch (OperationCanceledException)
            {
                DisposeItemCovers(listings);
                throw;
            }
            catch (Exception ex)
            {
                DisposeItemCovers(listings);
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return new AdminListingListReadResult
                {
                    IsSuccess = false,
                    ErrorMessage = err.UserMessage,
                    SessionId = adminSession.SessionId
                };
            }
        }

        public async Task<AdminListingDetailReadResult> GetListingDetailAsync(
            int listingId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (listingId <= 0)
            {
                return new AdminListingDetailReadResult
                {
                    IsSuccess = false,
                    NotFound = true,
                    ErrorMessage = "Geçersiz ilan numarası."
                };
            }

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new AdminListingDetailReadResult
                {
                    IsSuccess = false,
                    SessionInvalidated = invalidated,
                    AccessDenied = denied,
                    ErrorMessage = guardError
                };
            }

            SessionContext adminSession = _sessionManager.CurrentSession;
            ListingDetailModel detail = null;
            try
            {
                Tuple<ListingDetailModel, List<ListingBinaryImage>, long, List<ModerationHistoryEntryModel>> data =
                    await _repository.GetListingDetailForAdminAsync(adminSession.UserId, listingId, cancellationToken).ConfigureAwait(false);

                if (data == null || data.Item1 == null)
                {
                    return new AdminListingDetailReadResult
                    {
                        IsSuccess = false,
                        NotFound = true,
                        ErrorMessage = "Seçilen ilan bulunamadı.",
                        SessionId = adminSession.SessionId
                    };
                }

                detail = data.Item1;
                string partialWarning = null;
                try
                {
                    detail.GalleryImages = await DecodeGalleryBitmapsAsync(data.Item2, cancellationToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    DisposeDetailImages(detail);
                    throw;
                }
                catch (Exception)
                {
                    partialWarning = "İlan fotoğraflarının bir kısmı yüklenemedi.";
                }

                if (!_sessionManager.IsSessionActive(adminSession))
                {
                    DisposeDetailImages(detail);
                    return new AdminListingDetailReadResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Oturumunuz sonlandırıldığı için ilan detayı kapatıldı."
                    };
                }

                return new AdminListingDetailReadResult
                {
                    IsSuccess = true,
                    SessionId = adminSession.SessionId,
                    Detail = detail,
                    FavoriteCount = data.Item3,
                    ModerationHistory = data.Item4,
                    PartialWarning = partialWarning
                };
            }
            catch (OperationCanceledException)
            {
                DisposeDetailImages(detail);
                throw;
            }
            catch (Exception ex)
            {
                DisposeDetailImages(detail);
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return new AdminListingDetailReadResult
                {
                    IsSuccess = false,
                    ErrorMessage = err.UserMessage,
                    SessionId = adminSession.SessionId
                };
            }
        }

        public async Task<ListingForEditReadResult> GetListingForEditAsync(
            int listingId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (listingId <= 0)
            {
                return new ListingForEditReadResult
                {
                    IsSuccess = false,
                    NotFoundOrForbidden = true,
                    ErrorMessage = "Geçersiz ilan numarası."
                };
            }

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new ListingForEditReadResult
                {
                    IsSuccess = false,
                    SessionInvalidated = invalidated,
                    ErrorMessage = guardError
                };
            }

            SessionContext adminSession = _sessionManager.CurrentSession;
            try
            {
                Tuple<ListingDetailModel, List<ListingBinaryImage>, long, List<ModerationHistoryEntryModel>> data =
                    await _repository.GetListingDetailForAdminAsync(adminSession.UserId, listingId, cancellationToken).ConfigureAwait(false);

                if (data == null || data.Item1 == null || data.Item1.Preview == null)
                {
                    return new ListingForEditReadResult
                    {
                        IsSuccess = false,
                        NotFoundOrForbidden = true,
                        ErrorMessage = "Düzenlenecek ilan bulunamadı."
                    };
                }

                if (data.Item1.Preview.Status == ListingStatus.Sold)
                {
                    return new ListingForEditReadResult
                    {
                        IsSuccess = false,
                        NotFoundOrForbidden = true,
                        ErrorMessage = "Satıldı durumundaki ilanlar düzenlenemez."
                    };
                }

                if (!_sessionManager.IsSessionActive(adminSession))
                {
                    return new ListingForEditReadResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Oturumunuz sonlandırıldığı için düzenleme ekranı açılamadı."
                    };
                }

                return new ListingForEditReadResult
                {
                    IsSuccess = true,
                    Detail = data.Item1,
                    OriginalImages = data.Item2
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return new ListingForEditReadResult
                {
                    IsSuccess = false,
                    ErrorMessage = err.UserMessage
                };
            }
        }

        public async Task<ListingMutationResult> UpdateListingAsync(
            int listingId,
            DateTimeOffset? expectedUpdatedAt,
            ListingDraftModel draft,
            bool replaceImages,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (listingId <= 0)
            {
                return new ListingMutationResult { IsSuccess = false, ErrorMessage = "Geçersiz ilan numarası." };
            }

            if (draft == null)
            {
                return new ListingMutationResult { IsSuccess = false, ErrorMessage = "İlan taslak verisi boş olamaz." };
            }

            if (draft.ModelYear < short.MinValue || draft.ModelYear > short.MaxValue)
            {
                return new ListingMutationResult { IsSuccess = false, ErrorMessage = "Model yılı geçerli aralıkta değil." };
            }

            byte[][] imgData = null;
            string[] imgNames = null;
            string[] imgMimes = null;
            short[] imgOrders = null;

            if (replaceImages)
            {
                string imgErr = ListingImageValidator.BuildParallelArraysFromDraft(
                    draft.Photos,
                    out imgData,
                    out imgNames,
                    out imgMimes,
                    out imgOrders);
                if (imgErr != null)
                {
                    return new ListingMutationResult { IsSuccess = false, ErrorMessage = imgErr };
                }
            }

            UpdateListingDbCommand command = new UpdateListingDbCommand
            {
                ListingId = listingId,
                ExpectedUpdatedAt = expectedUpdatedAt,
                CheckConcurrency = true,
                ModelId = draft.VehicleModelId,
                CategoryId = draft.CategoryId,
                DistrictId = draft.DistrictId,
                TrimLevel = draft.TrimLevel,
                ModelYear = (short)draft.ModelYear,
                Mileage = draft.Mileage,
                FuelType = draft.FuelType,
                Transmission = draft.Transmission,
                BodyType = draft.BodyType,
                Color = draft.Color,
                VehicleCondition = draft.VehicleCondition,
                EngineDisplacementCc = draft.EngineDisplacementCc,
                EnginePowerHp = draft.EnginePowerHp,
                DriveType = draft.DriveType,
                HasHeavyDamageRecord = draft.HasHeavyDamageRecord,
                Title = draft.Title,
                Description = draft.Description,
                Price = draft.Price,
                IsExchangeAvailable = draft.IsExchangeAvailable,
                HasWarranty = draft.HasWarranty,
                ReplaceImages = replaceImages,
                ImageData = imgData,
                ImageFileNames = imgNames,
                ImageMimeTypes = imgMimes,
                ImageDisplayOrders = imgOrders
            };

            string cmdErr = command.Validate();
            if (cmdErr != null)
            {
                return new ListingMutationResult { IsSuccess = false, ErrorMessage = cmdErr };
            }

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new ListingMutationResult
                {
                    IsSuccess = false,
                    SessionInvalidated = invalidated,
                    ErrorMessage = guardError
                };
            }

            SessionContext adminSession = _sessionManager.CurrentSession;
            try
            {
                DateTimeOffset updatedAt = await _repository
                    .UpdateListingAsAdminAsync(adminSession.UserId, command, cancellationToken)
                    .ConfigureAwait(false);

                return new ListingMutationResult
                {
                    IsSuccess = true,
                    UpdatedAt = updatedAt
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                return BuildMutationFailure(ex);
            }
        }

        public async Task<AdminModerationMutationResult> RestrictListingAsync(
            int listingId,
            string reason,
            string note,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (listingId <= 0)
            {
                return new AdminModerationMutationResult { IsSuccess = false, ErrorMessage = "Geçersiz ilan numarası." };
            }

            string cleanReason = (reason ?? string.Empty).Trim();
            string cleanNote = (note ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(cleanReason))
            {
                return new AdminModerationMutationResult { IsSuccess = false, ErrorMessage = "Lütfen bir moderasyon nedeni seçin." };
            }

            if (cleanReason.Length > 100)
            {
                return new AdminModerationMutationResult { IsSuccess = false, ErrorMessage = "Moderasyon nedeni en fazla 100 karakter olabilir." };
            }

            if (string.Equals(cleanReason, "Diğer", StringComparison.OrdinalIgnoreCase) && string.IsNullOrEmpty(cleanNote))
            {
                return new AdminModerationMutationResult { IsSuccess = false, ErrorMessage = "'Diğer' nedeni seçildiğinde açıklama girilmesi zorunludur." };
            }

            if (cleanNote.Length > 500)
            {
                return new AdminModerationMutationResult { IsSuccess = false, ErrorMessage = "Moderasyon açıklaması en fazla 500 karakter olabilir." };
            }

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new AdminModerationMutationResult
                {
                    IsSuccess = false,
                    SessionInvalidated = invalidated,
                    AccessDenied = denied,
                    ErrorMessage = guardError
                };
            }

            SessionContext adminSession = _sessionManager.CurrentSession;
            try
            {
                int moderationId = await _repository
                    .RestrictListingAsync(adminSession.UserId, listingId, cleanReason, cleanNote, cancellationToken)
                    .ConfigureAwait(false);

                return new AdminModerationMutationResult
                {
                    IsSuccess = true,
                    SessionId = adminSession.SessionId,
                    ModerationId = moderationId
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                return BuildModerationFailure(ex, adminSession.SessionId);
            }
        }

        public async Task<AdminModerationMutationResult> RemoveListingRestrictionAsync(
            int listingId,
            string note = null,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (listingId <= 0)
            {
                return new AdminModerationMutationResult { IsSuccess = false, ErrorMessage = "Geçersiz ilan numarası." };
            }

            string cleanNote = (note ?? string.Empty).Trim();
            if (cleanNote.Length > 500)
            {
                return new AdminModerationMutationResult { IsSuccess = false, ErrorMessage = "Moderasyon açıklaması en fazla 500 karakter olabilir." };
            }

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new AdminModerationMutationResult
                {
                    IsSuccess = false,
                    SessionInvalidated = invalidated,
                    AccessDenied = denied,
                    ErrorMessage = guardError
                };
            }

            SessionContext adminSession = _sessionManager.CurrentSession;
            try
            {
                int moderationId = await _repository
                    .RemoveListingRestrictionAsync(adminSession.UserId, listingId, cleanNote, cancellationToken)
                    .ConfigureAwait(false);

                return new AdminModerationMutationResult
                {
                    IsSuccess = true,
                    SessionId = adminSession.SessionId,
                    ModerationId = moderationId
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                return BuildModerationFailure(ex, adminSession.SessionId);
            }
        }

        public async Task<ListingMutationResult> DeleteListingAsync(
            int listingId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (listingId <= 0)
            {
                return new ListingMutationResult { IsSuccess = false, ErrorMessage = "Geçersiz ilan numarası." };
            }

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new ListingMutationResult
                {
                    IsSuccess = false,
                    SessionInvalidated = invalidated,
                    ErrorMessage = guardError
                };
            }

            SessionContext adminSession = _sessionManager.CurrentSession;
            try
            {
                await _repository
                    .DeleteListingAsAdminAsync(adminSession.UserId, listingId, cancellationToken)
                    .ConfigureAwait(false);

                return new ListingMutationResult { IsSuccess = true };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                return BuildMutationFailure(ex);
            }
        }

        public async Task<AdminModerationHistoryReadResult> GetModerationHistoryAsync(
            int listingId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (listingId <= 0)
            {
                return new AdminModerationHistoryReadResult { IsSuccess = false, ErrorMessage = "Geçersiz ilan numarası." };
            }

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new AdminModerationHistoryReadResult
                {
                    IsSuccess = false,
                    SessionInvalidated = invalidated,
                    AccessDenied = denied,
                    ErrorMessage = guardError
                };
            }

            SessionContext adminSession = _sessionManager.CurrentSession;
            try
            {
                List<ModerationHistoryEntryModel> history = await _repository
                    .GetModerationHistoryAsync(adminSession.UserId, listingId, cancellationToken)
                    .ConfigureAwait(false);

                if (!_sessionManager.IsSessionActive(adminSession))
                {
                    return new AdminModerationHistoryReadResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Oturumunuz sonlandırıldığı için moderasyon geçmişi görüntülenmedi."
                    };
                }

                return new AdminModerationHistoryReadResult
                {
                    IsSuccess = true,
                    SessionId = adminSession.SessionId,
                    History = history
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return new AdminModerationHistoryReadResult
                {
                    IsSuccess = false,
                    ErrorMessage = err.UserMessage,
                    SessionId = adminSession.SessionId
                };
            }
        }

        public async Task<AdminListingFilterOptionsResult> GetFilterOptionsAsync(
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new AdminListingFilterOptionsResult
                {
                    IsSuccess = false,
                    SessionInvalidated = invalidated,
                    AccessDenied = denied,
                    ErrorMessage = guardError
                };
            }

            SessionContext adminSession = _sessionManager.CurrentSession;
            try
            {
                Tuple<List<VehicleBrandModel>, List<CityModel>> data = await _repository
                    .GetFilterBrandsAndCitiesAsync(adminSession.UserId, cancellationToken)
                    .ConfigureAwait(false);

                if (!_sessionManager.IsSessionActive(adminSession))
                {
                    return new AdminListingFilterOptionsResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Oturumunuz sonlandırıldığı için filtre verileri yüklenmedi."
                    };
                }

                return new AdminListingFilterOptionsResult
                {
                    IsSuccess = true,
                    SessionId = adminSession.SessionId,
                    Brands = data.Item1,
                    Cities = data.Item2
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return new AdminListingFilterOptionsResult
                {
                    IsSuccess = false,
                    ErrorMessage = err.UserMessage,
                    SessionId = adminSession.SessionId
                };
            }
        }

        public async Task<AdminListingModelsByBrandResult> GetModelsByBrandForFilterAsync(
            int brandId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new AdminListingModelsByBrandResult
                {
                    IsSuccess = false,
                    SessionInvalidated = invalidated,
                    AccessDenied = denied,
                    ErrorMessage = guardError
                };
            }

            SessionContext adminSession = _sessionManager.CurrentSession;
            try
            {
                List<VehicleModelEntry> models = await _repository
                    .GetModelsByBrandForFilterAsync(adminSession.UserId, brandId, cancellationToken)
                    .ConfigureAwait(false);

                if (!_sessionManager.IsSessionActive(adminSession))
                {
                    return new AdminListingModelsByBrandResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Oturumunuz sonlandırıldığı için model listesi yüklenmedi."
                    };
                }

                return new AdminListingModelsByBrandResult
                {
                    IsSuccess = true,
                    SessionId = adminSession.SessionId,
                    Models = models
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return new AdminListingModelsByBrandResult
                {
                    IsSuccess = false,
                    ErrorMessage = err.UserMessage,
                    SessionId = adminSession.SessionId
                };
            }
        }

        private async Task<bool> TryValidateActiveAdminAsync(CancellationToken cancellationToken)
        {
            SessionContext adminSession;
            try
            {
                adminSession = _sessionManager.RequireAdminSession();
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }

            UserRoleStatusSnapshot liveState = await _authService.ValidateCurrentSessionAsync(cancellationToken).ConfigureAwait(false);
            if (liveState == null ||
                liveState.Status != UserStatus.Active ||
                liveState.Role != UserRole.Admin ||
                !_sessionManager.IsSessionActive(adminSession))
            {
                return false;
            }

            return true;
        }

        private void ResolveGuardFailure(out bool sessionInvalidated, out bool accessDenied, out string errorMessage)
        {
            SessionContext current = _sessionManager.CurrentSession;
            if (current != null && current.IsAuthenticated && current.Role != UserRole.Admin)
            {
                sessionInvalidated = false;
                accessDenied = true;
                errorMessage = "Bu işlem yalnızca aktif yönetici hesapları için yetkilendirilmiştir.";
                return;
            }

            sessionInvalidated = true;
            accessDenied = false;
            errorMessage = "Yönetici oturumunuz artık geçerli değil. Lütfen tekrar giriş yapın.";
        }

        private static ListingMutationResult BuildMutationFailure(Exception ex)
        {
            DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
            bool uncertain = err.Category == DatabaseErrorCategory.ConnectionFailure ||
                             err.Category == DatabaseErrorCategory.Timeout ||
                             err.Category == DatabaseErrorCategory.UserCancelled;

            return new ListingMutationResult
            {
                IsSuccess = false,
                IsConcurrencyConflict = err.Category == DatabaseErrorCategory.ConcurrencyConflict,
                IsCommitOutcomeUncertain = uncertain,
                ErrorMessage = uncertain
                    ? err.UserMessage + " İşlem sunucuda tamamlanmış olabileceğinden lütfen ilan listesini yenileyerek kontrol edin."
                    : err.UserMessage
            };
        }

        private static AdminModerationMutationResult BuildModerationFailure(Exception ex, Guid sessionId)
        {
            DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
            bool uncertain = err.Category == DatabaseErrorCategory.ConnectionFailure ||
                             err.Category == DatabaseErrorCategory.Timeout ||
                             err.Category == DatabaseErrorCategory.UserCancelled;

            return new AdminModerationMutationResult
            {
                IsSuccess = false,
                SessionId = sessionId,
                AccessDenied = err.Category == DatabaseErrorCategory.InsufficientPrivilege,
                IsCommitOutcomeUncertain = uncertain,
                ErrorMessage = uncertain
                    ? err.UserMessage + " İşlem sunucuda tamamlanmış olabileceğinden lütfen ilan listesini yenileyerek kontrol edin."
                    : err.UserMessage
            };
        }

        private static Task<Dictionary<int, Bitmap>> DecodeCoverBitmapsAsync(
            Dictionary<int, ListingBinaryImage> covers,
            CancellationToken cancellationToken)
        {
            return Task.Run(() =>
            {
                Dictionary<int, Bitmap> decoded = new Dictionary<int, Bitmap>();
                try
                {
                    foreach (KeyValuePair<int, ListingBinaryImage> pair in covers)
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        if (pair.Value == null || pair.Value.ImageData == null)
                        {
                            continue;
                        }

                        Bitmap bmp = ListingImageDecoder.DecodeToOwnedBitmap(
                            pair.Value.ImageData,
                            ListingImageDecoder.DefaultCardMaxWidth,
                            ListingImageDecoder.DefaultCardMaxHeight);
                        if (bmp != null)
                        {
                            decoded[pair.Key] = bmp;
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

        private static Task<List<ListingGalleryImageModel>> DecodeGalleryBitmapsAsync(
            List<ListingBinaryImage> rows,
            CancellationToken cancellationToken)
        {
            return Task.Run(() =>
            {
                List<ListingGalleryImageModel> gallery = new List<ListingGalleryImageModel>();
                try
                {
                    for (int i = 0; i < rows.Count; i++)
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        ListingBinaryImage row = rows[i];
                        Bitmap bmp = ListingImageDecoder.DecodeToOwnedBitmap(
                            row.ImageData,
                            ListingImageDecoder.DefaultGalleryMaxWidth,
                            ListingImageDecoder.DefaultGalleryMaxHeight);

                        gallery.Add(new ListingGalleryImageModel
                        {
                            PerspectiveKey = "photo_" + row.DisplayOrder,
                            Caption = string.IsNullOrWhiteSpace(row.FileName) ? ("Görsel " + row.DisplayOrder) : row.FileName,
                            LocalImage = bmp
                        });
                    }

                    return gallery;
                }
                catch
                {
                    for (int i = 0; i < gallery.Count; i++)
                    {
                        if (gallery[i] != null && gallery[i].LocalImage != null)
                        {
                            gallery[i].LocalImage.Dispose();
                        }
                    }

                    throw;
                }
            }, cancellationToken);
        }

        private static void DisposeItemCovers(List<AdminListingItemModel> listings)
        {
            if (listings == null)
            {
                return;
            }

            for (int i = 0; i < listings.Count; i++)
            {
                if (listings[i] != null && listings[i].CoverImage != null)
                {
                    listings[i].CoverImage.Dispose();
                    listings[i].CoverImage = null;
                }
            }
        }

        private static void DisposeDetailImages(ListingDetailModel detail)
        {
            if (detail == null || detail.GalleryImages == null)
            {
                return;
            }

            for (int i = 0; i < detail.GalleryImages.Count; i++)
            {
                if (detail.GalleryImages[i] != null && detail.GalleryImages[i].LocalImage != null)
                {
                    detail.GalleryImages[i].LocalImage.Dispose();
                    detail.GalleryImages[i].LocalImage = null;
                }
            }
        }
    }
}
