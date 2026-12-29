using BudgetAgent.Domain.Enums;
using BudgetAgent.Domain.Options;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;

namespace BudgetAgent.Application.Agent.Services;

internal sealed class AgentOutcomeResolver(IOptions<AgentOptions> agentOptions) : IAgentOutcomeResolver
{
    public AgentRunOutcome Resolve(ChatResponse response)
    {
        ArgumentNullException.ThrowIfNull(response);

        if (response.FinishReason == ChatFinishReason.ContentFilter)
        {
            return AgentRunOutcome.Refused;
        }

        if (UsedAllIterations(response) || EndedOnToolCall(response) || string.IsNullOrWhiteSpace(response.Text))
        {
            return AgentRunOutcome.LoopLimitReached;
        }

        return AgentRunOutcome.Answered;
    }

    private bool UsedAllIterations(ChatResponse response)
    {
        var toolRounds = response.Messages.Count(message =>
            message.Role == ChatRole.Assistant && message.Contents.OfType<FunctionCallContent>().Any());

        return toolRounds > 0 && toolRounds >= agentOptions.Value.MaxIterations - 1;
    }

    private static bool EndedOnToolCall(ChatResponse response)
    {
        return response.Messages.LastOrDefault()?.Contents.OfType<FunctionCallContent>().Any() == true;
    }
}
