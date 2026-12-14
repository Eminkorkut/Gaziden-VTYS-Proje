using System;
using Gaziden_VTYS_Proje.Models;

namespace Gaziden_VTYS_Proje.Models.Auth
{
    public enum AuthTargetRoute
    {
        None = 0,
        UserWorkspace = 1,
        AdminWorkspace = 2
    }

    /// <summary>
    /// Yalnızca veri erişimi ve authentication servisi içinde kullanılan dahili kullanıcı kaydıdır.
    /// PasswordHash hiçbir zaman UI modellerine veya SessionContext'e aktarılmaz.
    /// </summary>
    internal sealed class AuthUserRecord
    {
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public UserRole Role { get; set; }
        public UserStatus Status { get; set; }
        public string PasswordHash { get; set; }
    }

    public sealed class UserRoleStatusSnapshot
    {
        public int UserId { get; set; }
        public UserRole Role { get; set; }
        public UserStatus Status { get; set; }
    }

    public sealed class LoginResult
    {
        public bool IsSuccess { get; private set; }
        public string ErrorMessage { get; private set; }
        public SessionContext Session { get; private set; }
        public AuthTargetRoute TargetRoute { get; private set; }

        private LoginResult(bool isSuccess, string errorMessage, SessionContext session, AuthTargetRoute targetRoute)
        {
            IsSuccess = isSuccess;
            ErrorMessage = errorMessage;
            Session = session;
            TargetRoute = targetRoute;
        }

        public static LoginResult Success(SessionContext session)
        {
            if (session == null)
            {
                throw new ArgumentNullException("session");
            }

            AuthTargetRoute route = session.IsAdmin
                ? AuthTargetRoute.AdminWorkspace
                : AuthTargetRoute.UserWorkspace;

            return new LoginResult(true, null, session, route);
        }

        public static LoginResult Failure(string errorMessage)
        {
            return new LoginResult(false, errorMessage ?? "Giriş başarısız.", null, AuthTargetRoute.None);
        }
    }

    public sealed class RegisterRequest
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
    }

    public sealed class RegisterResult
    {
        public bool IsSuccess { get; private set; }
        public int UserId { get; private set; }
        public string ErrorMessage { get; private set; }

        private RegisterResult(bool isSuccess, int userId, string errorMessage)
        {
            IsSuccess = isSuccess;
            UserId = userId;
            ErrorMessage = errorMessage;
        }

        public static RegisterResult Success(int userId)
        {
            return new RegisterResult(true, userId, null);
        }

        public static RegisterResult Failure(string errorMessage)
        {
            return new RegisterResult(false, 0, errorMessage ?? "Kayıt işlemi tamamlanamadı.");
        }
    }

    public sealed class ChangePasswordResult
    {
        public bool IsSuccess { get; private set; }
        public string ErrorMessage { get; private set; }

        private ChangePasswordResult(bool isSuccess, string errorMessage)
        {
            IsSuccess = isSuccess;
            ErrorMessage = errorMessage;
        }

        public static ChangePasswordResult Success()
        {
            return new ChangePasswordResult(true, null);
        }

        public static ChangePasswordResult Failure(string errorMessage)
        {
            return new ChangePasswordResult(false, errorMessage ?? "Parola değiştirilemedi.");
        }
    }
}
