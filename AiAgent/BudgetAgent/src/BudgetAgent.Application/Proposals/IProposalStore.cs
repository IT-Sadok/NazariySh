using BudgetAgent.Domain.Enums;
using BudgetAgent.Domain.Policy;
using BudgetAgent.Domain.Proposals;

namespace BudgetAgent.Application.Proposals;

public interface IProposalStore
{
    bool TryAdd(Proposal proposal);

    Proposal? FindActive(string idempotencyKey);

    Proposal Get(string id);

    IReadOnlyList<Proposal> List(ProposalStatus? status = null, int? brandId = null);

    void Transition(Proposal proposal, ProposalTransitionRequest request);

    DecisionHistory GetHistory(int brandId, ActionType type);
}
