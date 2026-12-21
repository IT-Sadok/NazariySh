using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Models.Auth;
using CompanyManagement.Application.Services;
using CompanyManagement.Application.Tests.Abstractions;
using CompanyManagement.Common.Auth;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Application.Tests.Services;

public class AuthTokenServiceTests : AuthHandlerTestBase
{
    private const string AccessTokenValue = "access-token";
    private const string RefreshTokenValue = "new-refresh-token";
    private const string ReplacedTokenValue = "replaced-token";

    private readonly ITokenProvider _tokenProvider = Substitute.For<ITokenProvider>();
    private readonly RefreshTokenModel _refreshToken;

    public AuthTokenServiceTests()
    {
        var now = Clock.GetUtcNow().UtcDateTime;
        var accessToken = new AccessTokenModel(AccessTokenValue, now.AddMinutes(30));
        _refreshToken = new RefreshTokenModel(RefreshTokenValue, now.AddDays(7));

        _tokenProvider.GenerateAccessToken(Arg.Any<User>(), Arg.Any<IEnumerable<string>>()).Returns(accessToken);
        _tokenProvider.GenerateRefreshToken().Returns(_refreshToken);
    }

    [Fact]
    public async Task IssueAsync_Should_ReturnAccessTokenStoreRefreshTokenAndSetCookie()
    {
        var user = await CreateUserAsync();

        var response = await CreateService().IssueAsync(user, replacedToken: null, CancellationToken.None);

        response.AccessToken.ShouldBe(AccessTokenValue);
        response.User.Id.ShouldBe(user.Id);
        response.User.Roles.ShouldBe([AuthRoles.User]);

        _tokenProvider.Received(1).GenerateAccessToken(
            Arg.Is<User>(u => u.Id == user.Id),
            Arg.Is<IEnumerable<string>>(roles => roles.SequenceEqual(new[] { AuthRoles.User })));

        Cookies.Received(1).SetCookie(AuthCookies.RefreshToken, RefreshTokenValue, _refreshToken.ExpiresAt);

        var stored = await DbContext.RefreshTokens.AsNoTracking().SingleAsync();
        stored.Token.ShouldBe(RefreshTokenValue);
        stored.UserId.ShouldBe(user.Id);
        stored.IsRevoked.ShouldBeFalse();
    }

    [Fact]
    public async Task IssueAsync_Should_LinkReplacedTokenToNewOne_When_ReplacedTokenIsProvided()
    {
        var user = await CreateUserAsync();
        var replaced = CreateRefreshToken(user.Id, ReplacedTokenValue);
        await SeedAsync(replaced);
        DbContext.Attach(replaced);

        await CreateService().IssueAsync(user, replaced, CancellationToken.None);

        (await DbContext.RefreshTokens.AsNoTracking().SingleAsync(t => t.Token == ReplacedTokenValue))
            .ReplacedByToken.ShouldBe(RefreshTokenValue);
    }

    private AuthTokenService CreateService()
    {
        return new AuthTokenService(UserManager, _tokenProvider, RefreshTokenRepository, new UnitOfWork(DbContext), Cookies);
    }
}
