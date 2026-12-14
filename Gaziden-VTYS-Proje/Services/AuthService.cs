using System;
using System.Threading;
using System.Threading.Tasks;
using Gaziden_VTYS_Proje.Data.Postgres;
using Gaziden_VTYS_Proje.Helpers;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.Models.Auth;
using Gaziden_VTYS_Proje.Security;

namespace Gaziden_VTYS_Proje.Services
{
    /// <summary>
    /// Gerçek PostgreSQL tabanlı kullanıcı girişi, kayıt, parola değişikliği ve oturum doğrulama servisi.
    /// CPU yoğun PBKDF2-HMAC-SHA256 işlemlerini Task.Run ile UI thread dışına taşır.
    /// </summary>
    public sealed class AuthService : IAuthService
    {
        private const string GenericInvalidCredentialsMessage = "E-posta adresi veya şifre hatalı.";

        // Kullanıcı bulunamadığında hesap tespiti zamanlama farkını azaltmak için geçerli biçimli dummy PBKDF2-SHA256 hash
        private const string DummyTimingHash =
            "pbkdf2-sha256$600000$AAAAAAAAAAAAAAAAAAAAAA==$AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=";

        private readonly AuthRepository _authRepository;
        private readonly PasswordHasher _passwordHasher;
        private readonly SessionManager _sessionManager;
        private int _loginInProgress;

        public SessionContext CurrentSession
        {
            get { return _sessionManager.CurrentSession; }
        }

        public AuthService(
            AuthRepository authRepository,
            PasswordHasher passwordHasher,
            SessionManager sessionManager)
        {
            if (authRepository == null) throw new ArgumentNullException("authRepository");
            if (passwordHasher == null) throw new ArgumentNullException("passwordHasher");
            if (sessionManager == null) throw new ArgumentNullException("sessionManager");

            _authRepository = authRepository;
            _passwordHasher = passwordHasher;
            _sessionManager = sessionManager;
        }

        public async Task<LoginResult> LoginAsync(
            string email,
            string password,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            string cleanEmail = (email ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(cleanEmail) && string.IsNullOrEmpty(password))
            {
                return LoginResult.Failure("Lütfen e-posta adresinizi ve şifrenizi girin.");
            }

            if (string.IsNullOrWhiteSpace(cleanEmail))
            {
                return LoginResult.Failure("Lütfen e-posta adresinizi girin.");
            }

            if (!UserValidationHelper.IsValidEmail(cleanEmail))
            {
                return LoginResult.Failure("Lütfen geçerli bir e-posta adresi girin.");
            }

            // Parolaya Trim uygulanmaz; yalnızca boş/null kontrol edilir
            if (string.IsNullOrEmpty(password))
            {
                return LoginResult.Failure("Lütfen şifrenizi girin.");
            }

            if (Interlocked.CompareExchange(ref _loginInProgress, 1, 0) != 0)
            {
                return LoginResult.Failure("Devam eden bir giriş işlemi var. Lütfen bekleyin.");
            }

            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                AuthUserRecord user = await _authRepository.GetByEmailAsync(cleanEmail, cancellationToken).ConfigureAwait(false);

                if (user == null)
                {
                    // Kullanıcı bulunamadığında zamanlama farkını azaltmak için dummy doğrulama
                    await Task.Run(() => _passwordHasher.VerifyPassword(password, DummyTimingHash)).ConfigureAwait(false);
                    cancellationToken.ThrowIfCancellationRequested();
                    return LoginResult.Failure(GenericInvalidCredentialsMessage);
                }

                // Parola doğrulaması (seed placeholder ve bozuk hash formatları false döner; hesap durumu öncesinde açıklanmaz)
                bool isValidPassword = await Task.Run(() => _passwordHasher.VerifyPassword(password, user.PasswordHash)).ConfigureAwait(false);
                cancellationToken.ThrowIfCancellationRequested();

                if (!isValidPassword)
                {
                    return LoginResult.Failure(GenericInvalidCredentialsMessage);
                }

                // Parola doğrulandıktan sonra güncel rol ve durum kontrolü
                UserRoleStatusSnapshot freshState = await _authRepository
                    .GetCurrentRoleAndStatusAsync(user.UserId, cancellationToken)
                    .ConfigureAwait(false);

                if (freshState == null)
                {
                    return LoginResult.Failure(GenericInvalidCredentialsMessage);
                }

                if (freshState.Status != UserStatus.Active)
                {
                    return LoginResult.Failure("Hesabınız pasif durumdadır. Lütfen yönetici ile iletişime geçin.");
                }

                SessionContext session = _sessionManager.StartAuthenticatedSession(
                    user.UserId,
                    user.FirstName,
                    user.LastName,
                    user.Email,
                    freshState.Role);

                return LoginResult.Success(session);
            }
            catch (OperationCanceledException)
            {
                return LoginResult.Failure("Giriş işlemi iptal edildi.");
            }
            catch (Exception ex)
            {
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return LoginResult.Failure(err.UserMessage);
            }
            finally
            {
                Interlocked.Exchange(ref _loginInProgress, 0);
            }
        }

