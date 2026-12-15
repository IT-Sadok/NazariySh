using BudgetAgent.Application.Agent.Models;
using BudgetAgent.Application.Models.Agent;
using BudgetAgent.Application.Models.Proposals;
using BudgetAgent.Domain.Grounding;

namespace BudgetAgent.Application.Agent;

public interface IRunProposalHandler
{
    Task<ProposalResponse?> HandleAsync(
        string runId,
        AgentRunRequest request,
        string outcome,
        GroundingResult grounding,
        IReadOnlyList<ToolCallRecord> toolCalls,
        CancellationToken cancellationToken);
}
