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
        public DateTime AuthenticatedAtUtc { get; private set; }

        public bool IsAuthenticated
        {
            get { return UserId > 0; }
        }

        public bool IsAdmin
        {
            get { return Role == UserRole.Admin; }
        }

        public string FullName
        {
            get { return ((FirstName ?? string.Empty) + " " + (LastName ?? string.Empty)).Trim(); }
        }

        public SessionContext(
            int userId,
            string firstName,
            string lastName,
            string email,
            UserRole role)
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
            AuthenticatedAtUtc = DateTime.UtcNow;
        }

        private SessionContext(
            Guid sessionId,
            int userId,
            string firstName,
            string lastName,
            string email,
            UserRole role,
            DateTime authenticatedAtUtc)
        {
            SessionId = sessionId;
            UserId = userId;
            FirstName = firstName ?? string.Empty;
            LastName = lastName ?? string.Empty;
            Email = email ?? string.Empty;
            Role = role;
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
                AuthenticatedAtUtc);
        }

        public static SessionContext CreateAuthenticatedSession(
            int userId,
            string firstName,
            string lastName,
            string email,
            UserRole role)
        {
            return new SessionContext(userId, firstName, lastName, email, role);
        }
    }
}
