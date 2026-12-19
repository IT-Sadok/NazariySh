using BudgetAgent.Application.Agent;
using Microsoft.Extensions.AI;

namespace BudgetAgent.Infrastructure.Mcp;

public class McpToolbox(IMcpClientFactory clientFactory) : IAgentToolbox
{
    public async Task<IAgentToolSession> OpenAsync(string userId, CancellationToken cancellationToken)
    {
        var client = await clientFactory.CreateAsync(userId, cancellationToken);
        try
        {
            var tools = await client.ListToolsAsync(cancellationToken: cancellationToken);
            return new McpToolSession(client, tools.Select(t => (AITool)new NormalizingMcpTool(t)).ToList());
        }
        catch
        {
            await client.DisposeAsync();
            throw;
        }
    }
}
