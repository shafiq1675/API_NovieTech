using NovieTech.API.Core.DTOs.Auth;

namespace NovieTech.API.Core.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(Core.DTOs.Auth.LoginRequest request, CancellationToken cancellationToken = default);
        Task<RefreshTokenResponse> RefreshTokenAsync(Core.DTOs.Auth.RefreshTokenRequest request, CancellationToken cancellationToken = default);
        Task<bool> LogoutAsync(int userId, CancellationToken cancellationToken = default);
        Task<UserDto> RegisterUserAsync(Core.DTOs.Auth.RegisterUserRequest request, CancellationToken cancellationToken = default);
    }
}
