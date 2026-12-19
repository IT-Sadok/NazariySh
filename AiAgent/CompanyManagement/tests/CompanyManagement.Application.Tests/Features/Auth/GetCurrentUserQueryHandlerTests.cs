using CompanyManagement.Application.Features.Auth.Queries.GetCurrentUser;
using CompanyManagement.Application.Tests.Abstractions;
using CompanyManagement.Common.Auth;
using CompanyManagement.Common.Exceptions;

namespace CompanyManagement.Application.Tests.Features.Auth;

public class GetCurrentUserQueryHandlerTests : AuthHandlerTestBase
{
    private readonly IUserContext _userContext = Substitute.For<IUserContext>();

    [Fact]
    public async Task HandleAsync_Should_ReturnUserWithRoles_When_UserExists()
    {
        var user = await CreateUserAsync(role: AuthRoles.SystemAgent);
        _userContext.UserId.Returns(user.Id);

        var response = await CreateHandler().HandleAsync(new GetCurrentUserQuery(), CancellationToken.None);

        response.Id.ShouldBe(user.Id);
        response.Email.ShouldBe(Email);
        response.Name.ShouldBe(DisplayName);
        response.Roles.ShouldBe([AuthRoles.SystemAgent]);
    }

    [Fact]
    public async Task HandleAsync_Should_ThrowNotFound_When_UserDoesNotExist()
    {
        _userContext.UserId.Returns(Guid.NewGuid());

        await Should.ThrowAsync<NotFoundException>(
            () => CreateHandler().HandleAsync(new GetCurrentUserQuery(), CancellationToken.None));
    }

    private GetCurrentUserQueryHandler CreateHandler()
    {
        return new GetCurrentUserQueryHandler(UserManager, _userContext);
    }
}
