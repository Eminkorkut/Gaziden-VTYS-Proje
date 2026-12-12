using System;
using System.Collections.Generic;
using System.Drawing;

namespace Gaziden_VTYS_Proje.Models
{
    /// <summary>
    /// İlan oluşturma sihirbazında eklenen tek bir yerel fotoğraf öğesini temsil eder.
    /// </summary>
    public class ListingDraftPhotoItem : IDisposable
    {
        public string SourcePath { get; set; }
        public string FileName { get; set; }
        public Image DisplayImage { get; set; }
        public Image ThumbnailImage { get; set; }
        public bool IsCover { get; set; }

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
            if (DisplayImage != null)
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
    /// İlan oluşturma adımları boyunca kullanıcının girdiği bilgileri tutan geçici taslak modelidir.
    /// </summary>
    public class ListingDraftModel
    {
        // Adım 1 - Araç Bilgileri
        public string Category { get; set; }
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
        public string City { get; set; }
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
