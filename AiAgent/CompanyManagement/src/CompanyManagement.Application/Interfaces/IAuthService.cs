using CompanyManagement.Application.DTOs.Auth;

namespace CompanyManagement.Application.Interfaces;

public interface IAuthService
{
    Task<AuthUserResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken);

    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);

    Task<LoginResponse> RefreshAsync(CancellationToken cancellationToken);

    Task LogoutAsync(CancellationToken cancellationToken);

    Task<AuthUserResponse> GetCurrentUserAsync(CancellationToken cancellationToken);
}
