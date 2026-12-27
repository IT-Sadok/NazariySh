using BudgetAgent.Domain.Enums;
using Microsoft.Extensions.AI;

namespace BudgetAgent.Application.Agent;

internal sealed class AgentOutcomeResolver : IAgentOutcomeResolver
{
    public AgentRunOutcome Resolve(ChatResponse response)
    {
        ArgumentNullException.ThrowIfNull(response);

        if (response.FinishReason == ChatFinishReason.ContentFilter)
        {
            return AgentRunOutcome.Refused;
        }

        var endedOnToolCall = response.Messages.LastOrDefault()?.Contents.OfType<FunctionCallContent>().Any() == true;
        if (endedOnToolCall || string.IsNullOrWhiteSpace(response.Text))
        {
            return AgentRunOutcome.LoopLimitReached;
        }

        return AgentRunOutcome.Answered;
    }
}
