using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using Gaziden_VTYS_Proje.Models;

namespace Gaziden_VTYS_Proje.Data.Mock
{
    /// <summary>
    /// Mevcut önizleme oturumu boyunca ilan koleksiyonunu, sahipliği ve durum geçişlerini ortak bellek üzerinden yönetir.
    /// </summary>
    public class InMemoryListingStore : IDisposable
    {
        private readonly List<ListingPreviewModel> _previews = new List<ListingPreviewModel>();
        private readonly Dictionary<int, ListingDetailModel> _details = new Dictionary<int, ListingDetailModel>();
        private readonly Dictionary<int, List<Image>> _ownedImagesByListing = new Dictionary<int, List<Image>>();
        private readonly InMemoryVehicleCatalogStore _catalogStore;
        private int _nextId;
        private bool _disposed;

        public int CurrentUserId { get; private set; }

        public InMemoryVehicleCatalogStore CatalogStore
        {
            get { return _catalogStore; }
        }

        public event EventHandler<ListingPreviewModel> ListingAdded;
        public event EventHandler<int> ListingUpdated;
        public event EventHandler<int> ListingStatusChanged;
        public event EventHandler<int> ListingDeleted;
        public event EventHandler ListingsChanged;

        public InMemoryListingStore()
            : this(MockListingDataProvider.PreviewUserId, null)
        {
        }

        public InMemoryListingStore(int currentUserId)
            : this(currentUserId, null)
        {
        }

        public InMemoryListingStore(int currentUserId, InMemoryVehicleCatalogStore catalogStore)
        {
            CurrentUserId = currentUserId;
            _catalogStore = catalogStore ?? new InMemoryVehicleCatalogStore();

            List<ListingPreviewModel> initialListings = MockListingDataProvider.GetSampleListings();
            int fallbackOwnerId = 10;
            foreach (ListingPreviewModel preview in initialListings)
            {
                if (preview.OwnerId == 0)
                {
                    preview.OwnerId = fallbackOwnerId++;
                }

                preview.Status = ListingStatus.Active;
                LinkListingToCatalog(preview);
                _previews.Add(preview);

                ListingDetailModel detail = MockListingDataProvider.GetDetailById(preview.Id, preview);
                if (detail != null)
                {
                    _details[preview.Id] = detail;
                }
            }

            // Mevcut önizleme kullanıcısı için Pasif ve Satıldı yönetim örnekleri
            foreach (ListingPreviewModel ownerExtra in MockListingDataProvider.GetSampleOwnerManagementListings())
            {
                ownerExtra.OwnerId = CurrentUserId;
                LinkListingToCatalog(ownerExtra);
                _previews.Add(ownerExtra);

                ListingDetailModel detail = MockListingDataProvider.GetDetailById(ownerExtra.Id, ownerExtra);
                if (detail != null)
                {
                    _details[ownerExtra.Id] = detail;
                }
            }

            _nextId = _previews.Count > 0 ? _previews.Max(x => x.Id) + 1 : 1001;
            _catalogStore.CatalogChanged += CatalogStore_CatalogChanged;
        }

        private void LinkListingToCatalog(ListingPreviewModel preview)
        {
            if (preview == null || _catalogStore == null)
            {
                return;
            }

            VehicleModelEntry model = preview.VehicleModelId > 0
                ? _catalogStore.GetModelById(preview.VehicleModelId)
                : _catalogStore.FindModelByBrandAndName(preview.Brand, preview.Model);

            if (model != null)
            {
                VehicleBrandModel brand = _catalogStore.GetBrandById(model.BrandId);
                preview.VehicleModelId = model.Id;
                preview.BrandId = model.BrandId;
                if (brand != null)
                {
                    preview.Brand = brand.Name;
                }
                preview.Model = model.Name;
            }
        }

