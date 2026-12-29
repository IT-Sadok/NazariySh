namespace BudgetAgent.Infrastructure.Mcp.ToolResultNormalizer;

internal interface IToolResultNormalizer
{
    NormalizedToolResult Normalize(object? result);
}
