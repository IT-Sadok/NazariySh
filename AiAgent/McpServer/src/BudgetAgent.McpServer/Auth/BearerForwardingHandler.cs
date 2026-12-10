using System.Net.Http.Headers;

namespace BudgetAgent.McpServer.Auth;

public class BearerForwardingHandler(IHttpContextAccessor httpContextAccessor) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var header = httpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();

        if (AuthenticationHeaderValue.TryParse(header, out var authorization))
        {
            request.Headers.Authorization = authorization;
        }

        return base.SendAsync(request, cancellationToken);
    }
}
