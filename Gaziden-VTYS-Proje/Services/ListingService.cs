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
    public sealed class HomeListingsResult
    {
        public bool IsSuccess { get; set; }
        public bool SessionInvalidated { get; set; }
        public string ErrorMessage { get; set; }
        public string PartialWarning { get; set; }
        public long TotalVisibleCount { get; set; }
        public List<ListingPreviewModel> Listings { get; set; }
        public Guid SessionId { get; set; }

        public HomeListingsResult()
        {
            Listings = new List<ListingPreviewModel>();
        }

        public void DisposeOwnedImages()
        {
            if (Listings == null)
            {
                return;
            }

            for (int i = 0; i < Listings.Count; i++)
            {
                if (Listings[i] != null && Listings[i].CoverImage != null)
                {
                    Listings[i].CoverImage.Dispose();
                    Listings[i].CoverImage = null;
                }
            }
        }
    }

    public sealed class ListingDetailReadResult
    {
        public bool IsSuccess { get; set; }
        public bool NotFoundOrHidden { get; set; }
        public bool SessionInvalidated { get; set; }
        public string ErrorMessage { get; set; }
        public string PartialWarning { get; set; }
        public ListingDetailModel Detail { get; set; }
        public Guid SessionId { get; set; }

        public void DisposeOwnedImages()
        {
            if (Detail == null || Detail.GalleryImages == null)
            {
                return;
            }

            for (int i = 0; i < Detail.GalleryImages.Count; i++)
            {
                ListingGalleryImageModel img = Detail.GalleryImages[i];
                if (img != null && img.LocalImage != null)
                {
                    img.LocalImage.Dispose();
                    img.LocalImage = null;
                }
            }
        }
    }

    /// <summary>
    /// Standart kullanıcı ana sayfası ve ilan detayları için merkezi salt okunur servis katmanıdır.
    /// Her ekran operasyonunda canlı oturumu doğrular, toplu kapak/favori sorgularını yönetir
    /// ve görsel decode işlemlerini kontrollü şekilde UI iş parçacığı dışında gerçekleştirir.
    /// </summary>
    public sealed class ListingService
    {
        private readonly ListingRepository _listingRepository;
        private readonly FavoriteRepository _favoriteRepository;
        private readonly SessionManager _sessionManager;
        private readonly IAuthService _authService;

        public ListingService(
            ListingRepository listingRepository,
            FavoriteRepository favoriteRepository,
            SessionManager sessionManager,
            IAuthService authService)
        {
            if (listingRepository == null)
            {
                throw new ArgumentNullException("listingRepository");
            }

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

            _listingRepository = listingRepository;
            _favoriteRepository = favoriteRepository;
            _sessionManager = sessionManager;
            _authService = authService;
        }

        public async Task<HomeListingsResult> GetHomeListingsAsync(
            ListingFilterCriteria criteria = null,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            SessionContext session = _sessionManager.CurrentSession;
            if (session == null || !session.IsAuthenticated)
            {
                return new HomeListingsResult
                {
                    IsSuccess = false,
                    SessionInvalidated = true,
                    ErrorMessage = "Oturumunuz sona ermiş. Lütfen tekrar giriş yapın."
                };
            }

            ListingFilterCriteria filter = criteria ?? new ListingFilterCriteria();
            string validationError = filter.Validate();
            if (validationError != null)
            {
                return new HomeListingsResult
                {
                    IsSuccess = false,
                    ErrorMessage = validationError,
                    SessionId = session.SessionId
                };
            }

            List<ListingPreviewModel> listings = null;
            try
            {
                UserRoleStatusSnapshot liveState = await _authService.ValidateCurrentSessionAsync(cancellationToken).ConfigureAwait(false);
                if (liveState == null || liveState.Status != UserStatus.Active || !_sessionManager.IsSessionActive(session))
                {
                    return new HomeListingsResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Hesabınızın oturumu artık geçerli değil. Lütfen tekrar giriş yapın."
                    };
                }

                long totalCount = await _listingRepository.GetVisibleListingsCountAsync(cancellationToken).ConfigureAwait(false);
                listings = await _listingRepository.GetVisibleListingsAsync(filter, cancellationToken).ConfigureAwait(false);

                string partialWarning = null;
                if (listings.Count > 0)
                {
                    int[] ids = new int[listings.Count];
                    for (int i = 0; i < listings.Count; i++)
                    {
                        ids[i] = listings[i].Id;
                    }

                    HashSet<int> favoriteIds = await _favoriteRepository
                        .GetFavoriteListingIdsAsync(session.UserId, ids, cancellationToken)
                        .ConfigureAwait(false);

                    for (int i = 0; i < listings.Count; i++)
                    {
                        listings[i].IsFavorite = favoriteIds.Contains(listings[i].Id);
                    }

                    try
                    {
                        Dictionary<int, ListingBinaryImage> covers = await _listingRepository
                            .GetCoverImagesByListingIdsAsync(ids, cancellationToken)
                            .ConfigureAwait(false);

                        if (covers.Count > 0)
                        {
                            Dictionary<int, Bitmap> decoded = await DecodeCoverBitmapsAsync(covers, cancellationToken).ConfigureAwait(false);
                            for (int i = 0; i < listings.Count; i++)
                            {
                                Bitmap bmp;
                                if (decoded.TryGetValue(listings[i].Id, out bmp))
                                {
                                    listings[i].CoverImage = bmp;
                                }
                            }
                        }
                    }
                    catch (OperationCanceledException)
                    {
                        DisposePreviewListImages(listings);
                        throw;
                    }
                    catch (Exception)
                    {
                        partialWarning = "Bazı ilan kapak görselleri yüklenemedi; varsayılan önizleme gösteriliyor.";
                    }
                }

                if (!_sessionManager.IsSessionActive(session))
                {
                    DisposePreviewListImages(listings);
                    return new HomeListingsResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Oturumunuz sonlandırıldığı için veriler ekrana yansıtılmadı."
                    };
                }

                return new HomeListingsResult
                {
                    IsSuccess = true,
                    TotalVisibleCount = totalCount,
                    Listings = listings,
                    PartialWarning = partialWarning,
                    SessionId = session.SessionId
                };
            }
            catch (OperationCanceledException)
            {
                DisposePreviewListImages(listings);
                throw;
            }
            catch (Exception ex)
            {
                DisposePreviewListImages(listings);
                if (cancellationToken.IsCancellationRequested)
                {
                    throw new OperationCanceledException(cancellationToken);
                }

                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return new HomeListingsResult
                {
                    IsSuccess = false,
                    ErrorMessage = err.UserMessage,
                    SessionId = session.SessionId
                };
            }
        }

        public async Task<ListingDetailReadResult> GetListingDetailAsync(
            int listingId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            SessionContext session = _sessionManager.CurrentSession;
            if (session == null || !session.IsAuthenticated)
            {
                return new ListingDetailReadResult
                {
                    IsSuccess = false,
                    SessionInvalidated = true,
                    ErrorMessage = "Oturumunuz sona ermiş. Lütfen tekrar giriş yapın."
                };
            }

            if (listingId <= 0)
            {
                return new ListingDetailReadResult
                {
                    IsSuccess = false,
                    NotFoundOrHidden = true,
                    ErrorMessage = "Geçersiz ilan numarası.",
                    SessionId = session.SessionId
                };
            }

            ListingDetailModel detail = null;
            try
            {
                UserRoleStatusSnapshot liveState = await _authService.ValidateCurrentSessionAsync(cancellationToken).ConfigureAwait(false);
                if (liveState == null || liveState.Status != UserStatus.Active || !_sessionManager.IsSessionActive(session))
                {
                    return new ListingDetailReadResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Hesabınızın oturumu artık geçerli değil. Lütfen tekrar giriş yapın."
                    };
                }

                detail = await _listingRepository.GetVisibleListingDetailByIdAsync(listingId, cancellationToken).ConfigureAwait(false);
                if (detail == null || detail.Preview == null)
                {
                    return new ListingDetailReadResult
                    {
                        IsSuccess = false,
                        NotFoundOrHidden = true,
                        ErrorMessage = "Seçilen ilan bulunamadı veya artık yayında değil.",
                        SessionId = session.SessionId
                    };
                }

                detail.Preview.IsFavorite = await _favoriteRepository
                    .IsFavoriteAsync(session.UserId, listingId, cancellationToken)
                    .ConfigureAwait(false);

                string partialWarning = null;
                try
                {
                    List<ListingBinaryImage> galleryRows = await _listingRepository
                        .GetVisibleGalleryImagesByListingIdAsync(listingId, cancellationToken)
                        .ConfigureAwait(false);

                    List<ListingGalleryImageModel> galleryModels = await DecodeGalleryBitmapsAsync(galleryRows, cancellationToken).ConfigureAwait(false);
                    detail.GalleryImages = galleryModels;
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

                if (!_sessionManager.IsSessionActive(session))
                {
                    DisposeDetailImages(detail);
                    return new ListingDetailReadResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Oturumunuz sonlandırıldığı için ilan detayı kapatıldı."
                    };
                }

                return new ListingDetailReadResult
                {
                    IsSuccess = true,
                    Detail = detail,
                    PartialWarning = partialWarning,
                    SessionId = session.SessionId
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
                if (cancellationToken.IsCancellationRequested)
                {
                    throw new OperationCanceledException(cancellationToken);
                }

                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return new ListingDetailReadResult
                {
                    IsSuccess = false,
                    ErrorMessage = err.UserMessage,
                    SessionId = session.SessionId
                };
            }
        }

        public async Task<MyListingsReadResult> GetMyListingsAsync(
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            SessionContext session = _sessionManager.CurrentSession;
            if (session == null || !session.IsAuthenticated || session.Role != UserRole.User)
            {
                return new MyListingsReadResult
                {
                    IsSuccess = false,
                    SessionInvalidated = true,
                    ErrorMessage = "Oturumunuz sona ermiş. Lütfen tekrar giriş yapın."
                };
            }

            List<ListingPreviewModel> listings = null;
            try
            {
                UserRoleStatusSnapshot liveState = await _authService.ValidateCurrentSessionAsync(cancellationToken).ConfigureAwait(false);
                if (liveState == null || liveState.Status != UserStatus.Active || liveState.Role != UserRole.User || !_sessionManager.IsSessionActive(session))
                {
                    return new MyListingsReadResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Hesabınızın oturumu artık geçerli değil. Lütfen tekrar giriş yapın."
                    };
                }

                listings = await _listingRepository.GetOwnerListingsAsync(session.UserId, cancellationToken).ConfigureAwait(false);

                string partialWarning = null;
                if (listings.Count > 0)
                {
                    int[] ids = new int[listings.Count];
                    for (int i = 0; i < listings.Count; i++)
                    {
                        ids[i] = listings[i].Id;
                    }

                    try
                    {
                        Dictionary<int, ListingBinaryImage> covers = await _listingRepository
                            .GetOwnerCoverImagesByListingIdsAsync(session.UserId, ids, cancellationToken)
                            .ConfigureAwait(false);

                        if (covers.Count > 0)
                        {
                            Dictionary<int, Bitmap> decoded = await DecodeCoverBitmapsAsync(covers, cancellationToken).ConfigureAwait(false);
                            for (int i = 0; i < listings.Count; i++)
                            {
                                Bitmap bmp;
                                if (decoded.TryGetValue(listings[i].Id, out bmp))
                                {
                                    listings[i].CoverImage = bmp;
                                }
                            }
                        }
                    }
                    catch (OperationCanceledException)
                    {
                        DisposePreviewListImages(listings);
                        throw;
                    }
                    catch (Exception)
                    {
                        partialWarning = "Bazı ilan kapak görselleri yüklenemedi; varsayılan önizleme gösteriliyor.";
                    }
                }

                if (!_sessionManager.IsSessionActive(session))
                {
                    DisposePreviewListImages(listings);
                    return new MyListingsReadResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Oturumunuz sonlandırıldığı için veriler ekrana yansıtılmadı."
                    };
                }

                int activeCount = 0;
                int inactiveCount = 0;
                int soldCount = 0;
                for (int i = 0; i < listings.Count; i++)
                {
                    if (listings[i].Status == ListingStatus.Active) activeCount++;
                    else if (listings[i].Status == ListingStatus.Inactive) inactiveCount++;
                    else if (listings[i].Status == ListingStatus.Sold) soldCount++;
                }

                return new MyListingsReadResult
                {
                    IsSuccess = true,
                    Listings = listings,
                    TotalCount = listings.Count,
                    ActiveCount = activeCount,
                    InactiveCount = inactiveCount,
                    SoldCount = soldCount,
                    PartialWarning = partialWarning
                };
            }
            catch (OperationCanceledException)
            {
                DisposePreviewListImages(listings);
                throw;
            }
            catch (Exception ex)
            {
                DisposePreviewListImages(listings);
                if (cancellationToken.IsCancellationRequested)
                {
                    throw new OperationCanceledException(cancellationToken);
                }

                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return new MyListingsReadResult
                {
                    IsSuccess = false,
                    ErrorMessage = err.UserMessage
                };
            }
        }

        public async Task<ListingDetailReadResult> GetMyListingDetailAsync(
            int listingId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            SessionContext session = _sessionManager.CurrentSession;
            if (session == null || !session.IsAuthenticated || session.Role != UserRole.User)
            {
                return new ListingDetailReadResult
                {
                    IsSuccess = false,
                    SessionInvalidated = true,
                    ErrorMessage = "Oturumunuz sona ermiş. Lütfen tekrar giriş yapın."
                };
            }

            if (listingId <= 0)
            {
                return new ListingDetailReadResult
                {
                    IsSuccess = false,
                    NotFoundOrHidden = true,
                    ErrorMessage = "Geçersiz ilan numarası.",
                    SessionId = session.SessionId
                };
            }

            ListingDetailModel detail = null;
            try
            {
                UserRoleStatusSnapshot liveState = await _authService.ValidateCurrentSessionAsync(cancellationToken).ConfigureAwait(false);
                if (liveState == null || liveState.Status != UserStatus.Active || liveState.Role != UserRole.User || !_sessionManager.IsSessionActive(session))
                {
                    return new ListingDetailReadResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Hesabınızın oturumu artık geçerli değil. Lütfen tekrar giriş yapın."
                    };
                }

                detail = await _listingRepository.GetOwnerListingDetailByIdAsync(session.UserId, listingId, cancellationToken).ConfigureAwait(false);
                if (detail == null || detail.Preview == null)
                {
                    return new ListingDetailReadResult
                    {
                        IsSuccess = false,
                        NotFoundOrHidden = true,
                        ErrorMessage = "Seçilen ilan bulunamadı veya bu ilana erişim yetkiniz yok.",
                        SessionId = session.SessionId
                    };
                }

                detail.Preview.IsFavorite = await _favoriteRepository
                    .IsFavoriteAsync(session.UserId, listingId, cancellationToken)
                    .ConfigureAwait(false);

                string partialWarning = null;
                try
                {
                    List<ListingBinaryImage> galleryRows = await _listingRepository
                        .GetOwnerGalleryImagesByListingIdAsync(session.UserId, listingId, cancellationToken)
                        .ConfigureAwait(false);

                    detail.GalleryImages = await DecodeGalleryBitmapsAsync(galleryRows, cancellationToken).ConfigureAwait(false);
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

                if (!_sessionManager.IsSessionActive(session))
                {
                    DisposeDetailImages(detail);
                    return new ListingDetailReadResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Oturumunuz sonlandırıldığı için ilan detayı kapatıldı."
                    };
                }

                return new ListingDetailReadResult
                {
                    IsSuccess = true,
                    Detail = detail,
                    PartialWarning = partialWarning,
                    SessionId = session.SessionId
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
                if (cancellationToken.IsCancellationRequested)
                {
                    throw new OperationCanceledException(cancellationToken);
                }

                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return new ListingDetailReadResult
                {
                    IsSuccess = false,
                    ErrorMessage = err.UserMessage,
                    SessionId = session.SessionId
                };
            }
        }

        public async Task<ListingForEditReadResult> GetMyListingForEditAsync(
            int listingId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            SessionContext session = _sessionManager.CurrentSession;
            if (session == null || !session.IsAuthenticated || session.Role != UserRole.User)
            {
                return new ListingForEditReadResult
                {
                    IsSuccess = false,
                    SessionInvalidated = true,
                    ErrorMessage = "Oturumunuz sona ermiş. Lütfen tekrar giriş yapın."
                };
            }

            if (listingId <= 0)
            {
                return new ListingForEditReadResult
                {
                    IsSuccess = false,
                    NotFoundOrForbidden = true,
                    ErrorMessage = "Geçersiz ilan numarası."
                };
            }

            try
            {
                UserRoleStatusSnapshot liveState = await _authService.ValidateCurrentSessionAsync(cancellationToken).ConfigureAwait(false);
                if (liveState == null || liveState.Status != UserStatus.Active || liveState.Role != UserRole.User || !_sessionManager.IsSessionActive(session))
                {
                    return new ListingForEditReadResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Hesabınızın oturumu artık geçerli değil. Lütfen tekrar giriş yapın."
                    };
                }

                ListingDetailModel detail = await _listingRepository.GetOwnerListingDetailByIdAsync(session.UserId, listingId, cancellationToken).ConfigureAwait(false);
                if (detail == null || detail.Preview == null)
                {
                    return new ListingForEditReadResult
                    {
                        IsSuccess = false,
                        NotFoundOrForbidden = true,
                        ErrorMessage = "Düzenlenecek ilan bulunamadı veya bu ilanı düzenleme yetkiniz yok."
                    };
                }

                if (detail.Preview.Status == ListingStatus.Sold)
                {
                    return new ListingForEditReadResult
                    {
                        IsSuccess = false,
                        NotFoundOrForbidden = true,
                        ErrorMessage = "Satıldı durumundaki ilanlar düzenlenemez."
                    };
                }

                List<ListingBinaryImage> originalImages = await _listingRepository
                    .GetOwnerGalleryImagesByListingIdAsync(session.UserId, listingId, cancellationToken)
                    .ConfigureAwait(false);

                if (!_sessionManager.IsSessionActive(session))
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
                    Detail = detail,
                    OriginalImages = originalImages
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
                return new ListingForEditReadResult
                {
                    IsSuccess = false,
                    ErrorMessage = err.UserMessage
                };
            }
        }

        public async Task<ListingMutationResult> CreateListingAsync(
            ListingDraftModel draft,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            SessionContext session = _sessionManager.CurrentSession;
            if (session == null || !session.IsAuthenticated || session.Role != UserRole.User)
            {
                return new ListingMutationResult
                {
                    IsSuccess = false,
                    SessionInvalidated = true,
                    ErrorMessage = "Oturumunuz sona ermiş. Lütfen tekrar giriş yapın."
                };
            }

            if (draft == null)
            {
                return new ListingMutationResult
                {
                    IsSuccess = false,
                    ErrorMessage = "İlan taslak verisi boş olamaz."
                };
            }

            if (draft.ModelYear < short.MinValue || draft.ModelYear > short.MaxValue)
            {
                return new ListingMutationResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Model yılı geçerli aralıkta değil."
                };
            }

            byte[][] imgData;
            string[] imgNames;
            string[] imgMimes;
            short[] imgOrders;
            string photoError = ListingImageValidator.BuildParallelArraysFromDraft(
                draft.Photos,
                out imgData,
                out imgNames,
                out imgMimes,
                out imgOrders);
            if (photoError != null)
            {
                return new ListingMutationResult
                {
                    IsSuccess = false,
                    ErrorMessage = photoError
                };
            }

            CreateListingDbCommand cmd = new CreateListingDbCommand
            {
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
                ImageData = imgData,
                ImageFileNames = imgNames,
                ImageMimeTypes = imgMimes,
                ImageDisplayOrders = imgOrders
            };

            string cmdError = cmd.Validate();
            if (cmdError != null)
            {
                return new ListingMutationResult
                {
                    IsSuccess = false,
                    ErrorMessage = cmdError
                };
            }

            try
            {
                UserRoleStatusSnapshot liveState = await _authService.ValidateCurrentSessionAsync(cancellationToken).ConfigureAwait(false);
                if (liveState == null || liveState.Status != UserStatus.Active || liveState.Role != UserRole.User || !_sessionManager.IsSessionActive(session))
                {
                    return new ListingMutationResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Hesabınızın oturumu artık geçerli değil. Lütfen tekrar giriş yapın."
                    };
                }

                CreateListingDbResult created = await _listingRepository
                    .CreateListingAsync(session.UserId, cmd, cancellationToken)
                    .ConfigureAwait(false);

                return new ListingMutationResult
                {
                    IsSuccess = true,
                    CreatedListingId = created.ListingId,
                    CreatedVehicleId = created.VehicleId
                };
            }
            catch (OperationCanceledException)
            {
                return new ListingMutationResult
                {
                    IsSuccess = false,
                    IsCommitOutcomeUncertain = true,
                    ErrorMessage = "İşlem iptal edildi. Veri tabanında tamamlanmış olabileceğinden otomatik tekrar denenmedi; lütfen İlanlarım listesini yenileyerek kontrol edin."
                };
            }
            catch (Exception ex)
            {
                return TranslateMutationException(ex);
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

            SessionContext session = _sessionManager.CurrentSession;
            if (session == null || !session.IsAuthenticated || session.Role != UserRole.User)
            {
                return new ListingMutationResult
                {
                    IsSuccess = false,
                    SessionInvalidated = true,
                    ErrorMessage = "Oturumunuz sona ermiş. Lütfen tekrar giriş yapın."
                };
            }

            if (listingId <= 0 || draft == null)
            {
                return new ListingMutationResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Geçersiz ilan güncelleme isteği."
                };
            }

            if (draft.ModelYear < short.MinValue || draft.ModelYear > short.MaxValue)
            {
                return new ListingMutationResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Model yılı geçerli aralıkta değil."
                };
            }

            byte[][] imgData = null;
            string[] imgNames = null;
            string[] imgMimes = null;
            short[] imgOrders = null;

            if (replaceImages)
            {
                string photoError = ListingImageValidator.BuildParallelArraysFromDraft(
                    draft.Photos,
                    out imgData,
                    out imgNames,
                    out imgMimes,
                    out imgOrders);
                if (photoError != null)
                {
                    return new ListingMutationResult
                    {
                        IsSuccess = false,
                        ErrorMessage = photoError
                    };
                }
            }

            UpdateListingDbCommand cmd = new UpdateListingDbCommand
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

            string cmdError = cmd.Validate();
            if (cmdError != null)
            {
                return new ListingMutationResult
                {
                    IsSuccess = false,
                    ErrorMessage = cmdError
                };
            }

            try
            {
                UserRoleStatusSnapshot liveState = await _authService.ValidateCurrentSessionAsync(cancellationToken).ConfigureAwait(false);
                if (liveState == null || liveState.Status != UserStatus.Active || liveState.Role != UserRole.User || !_sessionManager.IsSessionActive(session))
                {
                    return new ListingMutationResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Hesabınızın oturumu artık geçerli değil. Lütfen tekrar giriş yapın."
                    };
                }

                DateTimeOffset updatedAt = await _listingRepository
                    .UpdateListingAsync(session.UserId, cmd, cancellationToken)
                    .ConfigureAwait(false);

                return new ListingMutationResult
                {
                    IsSuccess = true,
                    UpdatedAt = updatedAt
                };
            }
            catch (OperationCanceledException)
            {
                return new ListingMutationResult
                {
                    IsSuccess = false,
                    IsCommitOutcomeUncertain = true,
                    ErrorMessage = "Güncelleme işlemi iptal edildi. Sonuç belirsiz olduğundan otomatik tekrar denenmedi; lütfen İlanlarım listesini yenileyerek kontrol edin."
                };
            }
            catch (Exception ex)
            {
                return TranslateMutationException(ex);
            }
        }

        public async Task<ListingMutationResult> ChangeListingStatusAsync(
            int listingId,
            ListingStatus newStatus,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            SessionContext session = _sessionManager.CurrentSession;
            if (session == null || !session.IsAuthenticated || session.Role != UserRole.User)
            {
                return new ListingMutationResult
                {
                    IsSuccess = false,
                    SessionInvalidated = true,
                    ErrorMessage = "Oturumunuz sona ermiş. Lütfen tekrar giriş yapın."
                };
            }

            if (listingId <= 0)
            {
                return new ListingMutationResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Geçersiz ilan numarası."
                };
            }

            try
            {
                UserRoleStatusSnapshot liveState = await _authService.ValidateCurrentSessionAsync(cancellationToken).ConfigureAwait(false);
                if (liveState == null || liveState.Status != UserStatus.Active || liveState.Role != UserRole.User || !_sessionManager.IsSessionActive(session))
                {
                    return new ListingMutationResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Hesabınızın oturumu artık geçerli değil. Lütfen tekrar giriş yapın."
                    };
                }

                await _listingRepository
                    .ChangeListingStatusAsync(session.UserId, listingId, newStatus, cancellationToken)
                    .ConfigureAwait(false);

                return new ListingMutationResult { IsSuccess = true };
            }
            catch (OperationCanceledException)
            {
                return new ListingMutationResult
                {
                    IsSuccess = false,
                    IsCommitOutcomeUncertain = true,
                    ErrorMessage = "Durum değişikliği iptal edildi. Lütfen İlanlarım listesini yenileyerek güncel durumu kontrol edin."
                };
            }
            catch (Exception ex)
            {
                return TranslateMutationException(ex);
            }
        }

        public async Task<ListingMutationResult> DeleteListingAsync(
            int listingId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            SessionContext session = _sessionManager.CurrentSession;
            if (session == null || !session.IsAuthenticated || session.Role != UserRole.User)
            {
                return new ListingMutationResult
                {
                    IsSuccess = false,
                    SessionInvalidated = true,
                    ErrorMessage = "Oturumunuz sona ermiş. Lütfen tekrar giriş yapın."
                };
            }

            if (listingId <= 0)
            {
                return new ListingMutationResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Geçersiz ilan numarası."
                };
            }

            try
            {
                UserRoleStatusSnapshot liveState = await _authService.ValidateCurrentSessionAsync(cancellationToken).ConfigureAwait(false);
                if (liveState == null || liveState.Status != UserStatus.Active || liveState.Role != UserRole.User || !_sessionManager.IsSessionActive(session))
                {
                    return new ListingMutationResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Hesabınızın oturumu artık geçerli değil. Lütfen tekrar giriş yapın."
                    };
                }

                await _listingRepository
                    .DeleteListingAsync(session.UserId, listingId, cancellationToken)
                    .ConfigureAwait(false);

                return new ListingMutationResult { IsSuccess = true };
            }
            catch (OperationCanceledException)
            {
                return new ListingMutationResult
                {
                    IsSuccess = false,
                    IsCommitOutcomeUncertain = true,
                    ErrorMessage = "Silme işlemi iptal edildi. Lütfen İlanlarım listesini yenileyerek güncel durumu kontrol edin."
                };
            }
            catch (Exception ex)
            {
                return TranslateMutationException(ex);
            }
        }

        private static ListingMutationResult TranslateMutationException(Exception ex)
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
                    ? err.UserMessage + " İşlem sunucuda tamamlanmış olabileceğinden lütfen İlanlarım listesini yenileyerek kontrol edin."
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

        private static void DisposePreviewListImages(List<ListingPreviewModel> listings)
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
