using CompanyManagement.Application.Features.Auth.Commands.Logout;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Models.Auth;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Common.Auth;

namespace CompanyManagement.Application.Tests.Features.Auth;

public class LogoutCommandHandlerTests
{
    private readonly IUserContext _userContext = Substitute.For<IUserContext>();
    private readonly IRefreshTokenRepository _refreshTokenRepository = Substitute.For<IRefreshTokenRepository>();
    private readonly ICookieService _cookies = Substitute.For<ICookieService>();

    [Fact]
    public async Task HandleAsync_Should_RevokeAllUserTokensAndRemoveCookie()
    {
        var userId = Guid.NewGuid();
        _userContext.UserId.Returns(userId);

        await CreateHandler().HandleAsync(new LogoutCommand(), CancellationToken.None);

        await _refreshTokenRepository.Received(1).RevokeAllForUserAsync(userId, Arg.Any<CancellationToken>());
        _cookies.Received(1).RemoveCookie(AuthCookies.RefreshToken);
    }

    private LogoutCommandHandler CreateHandler()
    {
        return new LogoutCommandHandler(_userContext, _refreshTokenRepository, _cookies);
    }
}
