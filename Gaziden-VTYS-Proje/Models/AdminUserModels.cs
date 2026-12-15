using System;
using System.Collections.Generic;
using Gaziden_VTYS_Proje.Helpers;

namespace Gaziden_VTYS_Proje.Models
{
    public enum AdminUserSortOption
    {
        Newest = 0,
        Oldest = 1,
        FullNameAsc = 2,
        FullNameDesc = 3,
        ListingCountAsc = 4,
        ListingCountDesc = 5
    }

    public sealed class AdminUserFilterCriteria
    {
        public string SearchQuery { get; set; }
        public UserRole? Role { get; set; }
        public UserStatus? Status { get; set; }
        public DateTime? CreatedFrom { get; set; }
        public DateTime? CreatedTo { get; set; }
        public AdminUserSortOption SortBy { get; set; }

        public string Validate()
        {
            if (CreatedFrom.HasValue && CreatedTo.HasValue && CreatedFrom.Value.Date > CreatedTo.Value.Date)
            {
                return "Başlangıç tarihi bitiş tarihinden sonra olamaz.";
            }

            return null;
        }
    }

    /// <summary>
    /// Yönetici kullanıcı listesi ve detay ekranı için güvenli kullanıcı özeti.
    /// password_hash kesinlikle içermez.
    /// </summary>
    public sealed class AdminUserListItemModel
    {
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public UserRole Role { get; set; }
        public UserStatus Status { get; set; }
        public long TotalListings { get; set; }
        public long ActiveListings { get; set; }
        public long InactiveListings { get; set; }
        public long SoldListings { get; set; }
        public long VisibleListings { get; set; }
        public long FavoriteCount { get; set; }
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

    public sealed class AdminUserListSummary
    {
        public long TotalUsers { get; set; }
        public long StandardUsers { get; set; }
        public long AdminUsers { get; set; }
        public long InactiveUsers { get; set; }
    }

    public sealed class AdminUserListReadResult
    {
        public bool IsSuccess { get; set; }
        public bool SessionInvalidated { get; set; }
        public bool AccessDenied { get; set; }
        public string ErrorMessage { get; set; }
        public Guid SessionId { get; set; }
        public AdminUserListSummary Summary { get; set; }
        public List<AdminUserListItemModel> Users { get; set; }

        public AdminUserListReadResult()
        {
            Summary = new AdminUserListSummary();
            Users = new List<AdminUserListItemModel>();
        }
    }

    public sealed class AdminUserListingSummaryItem
    {
        public int ListingId { get; set; }
        public string Title { get; set; }
        public string BrandName { get; set; }
        public string ModelName { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }
        public ListingStatus Status { get; set; }
        public ListingModerationStatus ModerationStatus { get; set; }
    }

    public sealed class AdminUserDetailModel
    {
        public AdminUserListItemModel User { get; set; }
        public List<AdminUserListingSummaryItem> Listings { get; set; }

        public AdminUserDetailModel()
        {
            Listings = new List<AdminUserListingSummaryItem>();
        }
    }

    public sealed class AdminUserDetailReadResult
    {
        public bool IsSuccess { get; set; }
        public bool NotFound { get; set; }
        public bool SessionInvalidated { get; set; }
        public bool AccessDenied { get; set; }
        public string ErrorMessage { get; set; }
        public Guid SessionId { get; set; }
        public AdminUserDetailModel Detail { get; set; }
    }

    public sealed class AdminCreateUserRequest
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public UserRole Role { get; set; }
        public UserStatus Status { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }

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

            // Parolaya Trim uygulanmaz
            string pwdError = UserValidationHelper.ValidatePassword(Password);
            if (pwdError != null)
            {
                return pwdError;
            }

            if (!string.Equals(Password, ConfirmPassword, StringComparison.Ordinal))
            {
                return "Şifreler birbiriyle eşleşmiyor. Lütfen kontrol edin.";
            }

            if (!Enum.IsDefined(typeof(UserRole), Role))
            {
                return "Geçersiz kullanıcı rolü.";
            }

            if (!Enum.IsDefined(typeof(UserStatus), Status))
            {
                return "Geçersiz hesap durumu.";
            }

            normalizedPhone = UserValidationHelper.NormalizeTurkishPhone(rawPhone);
            return null;
        }
    }

    public sealed class AdminUpdateUserRequest
    {
        public int TargetUserId { get; set; }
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

            if (TargetUserId <= 0)
            {
                return "Geçersiz kullanıcı kimliği.";
            }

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

    public sealed class AdminUserMutationResult
    {
        public bool IsSuccess { get; set; }
        public bool SessionInvalidated { get; set; }
        public bool AccessDenied { get; set; }
        public string ErrorMessage { get; set; }
        public Guid SessionId { get; set; }
        public int AffectedUserId { get; set; }
    }
}
