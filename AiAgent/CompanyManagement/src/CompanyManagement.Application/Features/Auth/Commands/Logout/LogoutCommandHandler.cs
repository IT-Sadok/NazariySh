using CompanyManagement.Common.Messaging;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Models.Auth;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Common.Auth;

namespace CompanyManagement.Application.Features.Auth.Commands.Logout;

internal sealed class LogoutCommandHandler(
    IUserContext userContext,
    IRefreshTokenRepository refreshTokenRepository,
    ICookieService cookieService) : ICommandHandler<LogoutCommand>
{
    public async Task HandleAsync(LogoutCommand command, CancellationToken cancellationToken)
    {
        await refreshTokenRepository.RevokeAllForUserAsync(userContext.UserId, cancellationToken);

        cookieService.RemoveCookie(AuthCookies.RefreshToken);
    }
}
