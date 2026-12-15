using System;
using System.Collections.Generic;

namespace Gaziden_VTYS_Proje.Models
{
    /// <summary>
    /// İlan detay ekranı için mevcut ListingPreviewModel örneğine bağlı geçici detay modelidir.
    /// </summary>
    public class ListingDetailModel
    {
        public ListingPreviewModel Preview { get; set; }

        public string TrimLevel { get; set; }
        public string District { get; set; }
        public string BodyType { get; set; }
        public string Color { get; set; }
        public string VehicleCondition { get; set; }
        public int? EngineDisplacementCc { get; set; }
        public int? EnginePowerHp { get; set; }
        public string DriveType { get; set; }
        public bool? HasHeavyDamageRecord { get; set; }
        public bool? IsExchangeAvailable { get; set; }
        public bool? HasWarranty { get; set; }
        public string Description { get; set; }
        public string SellerName { get; set; }
        public string SellerType { get; set; }
        public string SellerPhone { get; set; }
        public UserStatus SellerStatus { get; set; }
        public DateTime? SellerMembershipDate { get; set; }
        public DateTimeOffset? ConcurrencyUpdatedAt { get; set; }
        public bool IsPubliclyVisible { get; set; }
        public int ImageCount { get; set; }
        public int? CoverImageId { get; set; }
        public List<ListingGalleryImageModel> GalleryImages { get; set; }

        public ListingDetailModel()
        {
            SellerType = "Bireysel Satıcı";
            SellerStatus = UserStatus.Active;
            IsPubliclyVisible = true;
            GalleryImages = new List<ListingGalleryImageModel>();
        }
    }
}
