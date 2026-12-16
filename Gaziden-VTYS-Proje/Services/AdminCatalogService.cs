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
    /// Yönetici taşıt kataloğu (marka ve model) yönetimi için merkezi servis katmanı.
    /// Her işlemde RequireAdminSession, canlı ValidateCurrentSessionAsync ve SessionId koruması uygular.
    /// </summary>
    public sealed class AdminCatalogService
    {
        private readonly AdminCatalogRepository _repository;
        private readonly SessionManager _sessionManager;
        private readonly IAuthService _authService;

        public AdminCatalogService(
            AdminCatalogRepository repository,
            SessionManager sessionManager,
            IAuthService authService)
        {
            if (repository == null) throw new ArgumentNullException("repository");
            if (sessionManager == null) throw new ArgumentNullException("sessionManager");
            if (authService == null) throw new ArgumentNullException("authService");

            _repository = repository;
            _sessionManager = sessionManager;
            _authService = authService;
        }

        public async Task<AdminCatalogSnapshotReadResult> GetCatalogSnapshotAsync(
            AdminBrandFilterCriteria brandFilter = null,
            AdminModelFilterCriteria modelFilter = null,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new AdminCatalogSnapshotReadResult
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
                AdminCatalogSnapshotReadResult snapshot = await _repository
                    .GetCatalogSnapshotAsync(adminSession.UserId, brandFilter, modelFilter, cancellationToken)
                    .ConfigureAwait(false);

                if (!_sessionManager.IsSessionActive(adminSession))
                {
                    return new AdminCatalogSnapshotReadResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Oturumunuz sonlandırıldığı için katalog verileri ekrana yansıtılmadı."
                    };
                }

                snapshot.SessionId = adminSession.SessionId;
                return snapshot;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return new AdminCatalogSnapshotReadResult
                {
                    IsSuccess = false,
                    AccessDenied = err.Category == DatabaseErrorCategory.InsufficientPrivilege,
                    ErrorMessage = err.UserMessage,
                    SessionId = adminSession.SessionId
                };
            }
        }

        public async Task<AdminBrandReadResult> GetBrandByIdAsync(
            int brandId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (brandId <= 0)
            {
                return new AdminBrandReadResult { IsSuccess = false, NotFound = true, ErrorMessage = "Geçersiz marka numarası." };
            }

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new AdminBrandReadResult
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
                VehicleBrandModel brand = await _repository.GetBrandByIdAsync(adminSession.UserId, brandId, cancellationToken).ConfigureAwait(false);
                if (!_sessionManager.IsSessionActive(adminSession))
                {
                    return new AdminBrandReadResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Oturumunuz sonlandırıldığı için marka bilgisi yüklenmedi."
                    };
                }

                if (brand == null)
                {
                    return new AdminBrandReadResult
                    {
                        IsSuccess = false,
                        NotFound = true,
                        ErrorMessage = "Marka kaydı bulunamadı.",
                        SessionId = adminSession.SessionId
                    };
                }

                return new AdminBrandReadResult
                {
                    IsSuccess = true,
                    Brand = brand,
                    SessionId = adminSession.SessionId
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
                return new AdminBrandReadResult
                {
                    IsSuccess = false,
                    AccessDenied = err.Category == DatabaseErrorCategory.InsufficientPrivilege,
                    ErrorMessage = err.UserMessage,
                    SessionId = adminSession.SessionId
                };
            }
        }

        public async Task<AdminModelEditContextReadResult> GetModelEditContextAsync(
            int? modelId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new AdminModelEditContextReadResult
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
                Tuple<VehicleModelEntry, List<VehicleBrandModel>, long> ctx = await _repository
                    .GetModelEditContextAsync(adminSession.UserId, modelId, cancellationToken)
                    .ConfigureAwait(false);

                if (!_sessionManager.IsSessionActive(adminSession))
                {
                    return new AdminModelEditContextReadResult
                    {
                        IsSuccess = false,
                        SessionInvalidated = true,
                        ErrorMessage = "Oturumunuz sonlandırıldığı için model düzenleme bilgileri yüklenmedi."
                    };
                }

                if (modelId.HasValue && ctx.Item1 == null)
                {
                    return new AdminModelEditContextReadResult
                    {
                        IsSuccess = false,
                        NotFound = true,
                        ErrorMessage = "Düzenlenecek model kaydı bulunamadı.",
                        SessionId = adminSession.SessionId
                    };
                }

                return new AdminModelEditContextReadResult
                {
                    IsSuccess = true,
                    Model = ctx.Item1,
                    AvailableBrands = ctx.Item2,
                    VehicleUsageCount = ctx.Item3,
                    SessionId = adminSession.SessionId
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
                return new AdminModelEditContextReadResult
                {
                    IsSuccess = false,
                    AccessDenied = err.Category == DatabaseErrorCategory.InsufficientPrivilege,
                    ErrorMessage = err.UserMessage,
                    SessionId = adminSession.SessionId
                };
            }
        }

        public async Task<AdminBrandMutationResult> CreateBrandAsync(
            string name,
            bool isActive,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            string nameError = ValidateCatalogName(name, "Marka");
            if (nameError != null)
            {
                return new AdminBrandMutationResult { IsSuccess = false, ErrorMessage = nameError };
            }

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new AdminBrandMutationResult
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
                VehicleBrandModel created = await _repository
                    .CreateBrandAsync(adminSession.UserId, name, isActive, cancellationToken)
                    .ConfigureAwait(false);

                return new AdminBrandMutationResult
                {
                    IsSuccess = true,
                    Brand = created,
                    SessionId = adminSession.SessionId
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                return BuildBrandFailure(ex, adminSession.SessionId);
            }
        }

        public async Task<AdminBrandMutationResult> UpdateBrandNameAsync(
            int brandId,
            string name,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (brandId <= 0)
            {
                return new AdminBrandMutationResult { IsSuccess = false, ErrorMessage = "Geçersiz marka numarası." };
            }

            string nameError = ValidateCatalogName(name, "Marka");
            if (nameError != null)
            {
                return new AdminBrandMutationResult { IsSuccess = false, ErrorMessage = nameError };
            }

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new AdminBrandMutationResult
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
                VehicleBrandModel updated = await _repository
                    .UpdateBrandNameAsync(adminSession.UserId, brandId, name, cancellationToken)
                    .ConfigureAwait(false);

                if (updated == null)
                {
                    return new AdminBrandMutationResult
                    {
                        IsSuccess = false,
                        ErrorMessage = "Güncellenecek marka bulunamadı.",
                        SessionId = adminSession.SessionId
                    };
                }

                return new AdminBrandMutationResult
                {
                    IsSuccess = true,
                    Brand = updated,
                    SessionId = adminSession.SessionId
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                return BuildBrandFailure(ex, adminSession.SessionId);
            }
        }

        public async Task<AdminBrandMutationResult> SetBrandActiveAsync(
            int brandId,
            bool isActive,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (brandId <= 0)
            {
                return new AdminBrandMutationResult { IsSuccess = false, ErrorMessage = "Geçersiz marka numarası." };
            }

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new AdminBrandMutationResult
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
                VehicleBrandModel updated = await _repository
                    .SetBrandActiveAsync(adminSession.UserId, brandId, isActive, cancellationToken)
                    .ConfigureAwait(false);

                if (updated == null)
                {
                    return new AdminBrandMutationResult
                    {
                        IsSuccess = false,
                        ErrorMessage = "Marka kaydı bulunamadı.",
                        SessionId = adminSession.SessionId
                    };
                }

                return new AdminBrandMutationResult
                {
                    IsSuccess = true,
                    Brand = updated,
                    SessionId = adminSession.SessionId
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                return BuildBrandFailure(ex, adminSession.SessionId);
            }
        }

        public async Task<AdminBrandMutationResult> DeleteBrandAsync(
            int brandId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (brandId <= 0)
            {
                return new AdminBrandMutationResult { IsSuccess = false, ErrorMessage = "Geçersiz marka numarası." };
            }

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new AdminBrandMutationResult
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
                bool deleted = await _repository
                    .DeleteBrandAsync(adminSession.UserId, brandId, cancellationToken)
                    .ConfigureAwait(false);

                if (!deleted)
                {
                    return new AdminBrandMutationResult
                    {
                        IsSuccess = false,
                        ErrorMessage = "Silinecek marka bulunamadı.",
                        SessionId = adminSession.SessionId
                    };
                }

                return new AdminBrandMutationResult
                {
                    IsSuccess = true,
                    SessionId = adminSession.SessionId
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                return BuildBrandFailure(ex, adminSession.SessionId);
            }
        }

        public async Task<AdminModelMutationResult> CreateModelAsync(
            int brandId,
            string name,
            bool isActive,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (brandId <= 0)
            {
                return new AdminModelMutationResult { IsSuccess = false, ErrorMessage = "Lütfen geçerli bir marka seçin." };
            }

            string nameError = ValidateCatalogName(name, "Model");
            if (nameError != null)
            {
                return new AdminModelMutationResult { IsSuccess = false, ErrorMessage = nameError };
            }

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new AdminModelMutationResult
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
                VehicleModelEntry created = await _repository
                    .CreateModelAsync(adminSession.UserId, brandId, name, isActive, cancellationToken)
                    .ConfigureAwait(false);

                return new AdminModelMutationResult
                {
                    IsSuccess = true,
                    Model = created,
                    SessionId = adminSession.SessionId
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (InvalidOperationException invEx)
            {
                return new AdminModelMutationResult
                {
                    IsSuccess = false,
                    ErrorMessage = invEx.Message,
                    SessionId = adminSession.SessionId
                };
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                return BuildModelFailure(ex, adminSession.SessionId);
            }
        }

        public async Task<AdminModelMutationResult> UpdateModelAsync(
            int modelId,
            int brandId,
            string name,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (modelId <= 0)
            {
                return new AdminModelMutationResult { IsSuccess = false, ErrorMessage = "Geçersiz model numarası." };
            }

            if (brandId <= 0)
            {
                return new AdminModelMutationResult { IsSuccess = false, ErrorMessage = "Lütfen geçerli bir marka seçin." };
            }

            string nameError = ValidateCatalogName(name, "Model");
            if (nameError != null)
            {
                return new AdminModelMutationResult { IsSuccess = false, ErrorMessage = nameError };
            }

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new AdminModelMutationResult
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
                VehicleModelEntry updated = await _repository
                    .UpdateModelAsync(adminSession.UserId, modelId, brandId, name, cancellationToken)
                    .ConfigureAwait(false);

                if (updated == null)
                {
                    return new AdminModelMutationResult
                    {
                        IsSuccess = false,
                        ErrorMessage = "Güncellenecek model bulunamadı.",
                        SessionId = adminSession.SessionId
                    };
                }

                return new AdminModelMutationResult
                {
                    IsSuccess = true,
                    Model = updated,
                    SessionId = adminSession.SessionId
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (InvalidOperationException invEx)
            {
                return new AdminModelMutationResult
                {
                    IsSuccess = false,
                    ErrorMessage = invEx.Message,
                    SessionId = adminSession.SessionId
                };
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                return BuildModelFailure(ex, adminSession.SessionId);
            }
        }

        public async Task<AdminModelMutationResult> SetModelActiveAsync(
            int modelId,
            bool isActive,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (modelId <= 0)
            {
                return new AdminModelMutationResult { IsSuccess = false, ErrorMessage = "Geçersiz model numarası." };
            }

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new AdminModelMutationResult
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
                VehicleModelEntry updated = await _repository
                    .SetModelActiveAsync(adminSession.UserId, modelId, isActive, cancellationToken)
                    .ConfigureAwait(false);

                if (updated == null)
                {
                    return new AdminModelMutationResult
                    {
                        IsSuccess = false,
                        ErrorMessage = "Model kaydı bulunamadı.",
                        SessionId = adminSession.SessionId
                    };
                }

                return new AdminModelMutationResult
                {
                    IsSuccess = true,
                    Model = updated,
                    SessionId = adminSession.SessionId
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                return BuildModelFailure(ex, adminSession.SessionId);
            }
        }

        public async Task<AdminModelMutationResult> DeleteModelAsync(
            int modelId,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (modelId <= 0)
            {
                return new AdminModelMutationResult { IsSuccess = false, ErrorMessage = "Geçersiz model numarası." };
            }

            bool invalidated;
            bool denied;
            string guardError;
            if (!await TryValidateActiveAdminAsync(cancellationToken).ConfigureAwait(false))
            {
                ResolveGuardFailure(out invalidated, out denied, out guardError);
                return new AdminModelMutationResult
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
                bool deleted = await _repository
                    .DeleteModelAsync(adminSession.UserId, modelId, cancellationToken)
                    .ConfigureAwait(false);

                if (!deleted)
                {
                    return new AdminModelMutationResult
                    {
                        IsSuccess = false,
                        ErrorMessage = "Silinecek model bulunamadı.",
                        SessionId = adminSession.SessionId
                    };
                }

                return new AdminModelMutationResult
                {
                    IsSuccess = true,
                    SessionId = adminSession.SessionId
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested) throw new OperationCanceledException(cancellationToken);
                return BuildModelFailure(ex, adminSession.SessionId);
            }
        }

        public static string ValidateCatalogName(string rawName, string entityLabel)
        {
            string clean = (rawName ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(clean))
            {
                return entityLabel + " adı boş bırakılamaz.";
            }

            if (clean.Length < 2 || clean.Length > 100)
            {
                return entityLabel + " adı 2 ile 100 karakter arasında olmalıdır.";
            }

            return null;
        }

        private async Task<bool> TryValidateActiveAdminAsync(CancellationToken cancellationToken)
        {
            SessionContext adminSession;
            try
            {
                adminSession = _sessionManager.RequireAdminSession();
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }

            UserRoleStatusSnapshot liveState = await _authService.ValidateCurrentSessionAsync(cancellationToken).ConfigureAwait(false);
            if (liveState == null ||
                liveState.Status != UserStatus.Active ||
                liveState.Role != UserRole.Admin ||
                !_sessionManager.IsSessionActive(adminSession))
            {
                return false;
            }

            return true;
        }

        private void ResolveGuardFailure(out bool sessionInvalidated, out bool accessDenied, out string errorMessage)
        {
            SessionContext current = _sessionManager.CurrentSession;
            if (current != null && current.IsAuthenticated && current.Role != UserRole.Admin)
            {
                sessionInvalidated = false;
                accessDenied = true;
                errorMessage = "Bu işlem yalnızca aktif yönetici hesapları için yetkilendirilmiştir.";
                return;
            }

            sessionInvalidated = true;
            accessDenied = false;
            errorMessage = "Yönetici oturumunuz artık geçerli değil. Lütfen tekrar giriş yapın.";
        }

        private static AdminBrandMutationResult BuildBrandFailure(Exception ex, Guid sessionId)
        {
            DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
            bool uncertain = err.Category == DatabaseErrorCategory.ConnectionFailure ||
                             err.Category == DatabaseErrorCategory.Timeout ||
                             err.Category == DatabaseErrorCategory.UserCancelled;

            return new AdminBrandMutationResult
            {
                IsSuccess = false,
                SessionId = sessionId,
                AccessDenied = err.Category == DatabaseErrorCategory.InsufficientPrivilege,
                IsDuplicate = err.Category == DatabaseErrorCategory.UniqueViolation,
                IsForeignKeyRestricted = err.Category == DatabaseErrorCategory.ForeignKeyViolation || err.Category == DatabaseErrorCategory.RestrictViolation,
                IsCommitOutcomeUncertain = uncertain,
                ErrorMessage = uncertain
                    ? err.UserMessage + " İşlem sunucuda tamamlanmış olabileceğinden lütfen katalog listesini yenileyerek kontrol edin."
                    : err.UserMessage
            };
        }

        private static AdminModelMutationResult BuildModelFailure(Exception ex, Guid sessionId)
        {
            DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
            bool uncertain = err.Category == DatabaseErrorCategory.ConnectionFailure ||
                             err.Category == DatabaseErrorCategory.Timeout ||
                             err.Category == DatabaseErrorCategory.UserCancelled;

            return new AdminModelMutationResult
            {
                IsSuccess = false,
                SessionId = sessionId,
                AccessDenied = err.Category == DatabaseErrorCategory.InsufficientPrivilege,
                IsDuplicate = err.Category == DatabaseErrorCategory.UniqueViolation,
                IsForeignKeyRestricted = err.Category == DatabaseErrorCategory.ForeignKeyViolation || err.Category == DatabaseErrorCategory.RestrictViolation,
                IsBrandChangeBlocked = err.Category == DatabaseErrorCategory.BusinessRuleViolation &&
                                       err.UserMessage != null &&
                                       err.UserMessage.IndexOf("markası değiştirilemez", StringComparison.OrdinalIgnoreCase) >= 0,
                IsCommitOutcomeUncertain = uncertain,
                ErrorMessage = uncertain
                    ? err.UserMessage + " İşlem sunucuda tamamlanmış olabileceğinden lütfen katalog listesini yenileyerek kontrol edin."
                    : err.UserMessage
            };
        }
    }
}
