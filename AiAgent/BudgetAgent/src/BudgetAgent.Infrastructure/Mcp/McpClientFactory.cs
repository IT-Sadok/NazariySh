using BudgetAgent.Infrastructure.Http;
using BudgetAgent.Infrastructure.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ModelContextProtocol.Client;

namespace BudgetAgent.Infrastructure.Mcp;

public class McpClientFactory(
    IHttpClientFactory httpClientFactory,
    IOptions<ServicesOptions> services,
    ILoggerFactory loggerFactory) : IMcpClientFactory
{
    private const string UserHeader = "X-User-Id";

    public async Task<McpClient> CreateAsync(string userId, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        var transport = new HttpClientTransport(
            new HttpClientTransportOptions
            {
                Endpoint = new Uri(services.Value.McpServer),
                Name = "budget-agent-mcp",
                TransportMode = HttpTransportMode.StreamableHttp,
                AdditionalHeaders = new Dictionary<string, string> { [UserHeader] = userId }
            },
            httpClientFactory.CreateClient(HttpClientNames.Mcp),
            loggerFactory,
            ownsHttpClient: true);

        return await McpClient.CreateAsync(transport, loggerFactory: loggerFactory, cancellationToken: cancellationToken);
    }
}
