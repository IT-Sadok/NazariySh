using System.Security.Claims;
using CompanyManagement.Common.Exceptions;
using Microsoft.AspNetCore.Http;

namespace CompanyManagement.Common.Auth;

public class UserContext(IHttpContextAccessor httpContextAccessor) : IUserContext
{
    public Guid UserId => GetPrincipal().GetUserId();

    public bool HasAllClientsAccess => IsInRole(AuthRoles.SystemAgent);

    public bool IsInRole(string role)
    {
        return GetPrincipal().IsInRole(role);
    }

    private ClaimsPrincipal GetPrincipal()
    {
        return httpContextAccessor.HttpContext?.User
            ?? throw new UnauthorizedException("No authenticated user.");
    }
}
