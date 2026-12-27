using BudgetAgent.Application.Common;
using CompanyManagement.Common.Exceptions;
using Microsoft.Net.Http.Headers;

namespace BudgetAgent.Api.Services;

internal sealed class AccessTokenProvider(IHttpContextAccessor httpContextAccessor) : IAccessTokenProvider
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
}
