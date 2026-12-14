using System.Threading;
using System.Threading.Tasks;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.Models.Auth;

namespace Gaziden_VTYS_Proje.Services
{
    public interface IAuthService
    {
        SessionContext CurrentSession { get; }

        Task<LoginResult> LoginAsync(
            string email,
            string password,
            CancellationToken cancellationToken = default(CancellationToken));

        Task<RegisterResult> RegisterAsync(
            RegisterRequest request,
            CancellationToken cancellationToken = default(CancellationToken));

        Task<ChangePasswordResult> ChangePasswordAsync(
            string currentPassword,
            string newPassword,
            string confirmNewPassword,
            CancellationToken cancellationToken = default(CancellationToken));

        Task<UserRoleStatusSnapshot> ValidateCurrentSessionAsync(
            CancellationToken cancellationToken = default(CancellationToken));

        void Logout();
    }
}
