using CompanyManagement.Application.Interfaces;
using CompanyManagement.Common.Exceptions;
using CompanyManagement.Common.Identity;

namespace CompanyManagement.Api.Services;

public class UserContext(IHttpContextAccessor httpContextAccessor) : IUserContext
{
    public const string SystemUserId = "system-agent";

    public string UserId
    {
        get
        {
            var value = httpContextAccessor.HttpContext?.Request.Headers[UserHeader.Name].ToString();

            return string.IsNullOrWhiteSpace(value)
                ? throw new UnauthorizedException($"The {UserHeader.Name} header is required.")
                : value;
        }
    }

    public bool HasAllClientsAccess => UserId.Equals(SystemUserId);
}
