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
    /// Standart kullanıcı profil okuma, istatistik okuma, kişisel bilgi güncelleme
    /// ve mevcut IAuthService üzerinden parola değiştirme işlemlerini yöneten merkezi servis katmanı.
    /// </summary>
    public sealed class ProfileService
    {
        private readonly ProfileRepository _profileRepository;
        private readonly SessionManager _sessionManager;
        private readonly IAuthService _authService;

        public ProfileService(
            ProfileRepository profileRepository,
            SessionManager sessionManager,
            IAuthService authService)
        {
            if (profileRepository == null)
            {
                throw new ArgumentNullException("profileRepository");
            }

            if (sessionManager == null)
            {
                throw new ArgumentNullException("sessionManager");
            }

            if (authService == null)
            {
                throw new ArgumentNullException("authService");
            }

            _profileRepository = profileRepository;
            _sessionManager = sessionManager;
            _authService = authService;
        }

        public async Task<ProfileLoadResult> GetCurrentProfileAsync(
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            SessionContext session;
            ProfileLoadResult guardFailure = await GuardStandardUserLoadAsync(cancellationToken).ConfigureAwait(false);
            if (guardFailure != null)
            {
                return guardFailure;
            }

            session = _sessionManager.CurrentSession;

            try
            {
                UserProfileModel profile = await _profileRepository
                    .GetUserProfileAsync(session.UserId, cancellationToken)
                    .ConfigureAwait(false);

                UserProfileStatistics statistics = await _profileRepository
                    .GetUserStatisticsAsync(session.UserId, cancellationToken)
                    .ConfigureAwait(false);

                if (!_sessionManager.IsSessionActive(session))
                {
                    return new ProfileLoadResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Oturumunuz sonlandırıldığı için profil bilgileri ekrana yansıtılmadı."
                    };
                }

                if (profile == null || profile.Status != UserStatus.Active || profile.Role != UserRole.User)
                {
                    _sessionManager.EndSession();
                    return new ProfileLoadResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Hesabınız artık aktif standart kullanıcı durumunda değil. Lütfen tekrar giriş yapın."
                    };
                }

                return new ProfileLoadResult
                {
                    IsSuccess = true,
                    SessionId = session.SessionId,
                    Profile = profile,
                    Statistics = statistics ?? new UserProfileStatistics { UserId = session.UserId }
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    throw new OperationCanceledException(cancellationToken);
                }

                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return new ProfileLoadResult
                {
                    IsSuccess = false,
                    ErrorMessage = err.UserMessage,
                    SessionId = session.SessionId
                };
            }
        }

        public async Task<UserProfileStatistics> GetCurrentStatisticsAsync(
            CancellationToken cancellationToken = default(CancellationToken))
        {
            ProfileLoadResult result = await GetCurrentProfileAsync(cancellationToken).ConfigureAwait(false);
            if (!result.IsSuccess)
            {
                if (result.SessionInvalidated)
                {
                    throw new UnauthorizedAccessException(result.ErrorMessage);
                }

                throw new InvalidOperationException(result.ErrorMessage);
            }

            return result.Statistics;
        }

        public async Task<ProfileUpdateResult> UpdateCurrentProfileAsync(
            ProfileUpdateRequest request,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (request == null)
            {
                return new ProfileUpdateResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Profil güncelleme bilgileri geçersiz."
                };
            }

            string cleanFirstName;
            string cleanLastName;
            string cleanEmail;
            string normalizedPhone;
            string validationError = request.ValidateAndNormalize(
                out cleanFirstName,
                out cleanLastName,
                out cleanEmail,
                out normalizedPhone);

            if (validationError != null)
            {
                return new ProfileUpdateResult
                {
                    IsSuccess = false,
                    ErrorMessage = validationError
                };
            }

            ProfileUpdateResult guardFailure = await GuardStandardUserUpdateAsync(cancellationToken).ConfigureAwait(false);
            if (guardFailure != null)
            {
                return guardFailure;
            }

            SessionContext session = _sessionManager.CurrentSession;

            try
            {
                ProfileUpdateDbResult dbResult = await _profileRepository
                    .UpdateUserProfileAsync(
                        session.UserId,
                        cleanFirstName,
                        cleanLastName,
                        cleanEmail,
                        normalizedPhone,
                        cancellationToken)
                    .ConfigureAwait(false);

                if (dbResult.IsCommitOutcomeUncertain)
                {
                    UserProfileModel authoritative = await TryReadAuthoritativeProfileAsync(session.UserId).ConfigureAwait(false);
                    if (authoritative != null && _sessionManager.IsSessionActive(session))
                    {
                        _sessionManager.RefreshCurrentSessionProfile(
                            session.SessionId,
                            authoritative.FirstName,
                            authoritative.LastName,
                            authoritative.Email);
                    }

                    return new ProfileUpdateResult
                    {
                        IsSuccess = false,
                        IsCommitOutcomeUncertain = true,
                        UpdatedProfile = authoritative,
                        SessionId = session.SessionId,
                        ErrorMessage = "Profil güncellemesinin veri tabanı sonucu doğrulanamadı. Ekran güncel duruma göre yenilendi."
                    };
                }

                if (!dbResult.Updated || dbResult.UpdatedProfile == null)
                {
                    _sessionManager.EndSession();
                    return new ProfileUpdateResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Hesabınız aktif standart kullanıcı durumunda olmadığı için profil güncellenemedi. Oturum sonlandırıldı."
                    };
                }

                SessionContext refreshed = _sessionManager.RefreshCurrentSessionProfile(
                    session.SessionId,
                    dbResult.UpdatedProfile.FirstName,
                    dbResult.UpdatedProfile.LastName,
                    dbResult.UpdatedProfile.Email);

                if (refreshed == null)
                {
                    return new ProfileUpdateResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Oturumunuz değiştiği için profil güncellemesi ekrana yansıtılmadı."
                    };
                }

                return new ProfileUpdateResult
                {
                    IsSuccess = true,
                    SessionId = refreshed.SessionId,
                    UpdatedProfile = dbResult.UpdatedProfile
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    throw new OperationCanceledException(cancellationToken);
                }

                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return new ProfileUpdateResult
                {
                    IsSuccess = false,
                    ErrorMessage = err.UserMessage,
                    SessionId = session.SessionId
                };
            }
        }

        public async Task<ProfilePasswordChangeResult> ChangeCurrentPasswordAsync(
            string currentPassword,
            string newPassword,
            string confirmNewPassword,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            SessionContext session = _sessionManager.CurrentSession;
            if (session == null || !session.IsAuthenticated || session.UserId <= 0)
            {
                return new ProfilePasswordChangeResult
                {
                    IsSuccess = false,
                    SessionInvalidated = true,
                    ErrorMessage = "Oturumunuz sona ermiş. Lütfen tekrar giriş yapın."
                };
            }

            if (session.Role != UserRole.User)
            {
                return new ProfilePasswordChangeResult
                {
                    IsSuccess = false,
                    SessionInvalidated = false,
                    ErrorMessage = "Bu profil ekranı yalnızca standart kullanıcı (User) hesapları için kullanılabilir."
                };
            }

            try
            {
                UserRoleStatusSnapshot snapshot = await _authService
                    .ValidateCurrentSessionAsync(cancellationToken)
                    .ConfigureAwait(false);

                if (snapshot == null ||
                    snapshot.Status != UserStatus.Active ||
                    snapshot.Role != UserRole.User ||
                    !_sessionManager.IsSessionActive(session))
                {
                    if (snapshot != null && snapshot.Role != UserRole.User)
                    {
                        _sessionManager.EndSession();
                    }

                    return new ProfilePasswordChangeResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Oturumunuz geçersiz hale geldi. Lütfen tekrar giriş yapın."
                    };
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (UnauthorizedAccessException ex)
            {
                return new ProfilePasswordChangeResult
                {
                    IsSuccess = false,
                    SessionInvalidated = true,
                    ErrorMessage = ex.Message
                };
            }
            catch (Exception ex)
            {
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return new ProfilePasswordChangeResult
                {
                    IsSuccess = false,
                    ErrorMessage = err.UserMessage,
                    SessionId = session.SessionId
                };
            }

            // Mevcut AuthService.ChangePasswordAsync (PBKDF2-SHA256 600.000 iterasyon + atomik CAS UPDATE) yeniden kullanılır.
            // Parolalara kesinlikle Trim uygulanmaz.
            ChangePasswordResult authResult = await _authService
                .ChangePasswordAsync(currentPassword, newPassword, confirmNewPassword, cancellationToken)
                .ConfigureAwait(false);

            bool sessionStillActive = _sessionManager.IsSessionActive(session);
            if (!sessionStillActive)
            {
                return new ProfilePasswordChangeResult
                {
                    IsSuccess = false,
                    SessionInvalidated = true,
                    ErrorMessage = authResult != null && !string.IsNullOrWhiteSpace(authResult.ErrorMessage)
                        ? authResult.ErrorMessage
                        : "Oturumunuz sonlandırıldı. Lütfen tekrar giriş yapın."
                };
            }

            if (authResult == null || !authResult.IsSuccess)
            {
                return new ProfilePasswordChangeResult
                {
                    IsSuccess = false,
                    SessionInvalidated = false,
                    ErrorMessage = authResult != null && !string.IsNullOrWhiteSpace(authResult.ErrorMessage)
                        ? authResult.ErrorMessage
                        : "Şifre değiştirilemedi.",
                    SessionId = session.SessionId
                };
            }

            return new ProfilePasswordChangeResult
            {
                IsSuccess = true,
                SessionInvalidated = false,
                SessionId = session.SessionId
            };
        }

        private async Task<ProfileLoadResult> GuardStandardUserLoadAsync(CancellationToken cancellationToken)
        {
            SessionContext session = _sessionManager.CurrentSession;
            if (session == null || !session.IsAuthenticated || session.UserId <= 0)
            {
                return new ProfileLoadResult
                {
                    IsSuccess = false,
                    SessionInvalidated = true,
                    ErrorMessage = "Oturumunuz sona ermiş. Lütfen tekrar giriş yapın."
                };
            }

            if (session.Role != UserRole.User)
            {
                return new ProfileLoadResult
                {
                    IsSuccess = false,
                    SessionInvalidated = false,
                    ErrorMessage = "Profil yönetimi yalnızca standart kullanıcı (User) oturumları için kullanılabilir."
                };
            }

            try
            {
                UserRoleStatusSnapshot snapshot = await _authService
                    .ValidateCurrentSessionAsync(cancellationToken)
                    .ConfigureAwait(false);

                if (snapshot == null ||
                    snapshot.Status != UserStatus.Active ||
                    snapshot.Role != UserRole.User ||
                    !_sessionManager.IsSessionActive(session))
                {
                    _sessionManager.EndSession();
                    return new ProfileLoadResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Oturumunuz geçersiz hale geldi. Lütfen tekrar giriş yapın."
                    };
                }

                return null;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (UnauthorizedAccessException ex)
            {
                return new ProfileLoadResult
                {
                    IsSuccess = false,
                    SessionInvalidated = true,
                    ErrorMessage = ex.Message
                };
            }
            catch (Exception ex)
            {
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return new ProfileLoadResult
                {
                    IsSuccess = false,
                    ErrorMessage = err.UserMessage,
                    SessionId = session.SessionId
                };
            }
        }

        private async Task<ProfileUpdateResult> GuardStandardUserUpdateAsync(CancellationToken cancellationToken)
        {
            SessionContext session = _sessionManager.CurrentSession;
            if (session == null || !session.IsAuthenticated || session.UserId <= 0)
            {
                return new ProfileUpdateResult
                {
                    IsSuccess = false,
                    SessionInvalidated = true,
                    ErrorMessage = "Oturumunuz sona ermiş. Lütfen tekrar giriş yapın."
                };
            }

            if (session.Role != UserRole.User)
            {
                return new ProfileUpdateResult
                {
                    IsSuccess = false,
                    SessionInvalidated = false,
                    ErrorMessage = "Profil güncelleme yalnızca standart kullanıcı (User) oturumları için kullanılabilir."
                };
            }

            try
            {
                UserRoleStatusSnapshot snapshot = await _authService
                    .ValidateCurrentSessionAsync(cancellationToken)
                    .ConfigureAwait(false);

                if (snapshot == null ||
                    snapshot.Status != UserStatus.Active ||
                    snapshot.Role != UserRole.User ||
                    !_sessionManager.IsSessionActive(session))
                {
                    _sessionManager.EndSession();
                    return new ProfileUpdateResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Oturumunuz geçersiz hale geldi. Lütfen tekrar giriş yapın."
                    };
                }

                return null;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (UnauthorizedAccessException ex)
            {
                return new ProfileUpdateResult
                {
                    IsSuccess = false,
                    SessionInvalidated = true,
                    ErrorMessage = ex.Message
                };
            }
            catch (Exception ex)
            {
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return new ProfileUpdateResult
                {
                    IsSuccess = false,
                    ErrorMessage = err.UserMessage,
                    SessionId = session.SessionId
                };
            }
        }

        private async Task<UserProfileModel> TryReadAuthoritativeProfileAsync(int userId)
        {
            try
            {
                return await _profileRepository
                    .GetUserProfileAsync(userId, CancellationToken.None)
                    .ConfigureAwait(false);
            }
            catch
            {
                return null;
            }
        }
    }
}
