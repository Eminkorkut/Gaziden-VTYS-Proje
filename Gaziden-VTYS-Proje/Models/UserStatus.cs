namespace Gaziden_VTYS_Proje.Models
{
    public enum UserStatus
    {
        Active = 0,
        Inactive = 1
    }

    public static class UserStatusExtensions
    {
        public static string ToTurkishText(this UserStatus status)
        {
            switch (status)
            {
                case UserStatus.Inactive:
                    return "Pasif";
                default:
                    return "Aktif";
            }
        }
    }
}
