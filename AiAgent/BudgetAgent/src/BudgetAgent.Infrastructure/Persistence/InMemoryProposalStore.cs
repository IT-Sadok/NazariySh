using BudgetAgent.Application.Exceptions;
using BudgetAgent.Application.Proposals;
using BudgetAgent.Domain.Enums;
using BudgetAgent.Domain.Policy;
using BudgetAgent.Domain.Proposals;
using CompanyManagement.Common.Exceptions;

namespace BudgetAgent.Infrastructure.Persistence;

internal sealed class InMemoryProposalStore : IProposalStore
{
    private readonly Lock _sync = new();
    private readonly Dictionary<string, Proposal> _byId = [];

    public bool TryAdd(Proposal proposal)
    {
        lock (_sync)
        {
            if (FindActiveUnlocked(proposal.Action.IdempotencyKey) is not null)
            {
                return false;
            }

            _byId[proposal.Id] = proposal;
            return true;
        }
    }

    public Proposal? FindActive(string idempotencyKey)
    {
        lock (_sync)
        {
            return FindActiveUnlocked(idempotencyKey);
        }
    }

    public Proposal Get(string id)
    {
        lock (_sync)
        {
            return _byId.TryGetValue(id, out var proposal)
                ? proposal
                : throw new NotFoundException($"Proposal '{id}' was not found.");
        }
    }

    public IReadOnlyList<Proposal> List(ProposalStatus? status = null, int? brandId = null)
    {
        lock (_sync)
        {
            return _byId.Values
                .Where(p => (status is null || p.Status == status) && (brandId is null || p.Action.BrandId == brandId))
                .OrderByDescending(p => p.CreatedAt)
                .ToList();
        }
    }

    public void Transition(Proposal proposal, ProposalTransitionRequest request)
    {
        lock (_sync)
        {
            proposal.TransitionTo(request);
        }
    }

    private Proposal? FindActiveUnlocked(string idempotencyKey)
    {
        return _byId.Values.FirstOrDefault(p => p.Action.IdempotencyKey == idempotencyKey && ProposalLifecycle.IsActive(p.Status));
    }

    public DecisionHistory GetHistory(int brandId, ActionType type)
    {
        lock (_sync)
        {
            var ofType = _byId.Values.Where(p => p.Action.BrandId == brandId && p.Action.Type == type).ToList();
            return new DecisionHistory(
                ofType.Count(p => p.History.Any(h => h.To == ProposalStatus.Accepted)),
                ofType.Count(p => p.History.Any(h => h.To == ProposalStatus.Rejected)));
        }
    }
}
