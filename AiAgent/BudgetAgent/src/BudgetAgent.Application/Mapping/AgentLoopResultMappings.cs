using BudgetAgent.Application.Agent.Models;
using BudgetAgent.Application.Models.Chat;

namespace BudgetAgent.Application.Mapping;

public static class AgentLoopResultMappings
{
    public static ChatMessageResponse ToResponse(this AgentLoopResult result, RunUsage usage)
    {
        return new ChatMessageResponse(
            result.Answer,
            result.Outcome,
            usage,
            result.ToolCalls.Select(call => call.ToResponse()).ToList());
    }
}
