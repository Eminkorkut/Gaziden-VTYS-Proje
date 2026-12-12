namespace Gaziden_VTYS_Proje.Models
{
    public enum ListingModerationStatus
    {
        Unrestricted = 0,
        Restricted = 1
    }

    public static class ListingModerationStatusExtensions
    {
        public static string ToTurkishText(this ListingModerationStatus status)
        {
            switch (status)
            {
                case ListingModerationStatus.Restricted:
                    return "Yönetici Kısıtlamalı";
                default:
                    return "Normal";
            }
        }
    }
}
