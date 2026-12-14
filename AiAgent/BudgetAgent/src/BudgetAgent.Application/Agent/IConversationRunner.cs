using BudgetAgent.Application.Agent.Models;
using Microsoft.Extensions.AI;

namespace BudgetAgent.Application.Agent;

public interface IConversationRunner
{
    Task<ConversationResult> RunAsync(
        string runId,
        string userMessage,
        ChatOptions chatOptions,
        List<ToolCallRecord> toolCalls,
        CancellationToken cancellationToken);
}
