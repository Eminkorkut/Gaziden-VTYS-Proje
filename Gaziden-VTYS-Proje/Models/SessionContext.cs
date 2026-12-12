using System;

namespace Gaziden_VTYS_Proje.Models
{
    /// <summary>
    /// Geçici önizleme oturumunda aktif kullanıcının kimlik ve rol bilgisini taşır.
    /// Gerçek kimlik doğrulama yerine geçmez; yalnızca ekranlar arası rol ayrımını temsil eder.
    /// </summary>
    public sealed class SessionContext
    {
        public int UserId { get; private set; }

        public UserRole Role { get; private set; }

        public bool IsPreviewSession { get; private set; }

        public bool IsAdmin
        {
            get { return Role == UserRole.Admin; }
        }

        public SessionContext(int userId, UserRole role, bool isPreviewSession)
        {
            if (userId <= 0)
            {
                throw new ArgumentOutOfRangeException("userId", "Kullanıcı kimliği sıfırdan büyük olmalıdır.");
            }

            UserId = userId;
            Role = role;
            IsPreviewSession = isPreviewSession;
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
