using BudgetAgent.Application.Agent;
using BudgetAgent.Infrastructure.Mcp.Tools;
using BudgetAgent.Infrastructure.Mcp.ToolResultNormalizer;
using Microsoft.Extensions.AI;

namespace BudgetAgent.Infrastructure.Mcp;

internal sealed class McpToolbox(IMcpClientFactory clientFactory, IToolResultNormalizer normalizer) : IAgentToolbox
{
    public async Task<IAgentToolSession> OpenAsync(CancellationToken cancellationToken)
    {
        var client = await clientFactory.CreateAsync(cancellationToken);

        try
        {
            var tools = await client.ListToolsAsync(cancellationToken: cancellationToken);
            return new McpToolSession(client, tools.Select(tool => (AITool)new NormalizingMcpTool(tool, normalizer)).ToList());
        }
        catch
        {
            await client.DisposeAsync();
            throw;
        }
    }
}