        private void CatalogStore_CatalogChanged(object sender, EventArgs e)
        {
            bool anyUpdated = false;
            foreach (ListingPreviewModel preview in _previews)
            {
                if (preview.VehicleModelId <= 0)
                {
                    continue;
                }

                VehicleModelEntry model = _catalogStore.GetModelById(preview.VehicleModelId);
                if (model == null)
                {
                    continue;
                }

                VehicleBrandModel brand = _catalogStore.GetBrandById(model.BrandId);
                string resolvedBrand = brand != null ? brand.Name : preview.Brand;
                string resolvedModel = model.Name;

                if (preview.BrandId != model.BrandId ||
                    !string.Equals(preview.Brand, resolvedBrand, StringComparison.Ordinal) ||
                    !string.Equals(preview.Model, resolvedModel, StringComparison.Ordinal))
                {
                    preview.BrandId = model.BrandId;
                    preview.Brand = resolvedBrand;
                    preview.Model = resolvedModel;
                    anyUpdated = true;
                }
            }

            if (anyUpdated)
            {
                RaiseListingsChanged();
            }
        }

        public int CountListingsByModelId(int modelId)
        {
            return _previews.Count(x => x.VehicleModelId == modelId);
        }

        public int CountListingsByBrandId(int brandId, InMemoryVehicleCatalogStore catalogStore)
        {
            if (catalogStore == null)
            {
                return _previews.Count(x => x.BrandId == brandId);
            }

            HashSet<int> modelIds = new HashSet<int>(catalogStore.GetModelsByBrandId(brandId).Select(m => m.Id));
            return _previews.Count(x => x.BrandId == brandId || modelIds.Contains(x.VehicleModelId));
        }

        public IReadOnlyList<ListingPreviewModel> GetAll()
        {
            return _previews.AsReadOnly();
        }

        public IReadOnlyList<ListingPreviewModel> GetAllPreviews()
        {
            return GetAll();
        }

        public IReadOnlyList<ListingPreviewModel> GetActiveListings()
        {
            return _previews.Where(x => x.Status == ListingStatus.Active).ToList().AsReadOnly();
        }

        /// <summary>
        /// Merkezi ilan görünürlük kuralı: ilan mevcut, durumu Active, satıcı hesabı Active ve yönetici kısıtlaması yoksa true döner.
        /// </summary>
        public bool IsListingVisible(ListingPreviewModel listing, InMemoryUserStore userStore)
        {
            if (listing == null)
            {
                return false;
            }

            if (listing.Status != ListingStatus.Active)
            {
                return false;
            }

            if (listing.IsRestricted)
            {
                return false;
            }

            if (userStore != null && !userStore.IsUserActive(listing.OwnerId))
            {
                return false;
            }

            return true;
        }

        public IReadOnlyList<ListingPreviewModel> GetVisibleListings(InMemoryUserStore userStore)
        {
            return _previews.Where(x => IsListingVisible(x, userStore)).ToList().AsReadOnly();
        }

        public static bool EnsureActiveAdminSession(SessionContext actingSession, InMemoryUserStore userStore, out string errorMessage)
        {
            if (actingSession == null || !actingSession.IsAdmin)
            {
                errorMessage = "Bu işlem yalnızca yönetici (Admin) yetkisine sahip oturumlar tarafından gerçekleştirilebilir.";
                return false;
            }

            if (userStore != null)
            {
                UserPreviewModel adminUser = userStore.GetById(actingSession.UserId);
                if (adminUser == null || adminUser.Role != UserRole.Admin)
                {
                    errorMessage = "Geçerli bir yönetici hesabı bulunamadı.";
                    return false;
                }

                if (adminUser.Status != UserStatus.Active)
                {
                    errorMessage = "Pasif durumdaki yönetici hesabı ile yönetim işlemi yapılamaz.";
                    return false;
                }
            }

            errorMessage = null;
            return true;
        }

        public IReadOnlyList<ListingPreviewModel> GetAllForAdmin(SessionContext actingSession, InMemoryUserStore userStore, out string errorMessage)
        {
            if (!EnsureActiveAdminSession(actingSession, userStore, out errorMessage))
            {
                return new List<ListingPreviewModel>().AsReadOnly();
            }

            return _previews.AsReadOnly();
        }

        public IReadOnlyList<ListingPreviewModel> GetByOwnerId(int ownerId)
        {
            return _previews.Where(x => x.OwnerId == ownerId).ToList().AsReadOnly();
        }

        public ListingPreviewModel GetById(int listingId)
        {
            return _previews.FirstOrDefault(x => x.Id == listingId);
        }

        public ListingPreviewModel GetPreviewById(int listingId)
        {
            return GetById(listingId);
        }

        public ListingDetailModel GetDetailById(int listingId)
        {
            ListingDetailModel detail;
            if (_details.TryGetValue(listingId, out detail))
            {
                return detail;
            }

            return null;
        }

