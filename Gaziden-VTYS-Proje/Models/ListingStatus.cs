namespace Gaziden_VTYS_Proje.Models
{
    /// <summary>
    /// Arayüz geliştirme aşamasında taşıt ilanlarının geçici durumlarını temsil eder.
    /// </summary>
    public enum ListingStatus
    {
        Active = 0,
        Inactive = 1,
        Sold = 2
    }

    public static class ListingStatusExtensions
    {
        public static string ToTurkishText(this ListingStatus status)
        {
            switch (status)
            {
                case ListingStatus.Active:
                    return "Aktif";
                case ListingStatus.Inactive:
                    return "Pasif";
                case ListingStatus.Sold:
                    return "Satıldı";
                default:
                    return "Belirtilmemiş";
            }
        }
    }
}
