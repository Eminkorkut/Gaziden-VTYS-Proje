using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Gaziden_VTYS_Proje.Data.Postgres;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.Models.Auth;
using Gaziden_VTYS_Proje.Security;

namespace Gaziden_VTYS_Proje.Services
{
    /// <summary>
    /// Yönetici kullanıcı yönetimi (listeleme, detay, oluşturma, güncelleme, rol/durum değişikliği, silme)
    /// için merkezi servis katmanı. Her korumalı işlemde RequireAdminSession, canlı ValidateCurrentSessionAsync
    /// ve SessionId doğrulaması uygular.
    /// </summary>
    public sealed class AdminUserService
    {
        private readonly AdminUserRepository _repository;
        private readonly PasswordHasher _passwordHasher;
        private readonly SessionManager _sessionManager;
        private readonly IAuthService _authService;

        public AdminUserService(
            AdminUserRepository repository,
            PasswordHasher passwordHasher,
            SessionManager sessionManager,
            IAuthService authService)
        {
            if (repository == null) throw new ArgumentNullException("repository");
            if (passwordHasher == null) throw new ArgumentNullException("passwordHasher");
            if (sessionManager == null) throw new ArgumentNullException("sessionManager");
            if (authService == null) throw new ArgumentNullException("authService");

            _repository = repository;
            _passwordHasher = passwordHasher;
            _sessionManager = sessionManager;
            _authService = authService;
        }

        public async Task<AdminUserListReadResult> GetUsersAsync(
            AdminUserFilterCriteria criteria = null,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            AdminUserFilterCriteria filter = criteria ?? new AdminUserFilterCriteria();
            string validationError = filter.Validate();
            if (validationError != null)
            {
                return new AdminUserListReadResult
                {
                    IsSuccess = false,
                    ErrorMessage = validationError
                };
            }

            SessionContext adminSession;
            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new AdminUserListReadResult
                {
                    IsSuccess = false,
                    SessionInvalidated = invalidated,
                    AccessDenied = denied,
                    ErrorMessage = guardError
                };
            }

            adminSession = _sessionManager.CurrentSession;

            try
            {
                Tuple<AdminUserListSummary, List<AdminUserListItemModel>> data = await _repository
                    .GetUsersAsync(adminSession.UserId, filter, cancellationToken)
                    .ConfigureAwait(false);

                if (!_sessionManager.IsSessionActive(adminSession))
                {
                    return new AdminUserListReadResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Oturumunuz sonlandırıldığı için veriler ekrana yansıtılmadı."
                    };
                }

                return new AdminUserListReadResult
                {
                    IsSuccess = true,
                    SessionId = adminSession.SessionId,
                    Summary = data.Item1,
                    Users = data.Item2
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return new AdminUserListReadResult
                {
                    IsSuccess = false,
                    ErrorMessage = err.UserMessage,
                    SessionId = adminSession.SessionId
                };
            }
        }

        public async Task<AdminUserDetailReadResult> GetUserDetailAsync(
            int targetUserId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (targetUserId <= 0)
            {
                return new AdminUserDetailReadResult
                {
                    IsSuccess = false,
                    NotFound = true,
                    ErrorMessage = "Geçersiz kullanıcı kimliği."
                };
            }

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new AdminUserDetailReadResult
                {
                    IsSuccess = false,
                    SessionInvalidated = invalidated,
                    AccessDenied = denied,
                    ErrorMessage = guardError
                };
            }

            SessionContext adminSession = _sessionManager.CurrentSession;

            try
            {
                AdminUserDetailModel detail = await _repository
                    .GetUserDetailAsync(adminSession.UserId, targetUserId, cancellationToken)
                    .ConfigureAwait(false);

                if (!_sessionManager.IsSessionActive(adminSession))
                {
                    return new AdminUserDetailReadResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Oturumunuz sonlandırıldığı için kullanıcı detayı gösterilmedi."
                    };
                }

                if (detail == null)
                {
                    return new AdminUserDetailReadResult
                    {
                        IsSuccess = false,
                        NotFound = true,
                        ErrorMessage = "Kullanıcı bulunamadı.",
                        SessionId = adminSession.SessionId
                    };
                }

