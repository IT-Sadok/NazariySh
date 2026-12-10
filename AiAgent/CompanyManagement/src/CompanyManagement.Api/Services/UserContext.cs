using CompanyManagement.Application.Interfaces;
using CompanyManagement.Common.Auth;
using CompanyManagement.Common.Exceptions;
using System.Security.Claims;

namespace CompanyManagement.Api.Services;

public class UserContext(IHttpContextAccessor httpContextAccessor) : IUserContext
{
    private ClaimsPrincipal Principal =>
        httpContextAccessor.HttpContext?.User ?? throw new UnauthorizedException("No authenticated user.");

    public Guid UserId => Principal.GetUserId();

    public bool HasAllClientsAccess => Principal.IsInRole(AuthRoles.SystemAgent);
}
