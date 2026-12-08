using BudgetAgent.Domain.Enums;
using BudgetAgent.Domain.Policy;
using BudgetAgent.Domain.Proposals;

namespace BudgetAgent.Application.Proposals;

public interface IProposalStore
{
    Proposal AddOrGetActive(Proposal proposal, out bool created);

    Proposal Get(string id);

    IReadOnlyList<Proposal> List(ProposalStatus? status = null, int? brandId = null);

    void Transition(Proposal proposal, ProposalStatus to, string actor, string reason, DateTimeOffset at);

    DecisionHistory GetHistory(int brandId, ActionType type);
}
