using System;
using System.Collections.Generic;
using System.Drawing;

namespace Gaziden_VTYS_Proje.Models
{
    /// <summary>
    /// İlan oluşturma ve düzenleme sihirbazındaki tek bir fotoğraf öğesini temsil eder.
    /// </summary>
    public class ListingDraftPhotoItem : IDisposable
    {
        public string SourcePath { get; set; }
        public string FileName { get; set; }
        public string PerspectiveKey { get; set; }
        public bool IsExisting { get; set; }
        public int? ExistingImageId { get; set; }
        public byte[] RawBytes { get; set; }
        public string MimeType { get; set; }
        public bool OwnsDisplayImage { get; set; }

        /// <summary>
        /// Yeni yüklenen (taslağa ait) tam boy görüntüdür. Mevcut ilan görsellerinde null kalır.
        /// </summary>
        public Image DisplayImage { get; set; }

        /// <summary>
        /// Mevcut ilana (InMemoryListingStore'a) ait görsel referansıdır; taslak tarafından dispose edilmez.
        /// </summary>
        public Image ExistingImageRef { get; set; }

        /// <summary>
        /// Sihirbaz önizleme ızgarasında gösterilen küçük resim kopyasıdır (taslak tarafından dispose edilir).
        /// </summary>
        public Image ThumbnailImage { get; set; }

        public bool IsCover { get; set; }

        public Image EffectiveImage
        {
            get { return DisplayImage ?? ExistingImageRef; }
        }

        public string IdentityKey
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(SourcePath))
                {
                    return SourcePath;
                }

                return (PerspectiveKey ?? string.Empty) + "|" + (FileName ?? string.Empty);
            }
        }

        public void DisposeThumbnailOnly()
        {
            if (ThumbnailImage != null)
            {
                ThumbnailImage.Dispose();
                ThumbnailImage = null;
            }
        }

        public void Dispose()
        {
            if ((!IsExisting || OwnsDisplayImage) && DisplayImage != null)
            {
                DisplayImage.Dispose();
                DisplayImage = null;
            }

            if (ThumbnailImage != null)
            {
                ThumbnailImage.Dispose();
                ThumbnailImage = null;
            }
        }
    }

    /// <summary>
    /// İlan oluşturma ve düzenleme adımları boyunca kullanıcının girdiği bilgileri tutan geçici taslak modelidir.
    /// </summary>
    public class ListingDraftModel
    {
        // Adım 1 - Araç Bilgileri
        public int CategoryId { get; set; }
        public string Category { get; set; }
        public int BrandId { get; set; }
        public int VehicleModelId { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string TrimLevel { get; set; }
        public int ModelYear { get; set; }
        public int Mileage { get; set; }
        public string BodyType { get; set; }
        public string Color { get; set; }
        public string VehicleCondition { get; set; }

        // Adım 2 - Teknik Özellikler
        public string FuelType { get; set; }
        public string Transmission { get; set; }
        public int? EngineDisplacementCc { get; set; }
        public int? EnginePowerHp { get; set; }
        public string DriveType { get; set; }
        public bool? HasHeavyDamageRecord { get; set; }
        public bool? IsExchangeAvailable { get; set; }
        public bool? HasWarranty { get; set; }

        // Adım 3 - İlan Bilgileri
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int CityId { get; set; }
        public string City { get; set; }
        public int DistrictId { get; set; }
        public string District { get; set; }

        // Adım 4 - Fotoğraflar
        public List<ListingDraftPhotoItem> Photos { get; private set; }

        public ListingDraftModel()
        {
            Category = "Otomobil";
            ModelYear = DateTime.Today.Year;
            Photos = new List<ListingDraftPhotoItem>();
        }

        public ListingDraftPhotoItem GetCoverPhoto()
        {
            if (Photos.Count == 0)
            {
                return null;
            }

            foreach (ListingDraftPhotoItem item in Photos)
            {
                if (item.IsCover)
                {
                    return item;
                }
            }

            Photos[0].IsCover = true;
            return Photos[0];
        }

        public void DisposeAllPhotos()
        {
            foreach (ListingDraftPhotoItem item in Photos)
            {
                item.Dispose();
            }

            Photos.Clear();
        }
    }
}
