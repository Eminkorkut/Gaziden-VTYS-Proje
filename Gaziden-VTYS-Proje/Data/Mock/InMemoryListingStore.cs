using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using Gaziden_VTYS_Proje.Models;

namespace Gaziden_VTYS_Proje.Data.Mock
{
    /// <summary>
    /// Mevcut önizleme oturumu boyunca ilan koleksiyonunu ortak bellek üzerinden yöneten geçici veri deposudur.
    /// </summary>
    public class InMemoryListingStore : IDisposable
    {
        private readonly List<ListingPreviewModel> _previews = new List<ListingPreviewModel>();
        private readonly Dictionary<int, ListingDetailModel> _details = new Dictionary<int, ListingDetailModel>();
        private readonly List<Image> _ownedImages = new List<Image>();
        private int _nextId;
        private bool _disposed;

        public event EventHandler<ListingPreviewModel> ListingAdded;

        public InMemoryListingStore()
        {
            List<ListingPreviewModel> initialListings = MockListingDataProvider.GetSampleListings();
            foreach (ListingPreviewModel preview in initialListings)
            {
                _previews.Add(preview);
                ListingDetailModel detail = MockListingDataProvider.GetDetailById(preview.Id, preview);
                if (detail != null)
                {
                    _details[preview.Id] = detail;
                }
            }

            _nextId = _previews.Count > 0 ? _previews.Max(x => x.Id) + 1 : 1001;
        }

        public IReadOnlyList<ListingPreviewModel> GetAllPreviews()
        {
            return _previews.AsReadOnly();
        }

        public ListingPreviewModel GetPreviewById(int listingId)
        {
            return _previews.FirstOrDefault(x => x.Id == listingId);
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

            // Kapak fotoğrafını başa alarak galeri görsellerini aktar
            List<ListingGalleryImageModel> gallery = new List<ListingGalleryImageModel>();
            if (coverItem != null && coverItem.DisplayImage != null)
            {
                _ownedImages.Add(coverItem.DisplayImage);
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
                    _ownedImages.Add(photo.DisplayImage);
                    gallery.Add(new ListingGalleryImageModel
                    {
                        PerspectiveKey = "local",
                        Caption = string.IsNullOrWhiteSpace(photo.FileName) ? "Araç Fotoğrafı" : photo.FileName,
                        LocalImage = photo.DisplayImage
                    });
                }
            }

            // Taslak fotoğraf öğelerinden DisplayImage sahipliğini devral (yalnızca thumbnail serbest bırakılır)
            foreach (ListingDraftPhotoItem photo in draft.Photos)
            {
                photo.DisplayImage = null;
                photo.DisposeThumbnailOnly();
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

            EventHandler<ListingPreviewModel> handler = ListingAdded;
            if (handler != null)
            {
                handler(this, preview);
            }

            return detail;
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            foreach (Image img in _ownedImages)
            {
                if (img != null)
                {
                    img.Dispose();
                }
            }

            _ownedImages.Clear();
            _previews.Clear();
            _details.Clear();
        }
    }
}
