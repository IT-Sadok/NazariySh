using BudgetAgent.Application.Common;
using CompanyManagement.Common.Auth;
using CompanyManagement.Common.Exceptions;

namespace BudgetAgent.Api.Services;

public class UserContext(IHttpContextAccessor httpContextAccessor) : IUserContext
{
    public string UserId
    {
        get
        {
            var id = httpContextAccessor.HttpContext?.User.GetUserIdOrDefault()
                ?? throw new UnauthorizedException("No authenticated user.");

            return id.ToString();
        }
    }
}
