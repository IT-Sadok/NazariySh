using BudgetAgent.Domain.Proposals;

namespace BudgetAgent.Application.Execution;

public interface IProposalExecutor
{
    Task ExecuteAsync(Proposal proposal, string actor);
}
