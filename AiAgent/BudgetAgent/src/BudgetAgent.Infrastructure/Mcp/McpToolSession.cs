using BudgetAgent.Application.Agent;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;

namespace BudgetAgent.Infrastructure.Mcp;

internal sealed class McpToolSession(McpClient client, IReadOnlyList<AITool> tools) : IAgentToolSession
{
    public IReadOnlyList<AITool> Tools { get; } = tools;

    public async ValueTask DisposeAsync()
    {
        await client.DisposeAsync();
    }
}
