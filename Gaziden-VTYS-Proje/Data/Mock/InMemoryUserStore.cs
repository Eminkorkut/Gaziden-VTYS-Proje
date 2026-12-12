using System;
using System.Collections.Generic;
using System.Linq;
using Gaziden_VTYS_Proje.Helpers;
using Gaziden_VTYS_Proje.Models;

namespace Gaziden_VTYS_Proje.Data.Mock
{
    /// <summary>
    /// Mevcut önizleme oturumu boyunca kullanıcı profil bilgilerini tek merkezden yönetir.
    /// </summary>
    public class InMemoryUserStore
    {
        public const int PreviewAdminUserId = 100;

        private readonly Dictionary<int, UserPreviewModel> _users = new Dictionary<int, UserPreviewModel>();

        public int CurrentUserId { get; private set; }

        public event EventHandler<UserPreviewModel> UserProfileUpdated;

        public InMemoryUserStore()
            : this(MockListingDataProvider.PreviewUserId)
        {
        }

        public InMemoryUserStore(int currentUserId)
        {
            CurrentUserId = currentUserId;
            SeedPreviewUsers();
        }

        private void SeedPreviewUsers()
        {
            if (!_users.ContainsKey(CurrentUserId))
            {
                _users[CurrentUserId] = new UserPreviewModel
                {
                    Id = CurrentUserId,
                    FirstName = "Örnek",
                    LastName = "Kullanıcı",
                    Email = "kullanici@example.com",
                    Phone = "0500 000 99 00",
                    Role = UserRole.User,
                    AccountStatusText = "Önizleme Hesabı",
                    CreatedAt = new DateTime(2023, 1, 15),
                    UpdatedAt = null
                };
            }

            // E-posta benzersizlik kontrolü ve çoklu kullanıcı izolasyonu için ikinci sentetik kayıt
            if (!_users.ContainsKey(2))
            {
                _users[2] = new UserPreviewModel
                {
                    Id = 2,
                    FirstName = "Selin",
                    LastName = "Demir",
                    Email = "selin.demir@example.com",
                    Phone = "0500 000 10 02",
                    Role = UserRole.User,
                    AccountStatusText = "Önizleme Hesabı",
                    CreatedAt = new DateTime(2021, 9, 8),
                    UpdatedAt = null
                };
            }

            // Mevcut örnek ilan sahipleriyle tutarlı sentetik kullanıcılar (10, 11, 12)
            if (!_users.ContainsKey(10))
            {
                _users[10] = new UserPreviewModel
                {
                    Id = 10,
                    FirstName = "Kerem",
                    LastName = "Aydın",
                    Email = "kerem.aydin@example.com",
                    Phone = "0500 000 10 10",
                    Role = UserRole.User,
                    AccountStatusText = "Önizleme Hesabı",
                    CreatedAt = new DateTime(2024, 3, 22),
                    UpdatedAt = null
                };
            }

            if (!_users.ContainsKey(11))
            {
                _users[11] = new UserPreviewModel
                {
                    Id = 11,
                    FirstName = "Zeynep",
                    LastName = "Karahan",
                    Email = "zeynep.karahan@example.com",
                    Phone = "0500 000 10 11",
                    Role = UserRole.User,
                    AccountStatusText = "Önizleme Hesabı",
                    CreatedAt = new DateTime(2025, 6, 14),
                    UpdatedAt = null
                };
            }

            if (!_users.ContainsKey(12))
            {
                _users[12] = new UserPreviewModel
                {
                    Id = 12,
                    FirstName = "Burak",
                    LastName = "Çelik",
                    Email = "burak.celik@example.com",
                    Phone = "0500 000 10 12",
                    Role = UserRole.User,
                    AccountStatusText = "Önizleme Hesabı",
                    CreatedAt = new DateTime(2026, 2, 19),
                    UpdatedAt = null
                };
            }

            // Yönetici önizleme hesabı (sabit şifre içermez)
            if (!_users.ContainsKey(PreviewAdminUserId))
            {
                _users[PreviewAdminUserId] = new UserPreviewModel
                {
                    Id = PreviewAdminUserId,
                    FirstName = "Ahmet",
                    LastName = "Yılmaz",
                    Email = "admin@example.com",
                    Phone = "0500 000 01 00",
                    Role = UserRole.Admin,
                    AccountStatusText = "Önizleme Yönetici Hesabı",
                    CreatedAt = new DateTime(2022, 5, 1),
                    UpdatedAt = null
                };
            }
        }

        public IReadOnlyList<UserPreviewModel> GetAllUsers()
        {
            return _users.Values.ToList().AsReadOnly();
        }

        public UserPreviewModel GetCurrentUser()
        {
            return GetById(CurrentUserId);
        }

        public UserPreviewModel GetById(int userId)
        {
            UserPreviewModel user;
            if (_users.TryGetValue(userId, out user))
            {
                return user;
            }
            return null;
        }

        public bool UpdateProfile(
            int userId,
            string firstName,
            string lastName,
            string email,
            string phone,
            out string errorMessage)
        {
            errorMessage = null;

            UserPreviewModel user = GetById(userId);
            if (user == null)
            {
                errorMessage = "Kullanıcı bulunamadı.";
                return false;
            }

            string cleanFirst = (firstName ?? string.Empty).Trim();
            string cleanLast = (lastName ?? string.Empty).Trim();
            string cleanEmail = (email ?? string.Empty).Trim();
            string cleanPhone = (phone ?? string.Empty).Trim();

            if (!UserValidationHelper.IsValidPersonName(cleanFirst))
            {
                errorMessage = "Ad yalnızca harf, boşluk, tire veya kesme işareti içermelidir (en fazla 50 karakter).";
                return false;
            }

            if (!UserValidationHelper.IsValidPersonName(cleanLast))
            {
                errorMessage = "Soyad yalnızca harf, boşluk, tire veya kesme işareti içermelidir (en fazla 50 karakter).";
                return false;
            }

            if (!UserValidationHelper.IsValidEmail(cleanEmail))
            {
                errorMessage = "Lütfen geçerli bir e-posta adresi girin (en fazla 254 karakter).";
                return false;
            }

            bool duplicateEmail = _users.Values.Any(u =>
                u.Id != userId &&
                string.Equals(u.Email, cleanEmail, StringComparison.OrdinalIgnoreCase));

            if (duplicateEmail)
            {
                errorMessage = "Bu e-posta adresi başka bir kullanıcı tarafından kullanılmaktadır.";
                return false;
            }

            if (!UserValidationHelper.IsValidTurkishPhone(cleanPhone))
            {
                errorMessage = "Lütfen geçerli bir Türkiye telefon numarası girin (05XX..., 5XX... veya +905XX...).";
                return false;
            }

            string normalizedPhone = UserValidationHelper.NormalizeTurkishPhone(cleanPhone);

            // Atomik güncelleme (Id, Role, CreatedAt, AccountStatusText korunur)
            user.FirstName = cleanFirst;
            user.LastName = cleanLast;
            user.Email = cleanEmail;
            user.Phone = normalizedPhone;
            user.UpdatedAt = DateTime.Now;

            EventHandler<UserPreviewModel> handler = UserProfileUpdated;
            if (handler != null)
            {
                handler(this, user);
            }

            return true;
        }
    }
}
