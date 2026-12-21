using CompanyManagement.Application.Features.Auth.Commands.RefreshToken;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Models.Auth;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Application.Tests.Abstractions;
using CompanyManagement.Common.Auth;
using CompanyManagement.Common.Exceptions;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Tests.Features.Auth;

public class RefreshTokenCommandHandlerTests : AuthHandlerTestBase
{
    private const string ValidToken = "valid-token";
    private const string ExpiredToken = "expired-token";
    private const string RevokedToken = "revoked-token";
    private const string AccessToken = "access-token";

    private readonly IAuthTokenService _authTokenService = Substitute.For<IAuthTokenService>();
    private readonly IRefreshTokenRepository _refreshTokenRepository = Substitute.For<IRefreshTokenRepository>();

    [Fact]
    public async Task HandleAsync_Should_RevokeStoredTokenAndIssueReplacement_When_TokenIsValid()
    {
        var user = await CreateUserAsync();
        var stored = StoreRefreshToken(CreateRefreshToken(user.Id, ValidToken));
        var expected = new LoginResponse(
            AccessToken,
            Clock.GetUtcNow().UtcDateTime,
            new AuthUserResponse(user.Id, user.DisplayName, Email, [AuthRoles.User]));
        _authTokenService
            .IssueAsync(Arg.Any<User>(), Arg.Any<RefreshToken?>(), Arg.Any<CancellationToken>())
            .Returns(expected);

        var response = await CreateHandler().HandleAsync(new RefreshTokenCommand(), CancellationToken.None);

        response.ShouldBe(expected);
        stored.RevokedAt.ShouldBe(Clock.GetUtcNow().UtcDateTime);
        await _authTokenService.Received(1).IssueAsync(
            Arg.Is<User>(u => u.Id == user.Id),
            stored,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_Should_ThrowUnauthorized_When_RefreshCookieIsMissing()
    {
        await Should.ThrowAsync<UnauthorizedException>(
            () => CreateHandler().HandleAsync(new RefreshTokenCommand(), CancellationToken.None));

        await AssertNoTokensIssuedAsync();
    }

    [Fact]
    public async Task HandleAsync_Should_ThrowUnauthorized_When_TokenIsUnknown()
    {
        Cookies.GetCookie(AuthCookies.RefreshToken).Returns(ValidToken);

        await Should.ThrowAsync<UnauthorizedException>(
            () => CreateHandler().HandleAsync(new RefreshTokenCommand(), CancellationToken.None));

        await AssertNoTokensIssuedAsync();
    }

    [Fact]
    public async Task HandleAsync_Should_ThrowUnauthorizedAndRemoveCookie_When_TokenIsExpired()
    {
        var user = await CreateUserAsync();
        StoreRefreshToken(CreateRefreshToken(user.Id, ExpiredToken, expiresAt: Clock.GetUtcNow().UtcDateTime.AddMinutes(-1)));

        await Should.ThrowAsync<UnauthorizedException>(
            () => CreateHandler().HandleAsync(new RefreshTokenCommand(), CancellationToken.None));

        Cookies.Received(1).RemoveCookie(AuthCookies.RefreshToken);
        await AssertNoTokensIssuedAsync();
    }

    [Fact]
    public async Task HandleAsync_Should_RevokeAllSessionsAndRemoveCookie_When_RevokedTokenIsReused()
    {
        var user = await CreateUserAsync();
        StoreRefreshToken(CreateRefreshToken(user.Id, RevokedToken, revokedAt: Clock.GetUtcNow().UtcDateTime.AddMinutes(-1)));

        await Should.ThrowAsync<UnauthorizedException>(
            () => CreateHandler().HandleAsync(new RefreshTokenCommand(), CancellationToken.None));

        await _refreshTokenRepository.Received(1).RevokeAllForUserAsync(user.Id, Arg.Any<CancellationToken>());
        Cookies.Received(1).RemoveCookie(AuthCookies.RefreshToken);
        await AssertNoTokensIssuedAsync();
    }

    private RefreshToken StoreRefreshToken(RefreshToken token)
    {
        _refreshTokenRepository.FindByTokenAsync(token.Token, Arg.Any<CancellationToken>()).Returns(token);
        Cookies.GetCookie(AuthCookies.RefreshToken).Returns(token.Token);

        return token;
    }

    private async Task AssertNoTokensIssuedAsync()
    {
        await _authTokenService.DidNotReceiveWithAnyArgs().IssueAsync(default!, default, default);
    }

    private RefreshTokenCommandHandler CreateHandler()
    {
        return new RefreshTokenCommandHandler(
            UserManager,
            _refreshTokenRepository,
            Cookies,
            Clock,
            _authTokenService);
    }
}
