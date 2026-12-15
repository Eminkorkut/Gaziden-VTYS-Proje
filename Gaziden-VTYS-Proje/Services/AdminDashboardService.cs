using System;
using System.Threading;
using System.Threading.Tasks;
using Gaziden_VTYS_Proje.Data.Postgres;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.Models.Auth;
using Gaziden_VTYS_Proje.Security;

namespace Gaziden_VTYS_Proje.Services
{
    /// <summary>
    /// Yönetici Dashboard verilerini yalnızca doğrulanmış ve aktif Admin oturumları için sunan servis.
    /// Her çağrıda SessionManager.RequireAdminSession, canlı ValidateCurrentSessionAsync ve
    /// PostgreSQL fn_assert_active_admin kontrollerini uygular.
    /// </summary>
    public sealed class AdminDashboardService
    {
        private readonly AdminDashboardRepository _repository;
        private readonly SessionManager _sessionManager;
        private readonly IAuthService _authService;

        public AdminDashboardService(
            AdminDashboardRepository repository,
            SessionManager sessionManager,
            IAuthService authService)
        {
            if (repository == null)
            {
                throw new ArgumentNullException("repository");
            }

            if (sessionManager == null)
            {
                throw new ArgumentNullException("sessionManager");
            }

            if (authService == null)
            {
                throw new ArgumentNullException("authService");
            }

            _repository = repository;
            _sessionManager = sessionManager;
            _authService = authService;
        }

        public async Task<AdminDashboardReadResult> GetDashboardDataAsync(
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            SessionContext session = _sessionManager.CurrentSession;
            if (session == null || !session.IsAuthenticated || session.UserId <= 0)
            {
                return new AdminDashboardReadResult
                {
                    IsSuccess = false,
                    SessionInvalidated = true,
                    AccessDenied = true,
                    ErrorMessage = "Oturumunuz sona ermiş. Lütfen tekrar giriş yapın."
                };
            }

            if (!session.IsAdmin)
            {
                return new AdminDashboardReadResult
                {
                    IsSuccess = false,
                    SessionInvalidated = false,
                    AccessDenied = true,
                    SessionId = session.SessionId,
                    ErrorMessage = "Bu işlem yalnızca yönetici (Admin) yetkisine sahip oturumlar tarafından gerçekleştirilebilir."
                };
            }

            try
            {
                SessionContext verifiedAdmin = _sessionManager.RequireAdminSession();

                UserRoleStatusSnapshot snapshot = await _authService
                    .ValidateCurrentSessionAsync(cancellationToken)
                    .ConfigureAwait(false);

                if (snapshot == null ||
                    snapshot.Status != UserStatus.Active ||
                    snapshot.Role != UserRole.Admin ||
                    !_sessionManager.IsSessionActive(verifiedAdmin))
                {
                    _sessionManager.EndSession();
                    return new AdminDashboardReadResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        AccessDenied = true,
                        ErrorMessage = "Yönetici oturumunuz geçersiz hale geldi veya yetkiniz değiştirildi. Lütfen tekrar giriş yapın."
                    };
                }

                AdminDashboardData data = await _repository
                    .GetDashboardDataAsync(verifiedAdmin.UserId, cancellationToken)
                    .ConfigureAwait(false);

                if (!_sessionManager.IsSessionActive(verifiedAdmin))
                {
                    return new AdminDashboardReadResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Oturumunuz sonlandırıldığı için veriler ekrana yansıtılmadı."
                    };
                }

                return new AdminDashboardReadResult
                {
                    IsSuccess = true,
                    SessionId = verifiedAdmin.SessionId,
                    Data = data
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (UnauthorizedAccessException ex)
            {
                return new AdminDashboardReadResult
                {
                    IsSuccess = false,
                    SessionInvalidated = true,
                    AccessDenied = true,
                    ErrorMessage = ex.Message
                };
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    throw new OperationCanceledException(cancellationToken);
                }

                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return new AdminDashboardReadResult
                {
                    IsSuccess = false,
                    ErrorMessage = err.UserMessage,
                    SessionId = session.SessionId
                };
            }
        }
    }
}
