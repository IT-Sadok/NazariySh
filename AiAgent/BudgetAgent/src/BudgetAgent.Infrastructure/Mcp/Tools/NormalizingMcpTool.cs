using BudgetAgent.Application.Agent.Constants;
using BudgetAgent.Infrastructure.Mcp.ToolResultNormalizer;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;

namespace BudgetAgent.Infrastructure.Mcp.Tools;

internal sealed class NormalizingMcpTool(McpClientTool innerTool, IToolResultNormalizer normalizer) : DelegatingAIFunction(innerTool)
{
    protected override async ValueTask<object?> InvokeCoreAsync(AIFunctionArguments arguments, CancellationToken cancellationToken)
    {
        var result = normalizer.Normalize(await base.InvokeCoreAsync(arguments, cancellationToken));

        return result.IsError ? ToolResultMarkers.ErrorPrefix + result.Text : result.Text;
    }
}
