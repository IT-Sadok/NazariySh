using BudgetAgent.Application.Models.Agent;

namespace BudgetAgent.Application.Agent;

public interface IAgentRunner
{
    Task<AgentRunResult> RunAsync(AgentRunRequest request, CancellationToken cancellationToken);
}
