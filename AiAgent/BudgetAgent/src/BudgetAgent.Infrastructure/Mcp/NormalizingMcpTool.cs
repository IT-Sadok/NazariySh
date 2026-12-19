using BudgetAgent.Application.Agent.Constants;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;

namespace BudgetAgent.Infrastructure.Mcp;

internal sealed class NormalizingMcpTool(McpClientTool inner) : DelegatingAIFunction(inner)
{
    protected override async ValueTask<object?> InvokeCoreAsync(AIFunctionArguments arguments, CancellationToken cancellationToken)
    {
        var result = await base.InvokeCoreAsync(arguments, cancellationToken);
        var text = ToolResultText.Normalize(result, out var isError);

        // The model still reads the tool's own error text; the marker lets the agent loop flag the call as failed.
        return isError ? ToolResultMarkers.ErrorPrefix + text : text;
    }
}