        public async Task<RegisterResult> RegisterAsync(
            RegisterRequest request,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (request == null)
            {
                return RegisterResult.Failure("Kayıt bilgileri geçersiz.");
            }

            string firstName = (request.FirstName ?? string.Empty).Trim();
            string lastName = (request.LastName ?? string.Empty).Trim();
            string email = (request.Email ?? string.Empty).Trim();
            string phoneRaw = (request.Phone ?? string.Empty).Trim();
            string password = request.Password;
            string confirmPassword = request.ConfirmPassword;

            if (!UserValidationHelper.IsValidPersonName(firstName))
            {
                return RegisterResult.Failure("Ad yalnızca harf, boşluk, tire veya kesme işareti içermelidir (en fazla 50 karakter).");
            }

            if (!UserValidationHelper.IsValidPersonName(lastName))
            {
                return RegisterResult.Failure("Soyad yalnızca harf, boşluk, tire veya kesme işareti içermelidir (en fazla 50 karakter).");
            }

            if (!UserValidationHelper.IsValidEmail(email))
            {
                return RegisterResult.Failure("Lütfen geçerli bir e-posta adresi girin (en fazla 254 karakter).");
            }

            if (!UserValidationHelper.IsValidTurkishPhone(phoneRaw))
            {
                return RegisterResult.Failure("Lütfen geçerli bir Türkiye telefon numarası girin (05XX..., 5XX... veya +905XX...).");
            }

            string passwordError = UserValidationHelper.ValidatePassword(password);
            if (passwordError != null)
            {
                return RegisterResult.Failure(passwordError);
            }

            if (!string.Equals(password, confirmPassword, StringComparison.Ordinal))
            {
                return RegisterResult.Failure("Şifreler birbiriyle eşleşmiyor. Lütfen kontrol edin.");
            }

            string normalizedPhone = UserValidationHelper.NormalizeTurkishPhone(phoneRaw);

            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                string passwordHash = await Task.Run(() => _passwordHasher.HashPassword(password)).ConfigureAwait(false);
                cancellationToken.ThrowIfCancellationRequested();

                // Nihai benzersizlik güvencesi PostgreSQL uidx_users_email_lower UNIQUE kısıtıdır
                int newUserId = await _authRepository.CreateStandardUserAsync(
                    firstName,
                    lastName,
                    email,
                    normalizedPhone,
                    passwordHash,
                    cancellationToken).ConfigureAwait(false);

                return RegisterResult.Success(newUserId);
            }
            catch (OperationCanceledException)
            {
                return RegisterResult.Failure("Kayıt işlemi iptal edildi.");
            }
            catch (Exception ex)
            {
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return RegisterResult.Failure(err.UserMessage);
            }
        }

        public async Task<ChangePasswordResult> ChangePasswordAsync(
            string currentPassword,
            string newPassword,
            string confirmNewPassword,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            SessionContext session;
            try
            {
                session = _sessionManager.RequireAuthenticatedSession();
            }
            catch (UnauthorizedAccessException ex)
            {
                return ChangePasswordResult.Failure(ex.Message);
            }

            if (string.IsNullOrEmpty(currentPassword))
            {
                return ChangePasswordResult.Failure("Lütfen mevcut şifrenizi girin.");
            }

            string newPasswordError = UserValidationHelper.ValidatePassword(newPassword);
            if (newPasswordError != null)
            {
                return ChangePasswordResult.Failure(newPasswordError);
            }

            if (!string.Equals(newPassword, confirmNewPassword, StringComparison.Ordinal))
            {
                return ChangePasswordResult.Failure("Yeni şifre ve şifre tekrarı birbiriyle eşleşmiyor.");
            }

            if (string.Equals(currentPassword, newPassword, StringComparison.Ordinal))
            {
                return ChangePasswordResult.Failure("Yeni şifre mevcut şifrenizden farklı olmalıdır.");
            }

            try
            {
                AuthUserRecord userState = await _authRepository
                    .GetPasswordStateByUserIdAsync(session.UserId, cancellationToken)
                    .ConfigureAwait(false);

                if (userState == null || userState.Status != UserStatus.Active)
                {
                    _sessionManager.EndSession();
                    return ChangePasswordResult.Failure("Hesabınız aktif değil. Oturum sonlandırıldı.");
                }

                bool currentValid = await Task.Run(() => _passwordHasher.VerifyPassword(currentPassword, userState.PasswordHash)).ConfigureAwait(false);
                cancellationToken.ThrowIfCancellationRequested();

                if (!currentValid)
                {
                    return ChangePasswordResult.Failure("Mevcut şifreniz hatalı.");
                }

                string newHash = await Task.Run(() => _passwordHasher.HashPassword(newPassword)).ConfigureAwait(false);
                cancellationToken.ThrowIfCancellationRequested();

                bool updated = await _authRepository.UpdatePasswordHashAtomicAsync(
                    session.UserId,
                    userState.PasswordHash,
                    newHash,
                    cancellationToken).ConfigureAwait(false);

                if (!updated)
                {
                    return ChangePasswordResult.Failure("Parola başka bir oturumda değiştirilmiş veya hesap durumu güncellenmiş. Lütfen tekrar deneyin.");
                }

                return ChangePasswordResult.Success();
            }
            catch (OperationCanceledException)
            {
                return ChangePasswordResult.Failure("Parola değiştirme işlemi iptal edildi.");
            }
            catch (Exception ex)
            {
                DatabaseErrorInfo err = PostgresErrorTranslator.Translate(ex);
                return ChangePasswordResult.Failure(err.UserMessage);
            }
        }

        public async Task<UserRoleStatusSnapshot> ValidateCurrentSessionAsync(
            CancellationToken cancellationToken = default(CancellationToken))
        {
            SessionContext session = _sessionManager.RequireAuthenticatedSession();
            UserRoleStatusSnapshot snapshot = await _authRepository
                .GetCurrentRoleAndStatusAsync(session.UserId, cancellationToken)
                .ConfigureAwait(false);

            if (snapshot == null || snapshot.Status != UserStatus.Active)
            {
                _sessionManager.EndSession();
                throw new UnauthorizedAccessException("Oturumunuz artık geçerli değil veya hesabınız pasifleştirilmiş.");
            }

            return snapshot;
        }

        public void Logout()
        {
            _sessionManager.EndSession();
        }
    }
}
