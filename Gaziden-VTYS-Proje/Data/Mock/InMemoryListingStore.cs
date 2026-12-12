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
        private int _nextId;
        private bool _disposed;

        public int CurrentUserId { get; private set; }

        public event EventHandler<ListingPreviewModel> ListingAdded;
        public event EventHandler<int> ListingUpdated;
        public event EventHandler<int> ListingStatusChanged;
        public event EventHandler<int> ListingDeleted;
        public event EventHandler ListingsChanged;

        public InMemoryListingStore()
            : this(MockListingDataProvider.PreviewUserId)
        {
        }

        public InMemoryListingStore(int currentUserId)
        {
            CurrentUserId = currentUserId;

            List<ListingPreviewModel> initialListings = MockListingDataProvider.GetSampleListings();
            int fallbackOwnerId = 10;
            foreach (ListingPreviewModel preview in initialListings)
            {
                if (preview.OwnerId == 0)
                {
                    preview.OwnerId = fallbackOwnerId++;
                }

                preview.Status = ListingStatus.Active;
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
                _previews.Add(ownerExtra);

                ListingDetailModel detail = MockListingDataProvider.GetDetailById(ownerExtra.Id, ownerExtra);
                if (detail != null)
                {
                    _details[ownerExtra.Id] = detail;
                }
            }

            _nextId = _previews.Count > 0 ? _previews.Max(x => x.Id) + 1 : 1001;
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

        public bool UpdateListing(int listingId, int actorUserId, ListingDraftModel draft, out string errorMessage)
        {
            errorMessage = null;

            if (draft == null)
            {
                errorMessage = "Güncellenecek ilan verisi geçersiz.";
                return false;
            }

            if (!CanEdit(listingId, actorUserId, out errorMessage))
            {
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

            // Mevcut nesne referanslarını yerinde güncelle (Id, OwnerId, ListingDate, Status, IsFavorite korunur)
            ListingPreviewModel preview = detail.Preview;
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
