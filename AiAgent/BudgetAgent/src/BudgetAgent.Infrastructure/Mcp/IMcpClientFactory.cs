using ModelContextProtocol.Client;

namespace BudgetAgent.Infrastructure.Mcp;

public interface IMcpClientFactory
{
    Task<McpClient> CreateAsync(CancellationToken cancellationToken);
}