        public ListingDetailModel AddFromDraft(ListingDraftModel draft, string previewSellerName, string previewSellerPhone)
        {
            if (draft == null)
            {
                throw new ArgumentNullException("draft");
            }

            VehicleModelEntry resolvedModel = draft.VehicleModelId > 0
                ? _catalogStore.GetModelById(draft.VehicleModelId)
                : _catalogStore.FindModelByBrandAndName(draft.Brand, draft.Model);

            if (resolvedModel == null)
            {
                throw new InvalidOperationException("Seçilen taşıt modeli merkezi katalogda bulunamadı.");
            }

            if (draft.BrandId > 0 && resolvedModel.BrandId != draft.BrandId)
            {
                throw new InvalidOperationException("Seçilen model ile marka birbiriyle uyuşmuyor.");
            }

            if (!_catalogStore.IsModelAvailable(resolvedModel.Id))
            {
                throw new InvalidOperationException("Pasif durumdaki marka veya model ile yeni ilan oluşturulamaz.");
            }

            VehicleBrandModel resolvedBrand = _catalogStore.GetBrandById(resolvedModel.BrandId);
            draft.BrandId = resolvedModel.BrandId;
            draft.VehicleModelId = resolvedModel.Id;
            draft.Brand = resolvedBrand != null ? resolvedBrand.Name : draft.Brand;
            draft.Model = resolvedModel.Name;

            int assignedId = _nextId++;
            ListingDraftPhotoItem coverItem = draft.GetCoverPhoto();

            List<Image> ownedForThisListing = new List<Image>();
            List<ListingGalleryImageModel> gallery = new List<ListingGalleryImageModel>();

            if (coverItem != null && coverItem.DisplayImage != null)
            {
                ownedForThisListing.Add(coverItem.DisplayImage);
                gallery.Add(new ListingGalleryImageModel
                {
                    PerspectiveKey = "local",
                    Caption = string.IsNullOrWhiteSpace(coverItem.FileName) ? "Kapak Fotoğrafı" : coverItem.FileName,
                    LocalImage = coverItem.DisplayImage
                });
            }

            foreach (ListingDraftPhotoItem photo in draft.Photos)
            {
                if (photo == coverItem)
                {
                    continue;
                }

                if (photo.DisplayImage != null)
                {
                    ownedForThisListing.Add(photo.DisplayImage);
                    gallery.Add(new ListingGalleryImageModel
                    {
                        PerspectiveKey = "local",
                        Caption = string.IsNullOrWhiteSpace(photo.FileName) ? "Araç Fotoğrafı" : photo.FileName,
                        LocalImage = photo.DisplayImage
                    });
                }
            }

            foreach (ListingDraftPhotoItem photo in draft.Photos)
            {
                photo.DisplayImage = null;
                photo.DisposeThumbnailOnly();
            }

            if (ownedForThisListing.Count > 0)
            {
                _ownedImagesByListing[assignedId] = ownedForThisListing;
            }

            ListingPreviewModel preview = new ListingPreviewModel
            {
                Id = assignedId,
                BrandId = draft.BrandId,
                VehicleModelId = draft.VehicleModelId,
                Title = (draft.Title ?? string.Empty).Trim(),
                Brand = draft.Brand,
                Model = draft.Model,
                ModelYear = draft.ModelYear,
                Mileage = draft.Mileage,
                Price = draft.Price,
                FuelType = draft.FuelType,
                Transmission = draft.Transmission,
                City = draft.City,
                ListingDate = DateTime.Today,
                IsFavorite = false,
                OwnerId = CurrentUserId,
                Status = ListingStatus.Active,
                CoverImage = gallery.Count > 0 ? gallery[0].LocalImage : null
            };

            ListingDetailModel detail = new ListingDetailModel
            {
                Preview = preview,
                TrimLevel = string.IsNullOrWhiteSpace(draft.TrimLevel) ? null : draft.TrimLevel.Trim(),
                District = draft.District,
                BodyType = draft.BodyType,
                Color = draft.Color,
                VehicleCondition = draft.VehicleCondition,
                EngineDisplacementCc = string.Equals(draft.FuelType, "Elektrik", StringComparison.OrdinalIgnoreCase)
                    ? null
                    : draft.EngineDisplacementCc,
                EnginePowerHp = draft.EnginePowerHp,
                DriveType = draft.DriveType,
                HasHeavyDamageRecord = draft.HasHeavyDamageRecord,
                IsExchangeAvailable = draft.IsExchangeAvailable,
                HasWarranty = draft.HasWarranty,
                Description = (draft.Description ?? string.Empty).Trim(),
                SellerName = string.IsNullOrWhiteSpace(previewSellerName) ? "Misafir Kullanıcı (Önizleme)" : previewSellerName,
                SellerType = "Bireysel Satıcı",
                SellerPhone = string.IsNullOrWhiteSpace(previewSellerPhone) ? "0500 000 99 00" : previewSellerPhone,
                SellerMembershipDate = DateTime.Today,
                GalleryImages = gallery
            };

            _previews.Insert(0, preview);
            _details[assignedId] = detail;

            EventHandler<ListingPreviewModel> addedHandler = ListingAdded;
            if (addedHandler != null)
            {
                addedHandler(this, preview);
            }

            RaiseListingsChanged();
            return detail;
        }

