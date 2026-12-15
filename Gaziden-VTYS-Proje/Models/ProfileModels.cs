using System;
using Gaziden_VTYS_Proje.Helpers;

namespace Gaziden_VTYS_Proje.Models
{
    /// <summary>
    /// PostgreSQL public.users tablosundan okunan standart kullanıcı profil modeli.
    /// Parola özeti (password_hash) veya bağlantı bilgisi kesinlikle içermez.
    /// </summary>
    public sealed class UserProfileModel
    {
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public UserRole Role { get; set; }
        public UserStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public string FullName
        {
            get { return ((FirstName ?? string.Empty) + " " + (LastName ?? string.Empty)).Trim(); }
        }

        public string Initials
        {
            get
            {
                string f = string.IsNullOrWhiteSpace(FirstName) ? string.Empty : FirstName.Trim().Substring(0, 1).ToUpperInvariant();
                string l = string.IsNullOrWhiteSpace(LastName) ? string.Empty : LastName.Trim().Substring(0, 1).ToUpperInvariant();
                string combined = f + l;
                return string.IsNullOrEmpty(combined) ? "GK" : combined;
            }
        }
    }

    /// <summary>
    /// PostgreSQL public.vw_user_listing_statistics View'ından okunan kullanıcı ilan ve favori istatistikleri.
    /// ActiveListings (status = 'Active', İlanlarım -> Aktif sekmesi) ile
    /// VisibleListings (Active + Unrestricted + aktif satıcı) semantik olarak ayrı tutulur.
    /// </summary>
    public sealed class UserProfileStatistics
    {
        public int UserId { get; set; }
        public long TotalListings { get; set; }
        public long ActiveListings { get; set; }
        public long InactiveListings { get; set; }
        public long SoldListings { get; set; }
        public long RestrictedListings { get; set; }
        public long VisibleListings { get; set; }
        public long FavoriteCount { get; set; }
    }

    /// <summary>
    /// Standart kullanıcının yalnızca izin verilen kişisel bilgilerini (ad, soyad, e-posta, telefon)
    /// güncellemek için kullanılan istek modeli. Role ve Status alanları bilinçli olarak yer almaz.
    /// </summary>
    public sealed class ProfileUpdateRequest
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public string ValidateAndNormalize(
            out string cleanFirstName,
            out string cleanLastName,
            out string cleanEmail,
            out string normalizedPhone)
        {
            cleanFirstName = (FirstName ?? string.Empty).Trim();
            cleanLastName = (LastName ?? string.Empty).Trim();
            cleanEmail = (Email ?? string.Empty).Trim();
            string rawPhone = (Phone ?? string.Empty).Trim();
            normalizedPhone = rawPhone;

            if (!UserValidationHelper.IsValidPersonName(cleanFirstName))
            {
                return "Ad yalnızca harf, boşluk, tire veya kesme işareti içermelidir (en fazla 50 karakter).";
            }

            if (!UserValidationHelper.IsValidPersonName(cleanLastName))
            {
                return "Soyad yalnızca harf, boşluk, tire veya kesme işareti içermelidir (en fazla 50 karakter).";
            }

            if (!UserValidationHelper.IsValidEmail(cleanEmail))
            {
                return "Lütfen geçerli bir e-posta adresi girin (en fazla 254 karakter).";
            }

            if (!UserValidationHelper.IsValidTurkishPhone(rawPhone))
            {
                return "Lütfen geçerli bir Türkiye telefon numarası girin (05XX..., 5XX... veya +905XX...).";
            }

            normalizedPhone = UserValidationHelper.NormalizeTurkishPhone(rawPhone);
            return null;
        }
    }

    public sealed class ProfileLoadResult
    {
        public bool IsSuccess { get; set; }
        public bool SessionInvalidated { get; set; }
        public string ErrorMessage { get; set; }
        public Guid SessionId { get; set; }
        public UserProfileModel Profile { get; set; }
        public UserProfileStatistics Statistics { get; set; }
    }

    public sealed class ProfileUpdateResult
    {
        public bool IsSuccess { get; set; }
        public bool SessionInvalidated { get; set; }
        public bool IsCommitOutcomeUncertain { get; set; }
        public string ErrorMessage { get; set; }
        public Guid SessionId { get; set; }
        public UserProfileModel UpdatedProfile { get; set; }
    }

    public sealed class ProfilePasswordChangeResult
    {
        public bool IsSuccess { get; set; }
        public bool SessionInvalidated { get; set; }
        public string ErrorMessage { get; set; }
        public Guid SessionId { get; set; }
    }

    public sealed class ProfileUpdateDbResult
    {
        public bool Updated { get; set; }
        public bool IsCommitOutcomeUncertain { get; set; }
        public UserProfileModel UpdatedProfile { get; set; }
    }
}
