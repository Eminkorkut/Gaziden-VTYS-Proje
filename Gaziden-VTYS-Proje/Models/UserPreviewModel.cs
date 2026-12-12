using System;
using System.Globalization;

namespace Gaziden_VTYS_Proje.Models
{
    public enum UserRole
    {
        User = 0,
        Admin = 1
    }

    public static class UserRoleExtensions
    {
        public static string ToTurkishText(this UserRole role)
        {
            switch (role)
            {
                case UserRole.Admin:
                    return "Yönetici";
                default:
                    return "Standart Kullanıcı";
            }
        }
    }

    /// <summary>
    /// Arayüz geliştirme aşamasında kullanıcı profil bilgilerini temsil eden geçici önizleme modelidir.
    /// Şifre bilgisi içermez.
    /// </summary>
    public class UserPreviewModel
    {
        private static readonly CultureInfo TrCulture = CultureInfo.GetCultureInfo("tr-TR");

        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public UserRole Role { get; set; }
        public UserStatus Status { get; set; }
        public string AccountStatusText { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public string FullName
        {
            get
            {
                return string.Format(
                    TrCulture,
                    "{0} {1}",
                    FirstName ?? string.Empty,
                    LastName ?? string.Empty).Trim();
            }
        }

        public string Initials
        {
            get
            {
                string first = string.IsNullOrWhiteSpace(FirstName) ? string.Empty : FirstName.Trim().Substring(0, 1);
                string last = string.IsNullOrWhiteSpace(LastName) ? string.Empty : LastName.Trim().Substring(0, 1);
                string combined = (first + last).ToUpper(TrCulture);
                return string.IsNullOrEmpty(combined) ? "GK" : combined;
            }
        }
    }
}
