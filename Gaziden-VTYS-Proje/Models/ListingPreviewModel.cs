using System;
using System.Drawing;

namespace Gaziden_VTYS_Proje.Models
{
    /// <summary>
    /// Arayüz geliştirme aşamasında taşıt ilanlarını temsil eden geçici önizleme modelidir.
    /// </summary>
    public class ListingPreviewModel
    {
        public int Id { get; set; }
        public int BrandId { get; set; }
        public int VehicleModelId { get; set; }
        public string Title { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public int ModelYear { get; set; }
        public int Mileage { get; set; }
        public decimal Price { get; set; }
        public string FuelType { get; set; }
        public string Transmission { get; set; }
        public string City { get; set; }
        public DateTime ListingDate { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsFavorite { get; set; }
        public int OwnerId { get; set; }
        public ListingStatus Status { get; set; }
        public ListingModerationStatus ModerationStatus { get; set; }
        public string ModerationReason { get; set; }
        public string ModerationNote { get; set; }
        public DateTime? ModeratedAt { get; set; }
        public int? ModeratedByUserId { get; set; }
        public Image CoverImage { get; set; }

        public bool IsRestricted
        {
            get { return ModerationStatus == ListingModerationStatus.Restricted; }
        }

        public ListingPreviewModel()
        {
            Status = ListingStatus.Active;
            ModerationStatus = ListingModerationStatus.Unrestricted;
        }
    }
}
