using System.Security.Claims;
using CompanyManagement.Common.Exceptions;

namespace CompanyManagement.Common.Auth;

public static class ClaimsPrincipalExtensions
{
    public static Guid? GetUserIdOrDefault(this ClaimsPrincipal principal)
    {
        var value = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return Guid.TryParse(value, out var id) ? id : null;
    }

    public static Guid GetUserId(this ClaimsPrincipal principal)
    {
        return principal.GetUserIdOrDefault()
            ?? throw new UnauthorizedException("User id claim is missing.");
    }
}
