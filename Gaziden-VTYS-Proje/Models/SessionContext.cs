using System;

namespace Gaziden_VTYS_Proje.Models
{
    /// <summary>
    /// Aktif oturumdaki doğrulanmış kullanıcının değişmez (immutable) kimlik ve rol bilgisini taşır.
    /// Parola, password_hash veya veri tabanı bağlantı bilgisi içermez.
    /// </summary>
    public sealed class SessionContext
    {
        public Guid SessionId { get; private set; }
        public int UserId { get; private set; }
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public string Email { get; private set; }
        public UserRole Role { get; private set; }
        public bool IsPreviewSession { get; private set; }
        public DateTime AuthenticatedAtUtc { get; private set; }

        public bool IsAuthenticated
        {
            get { return UserId > 0 && !IsPreviewSession; }
        }

        public bool IsAdmin
        {
            get { return Role == UserRole.Admin; }
        }

        public string FullName
        {
            get { return ((FirstName ?? string.Empty) + " " + (LastName ?? string.Empty)).Trim(); }
        }

        public SessionContext(int userId, UserRole role, bool isPreviewSession)
            : this(userId, string.Empty, string.Empty, string.Empty, role, isPreviewSession)
        {
        }

        public SessionContext(
            int userId,
            string firstName,
            string lastName,
            string email,
            UserRole role,
            bool isPreviewSession)
        {
            if (userId <= 0)
            {
                throw new ArgumentOutOfRangeException("userId", "Kullanıcı kimliği sıfırdan büyük olmalıdır.");
            }

            if (!Enum.IsDefined(typeof(UserRole), role))
            {
                throw new ArgumentOutOfRangeException("role", "Geçersiz kullanıcı rolü.");
            }

            SessionId = Guid.NewGuid();
            UserId = userId;
            FirstName = firstName ?? string.Empty;
            LastName = lastName ?? string.Empty;
            Email = email ?? string.Empty;
            Role = role;
            IsPreviewSession = isPreviewSession;
            AuthenticatedAtUtc = DateTime.UtcNow;
        }

        private SessionContext(
            Guid sessionId,
            int userId,
            string firstName,
            string lastName,
            string email,
            UserRole role,
            bool isPreviewSession,
            DateTime authenticatedAtUtc)
        {
            SessionId = sessionId;
            UserId = userId;
            FirstName = firstName ?? string.Empty;
            LastName = lastName ?? string.Empty;
            Email = email ?? string.Empty;
            Role = role;
            IsPreviewSession = isPreviewSession;
            AuthenticatedAtUtc = authenticatedAtUtc;
        }

        /// <summary>
        /// SessionId, UserId, Role ve AuthenticatedAtUtc değerlerini koruyarak yalnızca
        /// değiştirilebilir profil alanları güncellenmiş yeni bir immutable SessionContext döndürür.
        /// </summary>
        public SessionContext WithUpdatedProfile(string firstName, string lastName, string email)
        {
            return new SessionContext(
                SessionId,
                UserId,
                firstName,
                lastName,
                email,
                Role,
                IsPreviewSession,
                AuthenticatedAtUtc);
        }

        public static SessionContext CreateAuthenticatedSession(
            int userId,
            string firstName,
            string lastName,
            string email,
            UserRole role)
        {
            return new SessionContext(userId, firstName, lastName, email, role, isPreviewSession: false);
        }

        public static SessionContext CreatePreviewUserSession(int userId)
        {
            return new SessionContext(userId, UserRole.User, true);
        }

        public static SessionContext CreatePreviewAdminSession(int adminUserId)
        {
            return new SessionContext(adminUserId, UserRole.Admin, true);
        }
    }
}
