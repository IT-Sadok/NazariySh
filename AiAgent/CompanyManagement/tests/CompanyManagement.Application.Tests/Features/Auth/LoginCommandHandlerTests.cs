using CompanyManagement.Application.Features.Auth.Commands.Login;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Models.Auth;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Application.Tests.Abstractions;
using CompanyManagement.Common.Auth;
using CompanyManagement.Common.Exceptions;
using CompanyManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore.Storage;

namespace CompanyManagement.Application.Tests.Features.Auth;

public class LoginCommandHandlerTests : AuthHandlerTestBase
{
    private const string WrongPassword = "Wrong!Pass1";
    private const string AccessToken = "access-token";

    private readonly IAuthTokenService _authTokenService = Substitute.For<IAuthTokenService>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IDbContextTransaction _transaction = Substitute.For<IDbContextTransaction>();

    public LoginCommandHandlerTests()
    {
        _unitOfWork.BeginTransactionAsync(Arg.Any<CancellationToken>()).Returns(_transaction);
    }

    [Fact]
    public async Task HandleAsync_Should_ReturnIssuedTokens_When_CredentialsAreValid()
    {
        var user = await CreateUserAsync();
        var expected = new LoginResponse(
            AccessToken,
            Clock.GetUtcNow().UtcDateTime,
            new AuthUserResponse(user.Id, user.DisplayName, Email, [AuthRoles.User]));
        _authTokenService
            .IssueAsync(Arg.Is<User>(u => u.Id == user.Id), replacedToken: null, Arg.Any<CancellationToken>())
            .Returns(expected);

        var response = await CreateHandler().HandleAsync(new LoginCommand(new LoginRequest(Email, Password)), CancellationToken.None);

        response.ShouldBe(expected);
        await _transaction.Received(1).CommitAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_Should_ThrowUnauthorizedAndCountFailure_When_PasswordIsWrong()
    {
        var user = await CreateUserAsync();

        await Should.ThrowAsync<UnauthorizedException>(
            () => CreateHandler().HandleAsync(new LoginCommand(new LoginRequest(Email, WrongPassword)), CancellationToken.None));

        (await UserManager.GetAccessFailedCountAsync(user)).ShouldBe(1);
        await AssertNoTokensIssuedAsync();
    }

    [Fact]
    public async Task HandleAsync_Should_ThrowUnauthorized_When_EmailIsUnknown()
    {
        await Should.ThrowAsync<UnauthorizedException>(
            () => CreateHandler().HandleAsync(new LoginCommand(new LoginRequest(Email, Password)), CancellationToken.None));

        await AssertNoTokensIssuedAsync();
    }

    [Fact]
    public async Task HandleAsync_Should_ThrowUnauthorized_When_UserIsLockedOutEvenWithCorrectPassword()
    {
        var user = await CreateUserAsync();
        for (var attempt = 0; attempt < MaxFailedAccessAttempts; attempt++)
        {
            await UserManager.AccessFailedAsync(user);
        }

        await Should.ThrowAsync<UnauthorizedException>(
            () => CreateHandler().HandleAsync(new LoginCommand(new LoginRequest(Email, Password)), CancellationToken.None));

        await AssertNoTokensIssuedAsync();
    }

    private async Task AssertNoTokensIssuedAsync()
    {
        await _authTokenService.DidNotReceiveWithAnyArgs().IssueAsync(default!, default, default);
        await _unitOfWork.DidNotReceiveWithAnyArgs().BeginTransactionAsync(default);
        await _transaction.DidNotReceiveWithAnyArgs().CommitAsync(default);
    }

    private LoginCommandHandler CreateHandler()
    {
        return new LoginCommandHandler(UserManager, _authTokenService, _unitOfWork);
    }
}
