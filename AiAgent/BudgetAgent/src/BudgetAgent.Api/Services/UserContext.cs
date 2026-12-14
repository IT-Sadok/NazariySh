using BudgetAgent.Api.Models;
using BudgetAgent.Application.Common;
using CompanyManagement.Common.Exceptions;

namespace BudgetAgent.Api.Services;

public class UserContext(IHttpContextAccessor httpContextAccessor) : IUserContext
{
    public string UserId
    {
        get
        {
            var value = httpContextAccessor.HttpContext?.Request.Headers[RequestHeaders.UserId].ToString();

            return string.IsNullOrWhiteSpace(value)
                ? throw new UnauthorizedException($"The {RequestHeaders.UserId} header is required.")
                : value;
        }
    }
}