        public bool CanEdit(int listingId, int actorUserId, out string errorMessage)
        {
            errorMessage = null;

            ListingPreviewModel listing = GetById(listingId);
            if (listing == null)
            {
                errorMessage = "Düzenlenecek ilan bulunamadı.";
                return false;
            }

            if (listing.OwnerId != actorUserId)
            {
                errorMessage = "Bu ilanı düzenleme yetkiniz bulunmamaktadır.";
                return false;
            }

            if (listing.Status == ListingStatus.Sold)
            {
                errorMessage = "Satıldı durumundaki ilanlar düzenlenemez.";
                return false;
            }

            return true;
        }

        public bool CanEditByAdmin(int listingId, SessionContext actingSession, InMemoryUserStore userStore, out string errorMessage)
        {
            if (!EnsureActiveAdminSession(actingSession, userStore, out errorMessage))
            {
                return false;
            }

            ListingPreviewModel listing = GetById(listingId);
            if (listing == null)
            {
                errorMessage = "Düzenlenecek ilan bulunamadı.";
                return false;
            }

            if (listing.Status == ListingStatus.Sold)
            {
                errorMessage = "Satıldı durumundaki ilanlar düzenlenemez.";
                return false;
            }

            return true;
        }

        public bool UpdateListing(int listingId, int actorUserId, ListingDraftModel draft, out string errorMessage)
        {
            if (!CanEdit(listingId, actorUserId, out errorMessage))
            {
                return false;
            }

            return UpdateListingCore(listingId, draft, out errorMessage);
        }

        public bool UpdateListingByAdmin(int listingId, SessionContext actingSession, InMemoryUserStore userStore, ListingDraftModel draft, out string errorMessage)
        {
            if (!CanEditByAdmin(listingId, actingSession, userStore, out errorMessage))
            {
                return false;
            }

            return UpdateListingCore(listingId, draft, out errorMessage);
        }

