using CompanyManagement.Common.Messaging;
using CompanyManagement.Application.Mapping;
using CompanyManagement.Application.Models.Auth;
using CompanyManagement.Common.Auth;
using CompanyManagement.Common.Exceptions;
using CompanyManagement.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace CompanyManagement.Application.Features.Auth.Queries.GetCurrentUser;

internal sealed class GetCurrentUserQueryHandler(UserManager<User> userManager, IUserContext userContext)
    : IQueryHandler<GetCurrentUserQuery, AuthUserResponse>
{
    public async Task<AuthUserResponse> HandleAsync(GetCurrentUserQuery query, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(userContext.UserId.ToString())
            ?? throw new NotFoundException("User not found.");

        var roles = await userManager.GetRolesAsync(user);

        return user.ToResponse(roles);
    }
}
