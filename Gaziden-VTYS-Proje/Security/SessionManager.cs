using System;
using Gaziden_VTYS_Proje.Models;

namespace Gaziden_VTYS_Proje.Security
{
    /// <summary>
    /// Uygulama boyunca doğrulanmış kullanıcı oturumunu thread-safe şekilde yönetir.
    /// Logout sonrasında eski SessionContext referansları SessionId karşılaştırmasıyla geçersiz kılınır.
    /// Not: İstemci içi oturum kontrolü PostgreSQL düzeyinde bağımsız bir güvenlik sınırı değildir.
    /// </summary>
    public sealed class SessionManager
    {
        private readonly object _syncRoot = new object();
        private SessionContext _currentSession;

        public event EventHandler<SessionContext> SessionChanged;

        public SessionContext CurrentSession
        {
            get
            {
                lock (_syncRoot)
                {
                    return _currentSession;
                }
            }
        }

        public bool IsAuthenticated
        {
            get
            {
                SessionContext session = CurrentSession;
                return session != null && session.IsAuthenticated;
            }
        }

        public bool IsAdmin
        {
            get
            {
                SessionContext session = CurrentSession;
                return session != null && session.IsAuthenticated && session.IsAdmin;
            }
        }

        public SessionContext StartAuthenticatedSession(
            int userId,
            string firstName,
            string lastName,
            string email,
            UserRole role)
        {
            SessionContext session = SessionContext.CreateAuthenticatedSession(
                userId,
                firstName,
                lastName,
                email,
                role);

            lock (_syncRoot)
            {
                _currentSession = session;
            }

            RaiseSessionChanged(session);
            return session;
        }

        public void EndSession()
        {
            bool hadSession;
            lock (_syncRoot)
            {
                hadSession = _currentSession != null;
                _currentSession = null;
            }

            if (hadSession)
            {
                RaiseSessionChanged(null);
            }
        }

        /// <summary>
        /// Verilen session referansının hâlâ aktif ve sonlandırılmamış oturum olduğunu doğrular.
        /// </summary>
        public bool IsSessionActive(SessionContext candidate)
        {
            if (candidate == null || !candidate.IsAuthenticated)
            {
                return false;
            }

            lock (_syncRoot)
            {
                return _currentSession != null && _currentSession.SessionId == candidate.SessionId;
            }
        }

        public SessionContext RequireAuthenticatedSession()
        {
            SessionContext session = CurrentSession;
            if (session == null || !session.IsAuthenticated)
            {
                throw new UnauthorizedAccessException("Bu işlem için doğrulanmış bir kullanıcı oturumu gereklidir.");
            }

            return session;
        }

        public SessionContext RequireAdminSession()
        {
            SessionContext session = RequireAuthenticatedSession();
            if (!session.IsAdmin)
            {
                throw new UnauthorizedAccessException("Bu işlem yalnızca yönetici (Admin) yetkisine sahip oturumlar tarafından gerçekleştirilebilir.");
            }

            return session;
        }

        private void RaiseSessionChanged(SessionContext session)
        {
            EventHandler<SessionContext> handler = SessionChanged;
            if (handler != null)
            {
                handler(this, session);
            }
        }
    }
}