        private bool UpdateListingCore(int listingId, ListingDraftModel draft, out string errorMessage)
        {
            errorMessage = null;

            if (draft == null)
            {
                errorMessage = "Güncellenecek ilan verisi geçersiz.";
                return false;
            }

            ListingDetailModel detail = GetDetailById(listingId);
            if (detail == null || detail.Preview == null)
            {
                errorMessage = "Düzenlenecek ilan detayları bulunamadı.";
                return false;
            }

            // Kısmi güncelleme oluşmaması için tüm temel alanları mutasyon öncesi doğrula
            if (string.IsNullOrWhiteSpace(draft.Brand) ||
                string.IsNullOrWhiteSpace(draft.Model) ||
                string.IsNullOrWhiteSpace(draft.Title) ||
                string.IsNullOrWhiteSpace(draft.Description) ||
                draft.Price <= 0 ||
                string.IsNullOrWhiteSpace(draft.City) ||
                string.IsNullOrWhiteSpace(draft.District) ||
                string.IsNullOrWhiteSpace(draft.FuelType) ||
                string.IsNullOrWhiteSpace(draft.Transmission) ||
                draft.Photos == null ||
                draft.Photos.Count == 0)
            {
                errorMessage = "İlan bilgileri eksik veya geçersiz. Güncelleme gerçekleştirilmedi.";
                return false;
            }

            // Yeni galeri listesini ve sahiplik kümesini hazırla (kapak fotoğrafı ilk sırada)
            ListingDraftPhotoItem coverItem = draft.GetCoverPhoto();
            List<ListingDraftPhotoItem> orderedDraftPhotos = new List<ListingDraftPhotoItem>();
            if (coverItem != null)
            {
                orderedDraftPhotos.Add(coverItem);
            }
            foreach (ListingDraftPhotoItem photo in draft.Photos)
            {
                if (photo != coverItem)
                {
                    orderedDraftPhotos.Add(photo);
                }
            }

            List<ListingGalleryImageModel> updatedGallery = new List<ListingGalleryImageModel>();
            List<Image> newOwnedImages = new List<Image>();

            foreach (ListingDraftPhotoItem photo in orderedDraftPhotos)
            {
                Image effectiveImage = photo.EffectiveImage;
                if (effectiveImage != null)
                {
                    newOwnedImages.Add(effectiveImage);
                }

                updatedGallery.Add(new ListingGalleryImageModel
                {
                    PerspectiveKey = string.IsNullOrWhiteSpace(photo.PerspectiveKey) ? "local" : photo.PerspectiveKey,
                    Caption = string.IsNullOrWhiteSpace(photo.FileName) ? "Araç Fotoğrafı" : photo.FileName,
                    LocalImage = effectiveImage
                });
            }

            // Taslaktaki yeni yüklenen görsellerin sahipliğini devral
            foreach (ListingDraftPhotoItem photo in draft.Photos)
            {
                photo.DisplayImage = null;
                photo.DisposeThumbnailOnly();
            }

            // Artık kullanılmayan eski yüklenmiş görselleri belirle
            List<Image> imagesToDispose = new List<Image>();
            List<Image> previousOwned;
            if (_ownedImagesByListing.TryGetValue(listingId, out previousOwned))
            {
                foreach (Image oldImg in previousOwned)
                {
                    if (oldImg != null && !newOwnedImages.Contains(oldImg))
                    {
                        imagesToDispose.Add(oldImg);
                    }
                }
            }

            // Merkezi katalog doğrulaması (mevcut pasif kaydı korumaya izin verir, yeni seçimde kullanılabilirlik arar)
            ListingPreviewModel existingPreview = detail.Preview;
            VehicleModelEntry resolvedModel = draft.VehicleModelId > 0
                ? _catalogStore.GetModelById(draft.VehicleModelId)
                : _catalogStore.FindModelByBrandAndName(draft.Brand, draft.Model);

            if (resolvedModel == null)
            {
                errorMessage = "Seçilen taşıt modeli merkezi katalogda bulunamadı.";
                return false;
            }

            if (draft.BrandId > 0 && resolvedModel.BrandId != draft.BrandId)
            {
                errorMessage = "Seçilen model ile marka birbiriyle uyuşmuyor.";
                return false;
            }

            bool isKeepingSameCatalogModel = existingPreview.VehicleModelId == resolvedModel.Id;
            if (!isKeepingSameCatalogModel && !_catalogStore.IsModelAvailable(resolvedModel.Id))
            {
                errorMessage = "Yeni seçim olarak pasif durumdaki marka veya model kullanılamaz.";
                return false;
            }

            VehicleBrandModel resolvedBrand = _catalogStore.GetBrandById(resolvedModel.BrandId);
            draft.BrandId = resolvedModel.BrandId;
            draft.VehicleModelId = resolvedModel.Id;
            draft.Brand = resolvedBrand != null ? resolvedBrand.Name : draft.Brand;
            draft.Model = resolvedModel.Name;

            // Mevcut nesne referanslarını yerinde güncelle (Id, OwnerId, ListingDate, Status, IsFavorite korunur)
            ListingPreviewModel preview = detail.Preview;
            preview.BrandId = draft.BrandId;
            preview.VehicleModelId = draft.VehicleModelId;
            preview.Title = draft.Title.Trim();
            preview.Brand = draft.Brand;
            preview.Model = draft.Model;
            preview.ModelYear = draft.ModelYear;
            preview.Mileage = draft.Mileage;
            preview.Price = draft.Price;
            preview.FuelType = draft.FuelType;
            preview.Transmission = draft.Transmission;
            preview.City = draft.City;
            preview.CoverImage = updatedGallery.Count > 0 ? updatedGallery[0].LocalImage : null;
            preview.UpdatedAt = DateTime.Now;

            detail.TrimLevel = string.IsNullOrWhiteSpace(draft.TrimLevel) ? null : draft.TrimLevel.Trim();
            detail.District = draft.District;
            detail.BodyType = draft.BodyType;
            detail.Color = draft.Color;
            detail.VehicleCondition = draft.VehicleCondition;
            detail.EngineDisplacementCc = string.Equals(draft.FuelType, "Elektrik", StringComparison.OrdinalIgnoreCase)
                ? null
                : draft.EngineDisplacementCc;
            detail.EnginePowerHp = draft.EnginePowerHp;
            detail.DriveType = draft.DriveType;
            detail.HasHeavyDamageRecord = draft.HasHeavyDamageRecord;
            detail.IsExchangeAvailable = draft.IsExchangeAvailable;
            detail.HasWarranty = draft.HasWarranty;
            detail.Description = draft.Description.Trim();
            detail.GalleryImages = updatedGallery;

            if (newOwnedImages.Count > 0)
            {
                _ownedImagesByListing[listingId] = newOwnedImages;
            }
            else
            {
                _ownedImagesByListing.Remove(listingId);
            }

            foreach (Image unusedImg in imagesToDispose)
            {
                unusedImg.Dispose();
            }

            EventHandler<int> updatedHandler = ListingUpdated;
            if (updatedHandler != null)
            {
                updatedHandler(this, listingId);
            }

            RaiseListingsChanged();
            return true;
        }

