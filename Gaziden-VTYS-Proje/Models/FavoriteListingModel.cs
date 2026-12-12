using System;

namespace Gaziden_VTYS_Proje.Models
{
    /// <summary>
    /// Kullanıcı ve ilan arasındaki geçici çalışma zamanı favori ilişkisini temsil eder.
    /// </summary>
    public class FavoriteListingModel
    {
        public int UserId { get; set; }
        public int ListingId { get; set; }
        public DateTime AddedAt { get; set; }
    }
}
