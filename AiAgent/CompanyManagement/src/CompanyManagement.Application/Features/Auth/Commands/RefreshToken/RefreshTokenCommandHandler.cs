using CompanyManagement.Common.Messaging;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Models.Auth;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Common.Exceptions;
using CompanyManagement.Common.Time;
using CompanyManagement.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace CompanyManagement.Application.Features.Auth.Commands.RefreshToken;

internal sealed class RefreshTokenCommandHandler(
    UserManager<User> userManager,
    IRefreshTokenRepository refreshTokenRepository,
    ICookieService cookieService,
    ITimeProvider clock,
    IAuthTokenService authTokenService) : ICommandHandler<RefreshTokenCommand, LoginResponse>
{
    private const string InvalidRefreshTokenMessage = "Invalid refresh token.";

    public async Task<LoginResponse> HandleAsync(RefreshTokenCommand command, CancellationToken cancellationToken)
    {
        var incoming = cookieService.GetCookie(AuthCookies.RefreshToken);

        if (string.IsNullOrEmpty(incoming))
        {
            throw new UnauthorizedException("Refresh token is required.");
        }

        var stored = await refreshTokenRepository.FindByTokenAsync(incoming, cancellationToken)
            ?? throw new UnauthorizedException(InvalidRefreshTokenMessage);

        if (stored.IsRevoked)
        {
            await refreshTokenRepository.RevokeAllForUserAsync(stored.UserId, cancellationToken);
            cookieService.RemoveCookie(AuthCookies.RefreshToken);

            throw new UnauthorizedException("Refresh token re-use detected. All sessions revoked.");
        }

        var now = clock.UtcNow.UtcDateTime;

        if (now >= stored.ExpiresAt)
        {
            cookieService.RemoveCookie(AuthCookies.RefreshToken);
            throw new UnauthorizedException("Refresh token expired.");
        }

        var user = await userManager.FindByIdAsync(stored.UserId.ToString())
            ?? throw new UnauthorizedException("User not found.");

        if (await userManager.IsLockedOutAsync(user))
        {
            throw new UnauthorizedException(InvalidRefreshTokenMessage);
        }

        stored.RevokedAt = now;

        return await authTokenService.IssueAsync(user, stored, cancellationToken);
    }
}
