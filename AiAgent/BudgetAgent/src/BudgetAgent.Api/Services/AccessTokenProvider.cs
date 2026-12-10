using BudgetAgent.Application.Common;
using CompanyManagement.Common.Exceptions;
using Microsoft.Net.Http.Headers;

namespace BudgetAgent.Api.Services;

public class AccessTokenProvider(
    IHttpContextAccessor httpContextAccessor,
    ISystemTokenProvider systemTokenProvider) : IAccessTokenProvider
{
    private const string BearerPrefix = "Bearer ";

    public string GetCallerToken()
    {
        var header = httpContextAccessor.HttpContext?.Request.Headers[HeaderNames.Authorization].ToString();

        if (string.IsNullOrWhiteSpace(header) || !header.StartsWith(BearerPrefix, StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedException("A bearer token is required.");
        }

        return header[BearerPrefix.Length..].Trim();
    }

    public async Task<string> GetTokenAsync(string userId, CancellationToken cancellationToken)
    {
        if (userId == SystemUser.Id)
        {
            return await systemTokenProvider.GetTokenAsync(cancellationToken);
        }

        return GetCallerToken();
    }
}
