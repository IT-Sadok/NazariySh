using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Mapping;
using CompanyManagement.Application.Models.Auth;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace CompanyManagement.Application.Services;

public class AuthTokenService(
    UserManager<User> userManager,
    ITokenProvider tokenProvider,
    IRefreshTokenRepository refreshTokenRepository,
    IUnitOfWork unitOfWork,
    ICookieService cookieService) : IAuthTokenService
{
    public async Task<LoginResponse> IssueAsync(User user, RefreshToken? replacedToken, CancellationToken cancellationToken)
    {
        var roles = await userManager.GetRolesAsync(user);
        var accessToken = tokenProvider.GenerateAccessToken(user, roles);
        var refreshToken = tokenProvider.GenerateRefreshToken();

        if (replacedToken is not null)
        {
            replacedToken.ReplacedByToken = refreshToken.Value;
        }

        refreshTokenRepository.Add(new RefreshToken
        {
            UserId = user.Id,
            Token = refreshToken.Value,
            ExpiresAt = refreshToken.ExpiresAt
        });

        await unitOfWork.SaveChangesAsync(cancellationToken);

        cookieService.SetCookie(AuthCookies.RefreshToken, refreshToken.Value, refreshToken.ExpiresAt);

        return new LoginResponse(accessToken.Value, accessToken.ExpiresAt, user.ToResponse(roles));
    }
}