        public bool ChangeStatus(int listingId, int actorUserId, ListingStatus newStatus, out string errorMessage)
        {
            errorMessage = null;

            ListingPreviewModel listing = GetById(listingId);
            if (listing == null)
            {
                errorMessage = "İlan bulunamadı.";
                return false;
            }

            if (listing.OwnerId != actorUserId)
            {
                errorMessage = "Bu ilanın durumunu değiştirme yetkiniz bulunmamaktadır.";
                return false;
            }

            if (listing.Status == newStatus)
            {
                errorMessage = "İlan zaten seçilen durumda.";
                return false;
            }

            if (listing.Status == ListingStatus.Sold)
            {
                errorMessage = "Satıldı olarak işaretlenen bir ilanın durumu değiştirilemez.";
                return false;
            }

            if (listing.IsRestricted && newStatus == ListingStatus.Active)
            {
                errorMessage = "Bu ilan yönetici tarafından yayından kaldırılmıştır. Yönetici kısıtlaması kaldırılmadan ilan yeniden yayımlanamaz.";
                return false;
            }

            bool isAllowedTransition =
                (listing.Status == ListingStatus.Active && (newStatus == ListingStatus.Inactive || newStatus == ListingStatus.Sold)) ||
                (listing.Status == ListingStatus.Inactive && (newStatus == ListingStatus.Active || newStatus == ListingStatus.Sold));

            if (!isAllowedTransition)
            {
                errorMessage = "Geçersiz ilan durum geçişi.";
                return false;
            }

            listing.Status = newStatus;

            EventHandler<int> statusHandler = ListingStatusChanged;
            if (statusHandler != null)
            {
                statusHandler(this, listingId);
            }

            RaiseListingsChanged();
            return true;
        }

