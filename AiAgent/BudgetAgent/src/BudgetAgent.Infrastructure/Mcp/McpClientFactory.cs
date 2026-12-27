using BudgetAgent.Application.Common;
using BudgetAgent.Domain.Options;
using BudgetAgent.Infrastructure.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ModelContextProtocol.Client;

namespace BudgetAgent.Infrastructure.Mcp;

internal sealed class McpClientFactory(
    IHttpClientFactory httpClientFactory,
    IOptions<ServicesOptions> services,
    IAccessTokenProvider tokenProvider,
    ILoggerFactory loggerFactory) : IMcpClientFactory
{
    private const string ClientName = "budget-agent";

    public async Task<McpClient> CreateAsync(CancellationToken cancellationToken)
    {
        var token = tokenProvider.GetCallerToken();

        var transport = new HttpClientTransport(
            new HttpClientTransportOptions
            {
                Endpoint = new Uri(services.Value.McpServer),
                Name = ClientName,
                TransportMode = HttpTransportMode.StreamableHttp,
                AdditionalHeaders = new Dictionary<string, string> { ["Authorization"] = $"Bearer {token}" }
            },
            httpClientFactory.CreateClient(HttpClientNames.Mcp),
            loggerFactory,
            ownsHttpClient: true);

        return await McpClient.CreateAsync(transport, loggerFactory: loggerFactory, cancellationToken: cancellationToken);
    }
}
