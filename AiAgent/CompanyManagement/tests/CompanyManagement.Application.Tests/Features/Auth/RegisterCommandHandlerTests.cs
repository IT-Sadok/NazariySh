using CompanyManagement.Application.Features.Auth.Commands.Register;
using CompanyManagement.Application.Models.Auth;
using CompanyManagement.Application.Tests.Abstractions;
using CompanyManagement.Common.Auth;
using CompanyManagement.Common.Exceptions;
using CompanyManagement.Infrastructure.Repositories;

namespace CompanyManagement.Application.Tests.Features.Auth;

public class RegisterCommandHandlerTests : AuthHandlerTestBase
{
    [Fact]
    public async Task HandleAsync_Should_CreateUserInUserRole_When_EmailIsNew()
    {
        await EnsureRoleAsync(AuthRoles.User);

        var response = await CreateHandler().HandleAsync(
            new RegisterCommand(new RegisterRequest(DisplayName, Email, Password)),
            CancellationToken.None);

        response.Email.ShouldBe(Email);
        response.Name.ShouldBe(DisplayName);
        response.Roles.ShouldBe([AuthRoles.User]);

        var user = await UserManager.FindByEmailAsync(Email);
        user.ShouldNotBeNull();
        (await UserManager.IsInRoleAsync(user, AuthRoles.User)).ShouldBeTrue();
        (await UserManager.CheckPasswordAsync(user, Password)).ShouldBeTrue();
    }

    [Fact]
    public async Task HandleAsync_Should_ThrowConflict_When_EmailIsAlreadyRegistered()
    {
        await CreateUserAsync();

        await Should.ThrowAsync<ConflictException>(
            () => CreateHandler().HandleAsync(new RegisterCommand(new RegisterRequest(DisplayName, Email, Password)), CancellationToken.None));
    }

    private RegisterCommandHandler CreateHandler()
    {
        return new RegisterCommandHandler(UserManager, new UnitOfWork(DbContext));
    }
}
