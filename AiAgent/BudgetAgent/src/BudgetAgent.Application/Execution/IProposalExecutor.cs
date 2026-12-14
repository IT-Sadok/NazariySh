using BudgetAgent.Domain.Entities;

namespace BudgetAgent.Application.Execution;

public interface IProposalExecutor
{
    Task<Proposal> ExecuteAsync(Proposal proposal, string actor);
}
