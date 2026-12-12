using System;
using System.Collections.Generic;
using System.Linq;
using Gaziden_VTYS_Proje.Helpers;
using Gaziden_VTYS_Proje.Models;

namespace Gaziden_VTYS_Proje.Data.Mock
{
    /// <summary>
    /// Mevcut önizleme oturumu boyunca kullanıcı hesaplarını, profilleri ve yönetici CRUD kurallarını tek merkezden yönetir.
    /// </summary>
    public class InMemoryUserStore
    {
        public const int PreviewAdminUserId = 100;

        private readonly Dictionary<int, UserPreviewModel> _users = new Dictionary<int, UserPreviewModel>();
        private int _nextUserId;

        public int CurrentUserId { get; private set; }

        public event EventHandler<UserPreviewModel> UserProfileUpdated;
        public event EventHandler UsersChanged;

        public InMemoryUserStore()
            : this(MockListingDataProvider.PreviewUserId)
        {
        }

        public InMemoryUserStore(int currentUserId)
        {
            CurrentUserId = currentUserId;
            SeedPreviewUsers();
            _nextUserId = _users.Count > 0 ? _users.Keys.Max() + 1 : 1;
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
                    Status = UserStatus.Active,
                    AccountStatusText = "Önizleme Hesabı",
                    CreatedAt = new DateTime(2023, 1, 15),
                    UpdatedAt = null
                };
            }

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
                    Status = UserStatus.Active,
                    AccountStatusText = "Önizleme Hesabı",
                    CreatedAt = new DateTime(2021, 9, 8),
                    UpdatedAt = null
                };
            }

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
                    Status = UserStatus.Active,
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
                    Status = UserStatus.Active,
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
                    Status = UserStatus.Active,
                    AccountStatusText = "Önizleme Hesabı",
                    CreatedAt = new DateTime(2026, 2, 19),
                    UpdatedAt = null
                };
            }

            // İlanı bulunmayan sentetik kullanıcı (silme akışı ve referans bütünlüğü testi için; fallbackOwnerId aralığı dışında)
            if (!_users.ContainsKey(50))
            {
                _users[50] = new UserPreviewModel
                {
                    Id = 50,
                    FirstName = "Elif",
                    LastName = "Şahin",
                    Email = "elif.sahin@example.com",
                    Phone = "0500 000 10 50",
                    Role = UserRole.User,
                    Status = UserStatus.Active,
                    AccountStatusText = "Önizleme Hesabı",
                    CreatedAt = new DateTime(2026, 5, 10),
                    UpdatedAt = null
                };
            }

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
                    Status = UserStatus.Active,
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

        public bool IsUserActive(int userId)
        {
            UserPreviewModel user = GetById(userId);
            if (user == null)
            {
                return true;
            }

            return user.Status == UserStatus.Active;
        }

        public int CountActiveAdmins()
        {
            return _users.Values.Count(u => u.Role == UserRole.Admin && u.Status == UserStatus.Active);
        }

        private int CountActiveAdminsExcluding(int excludedUserId)
        {
            return _users.Values.Count(u =>
                u.Id != excludedUserId &&
                u.Role == UserRole.Admin &&
                u.Status == UserStatus.Active);
        }

        private bool ValidateUserFields(
            int? excludeUserId,
            string firstName,
            string lastName,
            string email,
            string phone,
            out string cleanFirst,
            out string cleanLast,
            out string cleanEmail,
            out string normalizedPhone,
            out string errorMessage)
        {
            cleanFirst = (firstName ?? string.Empty).Trim();
            cleanLast = (lastName ?? string.Empty).Trim();
            cleanEmail = (email ?? string.Empty).Trim();
            string cleanPhone = (phone ?? string.Empty).Trim();
            normalizedPhone = string.Empty;
            errorMessage = null;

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

            string emailToCheck = cleanEmail;
            bool duplicateEmail = _users.Values.Any(u =>
                (!excludeUserId.HasValue || u.Id != excludeUserId.Value) &&
                string.Equals(u.Email, emailToCheck, StringComparison.OrdinalIgnoreCase));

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

            normalizedPhone = UserValidationHelper.NormalizeTurkishPhone(cleanPhone);
            return true;
        }

        private static bool EnsureAdminSession(SessionContext actingSession, out string errorMessage)
        {
            if (actingSession == null || !actingSession.IsAdmin)
            {
                errorMessage = "Bu işlem yalnızca yönetici (Admin) yetkisine sahip önizleme oturumu ile gerçekleştirilebilir.";
                return false;
            }

            errorMessage = null;
            return true;
        }

        /// <summary>
        /// Standart kullanıcının kendi profil bilgilerini güncellemesi için kullanılır (ProfileControl).
        /// </summary>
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

            string cleanFirst, cleanLast, cleanEmail, normalizedPhone;
            if (!ValidateUserFields(userId, firstName, lastName, email, phone, out cleanFirst, out cleanLast, out cleanEmail, out normalizedPhone, out errorMessage))
            {
                return false;
            }

            user.FirstName = cleanFirst;
            user.LastName = cleanLast;
            user.Email = cleanEmail;
            user.Phone = normalizedPhone;
            user.UpdatedAt = DateTime.Now;

            RaiseUserProfileUpdated(user);
            RaiseUsersChanged();
            return true;
        }

        public bool CreateUser(
            SessionContext actingSession,
            string firstName,
            string lastName,
            string email,
            string phone,
            UserRole role,
            UserStatus status,
            out UserPreviewModel createdUser,
            out string errorMessage)
        {
            createdUser = null;
            if (!EnsureAdminSession(actingSession, out errorMessage))
            {
                return false;
            }

            if (!Enum.IsDefined(typeof(UserRole), role))
            {
                errorMessage = "Geçersiz kullanıcı rolü seçildi.";
                return false;
            }

            if (!Enum.IsDefined(typeof(UserStatus), status))
            {
                errorMessage = "Geçersiz hesap durumu seçildi.";
                return false;
            }

            string cleanFirst, cleanLast, cleanEmail, normalizedPhone;
            if (!ValidateUserFields(null, firstName, lastName, email, phone, out cleanFirst, out cleanLast, out cleanEmail, out normalizedPhone, out errorMessage))
            {
                return false;
            }

            int assignedId = _nextUserId++;
            createdUser = new UserPreviewModel
            {
                Id = assignedId,
                FirstName = cleanFirst,
                LastName = cleanLast,
                Email = cleanEmail,
                Phone = normalizedPhone,
                Role = role,
                Status = status,
                AccountStatusText = role == UserRole.Admin ? "Önizleme Yönetici Hesabı" : "Önizleme Hesabı",
                CreatedAt = DateTime.Now,
                UpdatedAt = null
            };

            _users[assignedId] = createdUser;
            RaiseUsersChanged();
            return true;
        }

        public bool UpdateUserByAdmin(
            SessionContext actingSession,
            int targetUserId,
            string firstName,
            string lastName,
            string email,
            string phone,
            out string errorMessage)
        {
            if (!EnsureAdminSession(actingSession, out errorMessage))
            {
                return false;
            }

            UserPreviewModel user = GetById(targetUserId);
            if (user == null)
            {
                errorMessage = "Düzenlenecek kullanıcı bulunamadı.";
                return false;
            }

            string cleanFirst, cleanLast, cleanEmail, normalizedPhone;
            if (!ValidateUserFields(targetUserId, firstName, lastName, email, phone, out cleanFirst, out cleanLast, out cleanEmail, out normalizedPhone, out errorMessage))
            {
                return false;
            }

            user.FirstName = cleanFirst;
            user.LastName = cleanLast;
            user.Email = cleanEmail;
            user.Phone = normalizedPhone;
            user.UpdatedAt = DateTime.Now;

            RaiseUserProfileUpdated(user);
            RaiseUsersChanged();
            return true;
        }

        public bool ChangeRole(
            SessionContext actingSession,
            int targetUserId,
            UserRole newRole,
            out string errorMessage)
        {
            if (!EnsureAdminSession(actingSession, out errorMessage))
            {
                return false;
            }

            if (!Enum.IsDefined(typeof(UserRole), newRole))
            {
                errorMessage = "Tanımsız kullanıcı rolü atanamaz.";
                return false;
            }

            UserPreviewModel user = GetById(targetUserId);
            if (user == null)
            {
                errorMessage = "Kullanıcı bulunamadı.";
                return false;
            }

            if (targetUserId == actingSession.UserId)
            {
                errorMessage = "Yönetici kendi aktif oturumunun rolünü değiştiremez.";
                return false;
            }

            if (user.Role == newRole)
            {
                errorMessage = "Kullanıcı zaten seçilen role sahip.";
                return false;
            }

            if (user.Role == UserRole.Admin && newRole == UserRole.User && CountActiveAdminsExcluding(targetUserId) == 0)
            {
                errorMessage = "Sistemdeki son aktif yönetici standart kullanıcıya dönüştürülemez.";
                return false;
            }

            user.Role = newRole;
            user.AccountStatusText = newRole == UserRole.Admin ? "Önizleme Yönetici Hesabı" : "Önizleme Hesabı";
            user.UpdatedAt = DateTime.Now;

            RaiseUserProfileUpdated(user);
            RaiseUsersChanged();
            return true;
        }

        public bool ChangeStatus(
            SessionContext actingSession,
            int targetUserId,
            UserStatus newStatus,
            out string errorMessage)
        {
            if (!EnsureAdminSession(actingSession, out errorMessage))
            {
                return false;
            }

            if (!Enum.IsDefined(typeof(UserStatus), newStatus))
            {
                errorMessage = "Geçersiz hesap durumu.";
                return false;
            }

            UserPreviewModel user = GetById(targetUserId);
            if (user == null)
            {
                errorMessage = "Kullanıcı bulunamadı.";
                return false;
            }

            if (targetUserId == actingSession.UserId && newStatus == UserStatus.Inactive)
            {
                errorMessage = "Yönetici kendi aktif hesabını pasifleştiremez.";
                return false;
            }

            if (user.Status == newStatus)
            {
                errorMessage = "Kullanıcı zaten seçilen durumda.";
                return false;
            }

            if (user.Role == UserRole.Admin && newStatus == UserStatus.Inactive && CountActiveAdminsExcluding(targetUserId) == 0)
            {
                errorMessage = "Sistemdeki son aktif yönetici pasifleştirilemez.";
                return false;
            }

            user.Status = newStatus;
            user.UpdatedAt = DateTime.Now;

            RaiseUserProfileUpdated(user);
            RaiseUsersChanged();
            return true;
        }

        public bool DeleteUser(
            SessionContext actingSession,
            int targetUserId,
            InMemoryListingStore listingStore,
            InMemoryFavoriteStore favoriteStore,
            out string errorMessage)
        {
            if (!EnsureAdminSession(actingSession, out errorMessage))
            {
                return false;
            }

            UserPreviewModel user = GetById(targetUserId);
            if (user == null)
            {
                errorMessage = "Silinecek kullanıcı bulunamadı.";
                return false;
            }

            if (targetUserId == actingSession.UserId)
            {
                errorMessage = "Mevcut yönetici oturumu silinemez.";
                return false;
            }

            if (user.Role == UserRole.Admin && user.Status == UserStatus.Active && CountActiveAdminsExcluding(targetUserId) == 0)
            {
                errorMessage = "Sistemdeki son aktif yönetici silinemez.";
                return false;
            }

            if (listingStore != null && listingStore.GetByOwnerId(targetUserId).Count > 0)
            {
                errorMessage = "Bu kullanıcıya ait ilan kayıtları bulunduğu için hesap silinemiyor. Hesabı pasifleştirebilirsiniz.";
                return false;
            }

            _users.Remove(targetUserId);

            if (favoriteStore != null)
            {
                favoriteStore.RemoveFavoritesByUserId(targetUserId);
            }

            RaiseUsersChanged();
            return true;
        }

        private void RaiseUserProfileUpdated(UserPreviewModel user)
        {
            EventHandler<UserPreviewModel> handler = UserProfileUpdated;
            if (handler != null)
            {
                handler(this, user);
            }
        }

        private void RaiseUsersChanged()
        {
            EventHandler handler = UsersChanged;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }
    }
}