                return new AdminUserDetailReadResult
                {
                    IsSuccess = true,
                    SessionId = adminSession.SessionId,
                    Detail = detail
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return new AdminUserDetailReadResult
                {
                    IsSuccess = false,
                    ErrorMessage = err.UserMessage,
                    SessionId = adminSession.SessionId
                };
            }
        }

        public async Task<AdminUserMutationResult> CreateUserAsync(
            AdminCreateUserRequest request,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (request == null)
            {
                return new AdminUserMutationResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Kullanıcı bilgileri geçersiz."
                };
            }

            string cleanFirst, cleanLast, cleanEmail, normalizedPhone;
            string validationError = request.ValidateAndNormalize(out cleanFirst, out cleanLast, out cleanEmail, out normalizedPhone);
            if (validationError != null)
            {
                return new AdminUserMutationResult
                {
                    IsSuccess = false,
                    ErrorMessage = validationError
                };
            }

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new AdminUserMutationResult
                {
                    IsSuccess = false,
                    SessionInvalidated = invalidated,
                    AccessDenied = denied,
                    ErrorMessage = guardError
                };
            }

            SessionContext adminSession = _sessionManager.CurrentSession;

            try
            {
                // PBKDF2-HMAC-SHA256 600.000 iterasyon hash hesaplaması UI thread dışında
                string passwordHash = await Task.Run(() => _passwordHasher.HashPassword(request.Password)).ConfigureAwait(false);
                cancellationToken.ThrowIfCancellationRequested();

                int newUserId = await _repository.CreateUserAsync(
                    adminSession.UserId,
                    cleanFirst,
                    cleanLast,
                    cleanEmail,
                    normalizedPhone,
                    request.Role,
                    request.Status,
                    passwordHash,
                    cancellationToken).ConfigureAwait(false);

                return new AdminUserMutationResult
                {
                    IsSuccess = true,
                    SessionId = adminSession.SessionId,
                    AffectedUserId = newUserId
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return new AdminUserMutationResult
                {
                    IsSuccess = false,
                    ErrorMessage = err.UserMessage,
                    SessionId = adminSession.SessionId
                };
            }
        }

        public async Task<AdminUserMutationResult> UpdateUserAsync(
            AdminUpdateUserRequest request,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (request == null)
            {
                return new AdminUserMutationResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Güncelleme bilgileri geçersiz."
                };
            }

            string cleanFirst, cleanLast, cleanEmail, normalizedPhone;
            string validationError = request.ValidateAndNormalize(out cleanFirst, out cleanLast, out cleanEmail, out normalizedPhone);
            if (validationError != null)
            {
                return new AdminUserMutationResult
                {
                    IsSuccess = false,
                    ErrorMessage = validationError
                };
            }

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new AdminUserMutationResult
                {
                    IsSuccess = false,
                    SessionInvalidated = invalidated,
                    AccessDenied = denied,
                    ErrorMessage = guardError
                };
            }

            SessionContext adminSession = _sessionManager.CurrentSession;

            try
            {
                bool updated = await _repository.UpdateUserProfileByAdminAsync(
                    adminSession.UserId,
                    request.TargetUserId,
                    cleanFirst,
                    cleanLast,
                    cleanEmail,
                    normalizedPhone,
                    cancellationToken).ConfigureAwait(false);

                if (!updated)
                {
                    return new AdminUserMutationResult
                    {
                        IsSuccess = false,
                        ErrorMessage = "Güncellenecek kullanıcı bulunamadı.",
                        SessionId = adminSession.SessionId
                    };
                }

                // Yönetici kendi bilgilerini güncellediyse üst başlık oturumunu senkronize et
                if (request.TargetUserId == adminSession.UserId)
                {
                    _sessionManager.RefreshCurrentSessionProfile(adminSession.SessionId, cleanFirst, cleanLast, cleanEmail);
                }

                return new AdminUserMutationResult
                {
                    IsSuccess = true,
                    SessionId = adminSession.SessionId,
                    AffectedUserId = request.TargetUserId
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return new AdminUserMutationResult
                {
                    IsSuccess = false,
                    ErrorMessage = err.UserMessage,
                    SessionId = adminSession.SessionId
                };
            }
        }

        public async Task<AdminUserMutationResult> ChangeRoleAsync(
            int targetUserId,
            UserRole newRole,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (targetUserId <= 0)
            {
                return new AdminUserMutationResult { IsSuccess = false, ErrorMessage = "Geçersiz kullanıcı kimliği." };
            }

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new AdminUserMutationResult
                {
                    IsSuccess = false,
                    SessionInvalidated = invalidated,
                    AccessDenied = denied,
                    ErrorMessage = guardError
                };
            }

            SessionContext adminSession = _sessionManager.CurrentSession;
            if (targetUserId == adminSession.UserId)
            {
                return new AdminUserMutationResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Yönetici kendi hesabının rolünü değiştiremez.",
                    SessionId = adminSession.SessionId
                };
            }

            try
            {
                await _repository.ChangeUserRoleAsync(adminSession.UserId, targetUserId, newRole, cancellationToken).ConfigureAwait(false);
                return new AdminUserMutationResult
                {
                    IsSuccess = true,
                    SessionId = adminSession.SessionId,
                    AffectedUserId = targetUserId
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return new AdminUserMutationResult
                {
                    IsSuccess = false,
                    ErrorMessage = err.UserMessage,
                    SessionId = adminSession.SessionId
                };
            }
        }

        public async Task<AdminUserMutationResult> ChangeStatusAsync(
            int targetUserId,
            UserStatus newStatus,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (targetUserId <= 0)
            {
                return new AdminUserMutationResult { IsSuccess = false, ErrorMessage = "Geçersiz kullanıcı kimliği." };
            }

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new AdminUserMutationResult
                {
                    IsSuccess = false,
                    SessionInvalidated = invalidated,
                    AccessDenied = denied,
                    ErrorMessage = guardError
                };
            }

            SessionContext adminSession = _sessionManager.CurrentSession;
            if (targetUserId == adminSession.UserId && newStatus == UserStatus.Inactive)
            {
                return new AdminUserMutationResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Yönetici kendi hesabını pasifleştiremez.",
                    SessionId = adminSession.SessionId
                };
            }

            try
            {
                await _repository.ChangeUserStatusAsync(adminSession.UserId, targetUserId, newStatus, cancellationToken).ConfigureAwait(false);
                return new AdminUserMutationResult
                {
                    IsSuccess = true,
                    SessionId = adminSession.SessionId,
                    AffectedUserId = targetUserId
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return new AdminUserMutationResult
                {
                    IsSuccess = false,
                    ErrorMessage = err.UserMessage,
                    SessionId = adminSession.SessionId
                };
            }
        }

        public async Task<AdminUserMutationResult> DeleteUserAsync(
            int targetUserId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (targetUserId <= 0)
            {
                return new AdminUserMutationResult { IsSuccess = false, ErrorMessage = "Geçersiz kullanıcı kimliği." };
            }

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new AdminUserMutationResult
                {
                    IsSuccess = false,
                    SessionInvalidated = invalidated,
                    AccessDenied = denied,
                    ErrorMessage = guardError
                };
            }

            SessionContext adminSession = _sessionManager.CurrentSession;
            if (targetUserId == adminSession.UserId)
            {
                return new AdminUserMutationResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Yönetici kendi hesabını silemez.",
                    SessionId = adminSession.SessionId
                };
            }

            try
            {
                await _repository.DeleteUserAsync(adminSession.UserId, targetUserId, cancellationToken).ConfigureAwait(false);
                return new AdminUserMutationResult
                {
                    IsSuccess = true,
                    SessionId = adminSession.SessionId,
                    AffectedUserId = targetUserId
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return new AdminUserMutationResult
                {
                    IsSuccess = false,
                    ErrorMessage = err.UserMessage,
                    SessionId = adminSession.SessionId
                };
            }
        }

        private async Task<bool> TryValidateActiveAdminAsync(CancellationToken cancellationToken)
        {
            SessionContext session = _sessionManager.CurrentSession;
            if (session == null || !session.IsAuthenticated || session.UserId <= 0 || !session.IsAdmin)
            {
                return false;
            }

            try
            {
                SessionContext verified = _sessionManager.RequireAdminSession();
                UserRoleStatusSnapshot snapshot = await _authService
                    .ValidateCurrentSessionAsync(cancellationToken)
                    .ConfigureAwait(false);

                if (snapshot == null ||
                    snapshot.Status != UserStatus.Active ||
                    snapshot.Role != UserRole.Admin ||
                    !_sessionManager.IsSessionActive(verified))
                {
                    _sessionManager.EndSession();
                    return false;
                }

                return true;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }
        }

        private void ResolveGuardFailure(out bool sessionInvalidated, out bool accessDenied, out string message)
        {
            SessionContext current = _sessionManager.CurrentSession;
            if (current != null && current.IsAuthenticated && !current.IsAdmin)
            {
                sessionInvalidated = false;
                accessDenied = true;
                message = "Bu işlem yalnızca yönetici (Admin) yetkisine sahip oturumlar tarafından gerçekleştirilebilir.";
                return;
            }

            sessionInvalidated = true;
            accessDenied = true;
            message = "Yönetici oturumunuz geçersiz hale geldi. Lütfen tekrar giriş yapın.";
        }
    }
}
