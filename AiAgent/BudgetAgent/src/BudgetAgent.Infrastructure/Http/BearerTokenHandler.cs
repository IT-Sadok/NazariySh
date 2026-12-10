using System.Net.Http.Headers;
using BudgetAgent.Application.Common;

namespace BudgetAgent.Infrastructure.Http;

internal sealed class BearerTokenHandler(IAccessTokenProvider tokenProvider) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenProvider.GetCallerToken());

        return base.SendAsync(request, cancellationToken);
    }
}
