using BudgetAgent.Application.Common;
using BudgetAgent.Infrastructure.Http;
using BudgetAgent.Infrastructure.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ModelContextProtocol.Client;

namespace BudgetAgent.Infrastructure.Mcp;

public class McpClientFactory(
    IHttpClientFactory httpClientFactory,
    IOptions<ServicesOptions> services,
    IAccessTokenProvider tokenProvider,
    ILoggerFactory loggerFactory) : IMcpClientFactory
{
    public async Task<McpClient> CreateAsync(string userId, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        var token = await tokenProvider.GetTokenAsync(userId, cancellationToken);

        var transport = new HttpClientTransport(
            new HttpClientTransportOptions
            {
                Endpoint = new Uri(services.Value.McpServer),
                Name = "budget-agent-mcp",
                TransportMode = HttpTransportMode.StreamableHttp,
                AdditionalHeaders = new Dictionary<string, string> { ["Authorization"] = $"Bearer {token}" }
            },
            httpClientFactory.CreateClient(HttpClientNames.Mcp),
            loggerFactory,
            ownsHttpClient: true);

        return await McpClient.CreateAsync(transport, loggerFactory: loggerFactory, cancellationToken: cancellationToken);
    }
}
