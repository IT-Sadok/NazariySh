using BudgetAgent.Api.Models;
using BudgetAgent.Application.Models.Agent;

namespace BudgetAgent.Api.Mapping;

public static class AgentRunResultMappings
{
    public static ChatResponse ToResponse(this AgentRunResult result)
    {
        return new ChatResponse(
            result.RunId,
            result.Outcome,
            result.Answer,
            result.Grounded,
            result.UngroundedFigures,
            result.Proposal,
            result.Usage,
            result.ToolCalls.Select(c => c.IsError ? $"{c.Name} (error)" : c.Name).ToList(),
            result.LatencyMs);
    }
}