        public bool RestrictListing(
            int listingId,
            SessionContext actingSession,
            InMemoryUserStore userStore,
            string reason,
            string note,
            out string errorMessage)
        {
            if (!EnsureActiveAdminSession(actingSession, userStore, out errorMessage))
            {
                return false;
            }

            ListingPreviewModel listing = GetById(listingId);
            if (listing == null)
            {
                errorMessage = "İlan bulunamadı.";
                return false;
            }

            if (listing.Status == ListingStatus.Sold)
            {
                errorMessage = "Satıldı durumundaki ilanlara yayından kaldırma kısıtlaması uygulanamaz.";
                return false;
            }

            if (listing.IsRestricted)
            {
                errorMessage = "Bu ilan zaten yönetici kısıtlamasına sahip.";
                return false;
            }

            string cleanReason = (reason ?? string.Empty).Trim();
            string cleanNote = (note ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(cleanReason))
            {
                errorMessage = "Lütfen bir moderasyon nedeni seçin.";
                return false;
            }

            if (string.Equals(cleanReason, "Diğer", StringComparison.OrdinalIgnoreCase) && string.IsNullOrEmpty(cleanNote))
            {
                errorMessage = "'Diğer' nedeni seçildiğinde açıklama girilmesi zorunludur.";
                return false;
            }

            if (cleanNote.Length > 500)
            {
                errorMessage = "Moderasyon açıklaması en fazla 500 karakter olabilir.";
                return false;
            }

            listing.ModerationStatus = ListingModerationStatus.Restricted;
            listing.ModerationReason = cleanReason;
            listing.ModerationNote = string.IsNullOrEmpty(cleanNote) ? null : cleanNote;
            listing.ModeratedAt = DateTime.Now;
            listing.ModeratedByUserId = actingSession.UserId;

            EventHandler<int> statusHandler = ListingStatusChanged;
            if (statusHandler != null)
            {
                statusHandler(this, listingId);
            }

            RaiseListingsChanged();
            return true;
        }

        public bool RemoveRestriction(
            int listingId,
            SessionContext actingSession,
            InMemoryUserStore userStore,
            out string errorMessage)
        {
            if (!EnsureActiveAdminSession(actingSession, userStore, out errorMessage))
            {
                return false;
            }

            ListingPreviewModel listing = GetById(listingId);
            if (listing == null)
            {
                errorMessage = "İlan bulunamadı.";
                return false;
            }

            if (!listing.IsRestricted)
            {
                errorMessage = "Bu ilanda aktif bir yönetici kısıtlaması bulunmamaktadır.";
                return false;
            }

            listing.ModerationStatus = ListingModerationStatus.Unrestricted;
            listing.ModerationReason = null;
            listing.ModerationNote = null;
            listing.ModeratedAt = null;
            listing.ModeratedByUserId = null;

            EventHandler<int> statusHandler = ListingStatusChanged;
            if (statusHandler != null)
            {
                statusHandler(this, listingId);
            }

            RaiseListingsChanged();
            return true;
        }

        public bool Delete(int listingId, int actorUserId, out string errorMessage)
        {
            errorMessage = null;

            ListingPreviewModel listing = GetById(listingId);
            if (listing == null)
            {
                errorMessage = "Silinecek ilan bulunamadı.";
                return false;
            }

            if (listing.OwnerId != actorUserId)
            {
                errorMessage = "Bu ilanı silme yetkiniz bulunmamaktadır.";
                return false;
            }

            return DeleteCore(listing);
        }

        public bool DeleteByAdmin(int listingId, SessionContext actingSession, InMemoryUserStore userStore, out string errorMessage)
        {
            if (!EnsureActiveAdminSession(actingSession, userStore, out errorMessage))
            {
                return false;
            }

            ListingPreviewModel listing = GetById(listingId);
            if (listing == null)
            {
                errorMessage = "Silinecek ilan bulunamadı.";
                return false;
            }

            return DeleteCore(listing);
        }

        private bool DeleteCore(ListingPreviewModel listing)
        {
            int listingId = listing.Id;
            listing.IsFavorite = false;
            listing.CoverImage = null;

            _previews.Remove(listing);
            _details.Remove(listingId);

            List<Image> ownedImages;
            if (_ownedImagesByListing.TryGetValue(listingId, out ownedImages))
            {
                foreach (Image img in ownedImages)
                {
                    if (img != null)
                    {
                        img.Dispose();
                    }
                }
                _ownedImagesByListing.Remove(listingId);
            }

            EventHandler<int> deletedHandler = ListingDeleted;
            if (deletedHandler != null)
            {
                deletedHandler(this, listingId);
            }

            RaiseListingsChanged();
            return true;
        }

        private void RaiseListingsChanged()
        {
            EventHandler handler = ListingsChanged;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            if (_catalogStore != null)
            {
                _catalogStore.CatalogChanged -= CatalogStore_CatalogChanged;
            }
            foreach (List<Image> list in _ownedImagesByListing.Values)
            {
                foreach (Image img in list)
                {
                    if (img != null)
                    {
                        img.Dispose();
                    }
                }
            }

            _ownedImagesByListing.Clear();
            _previews.Clear();
            _details.Clear();
        }
    }
}
