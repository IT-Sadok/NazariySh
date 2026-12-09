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

    public Proposal AddOrGetActive(Proposal proposal, out bool created)
    {
        lock (_sync)
        {
            var existing = _byId.Values.FirstOrDefault(p =>
                p.Action.IdempotencyKey == proposal.Action.IdempotencyKey && ProposalLifecycle.IsActive(p.Status));
            if (existing is not null)
            {
                created = false;
                return existing;
            }

            _byId[proposal.Id] = proposal;
            created = true;
            return proposal;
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

    public void Transition(Proposal proposal, ProposalStatus to, string actor, string reason, DateTimeOffset at)
    {
        lock (_sync)
        {
            proposal.TransitionTo(to, actor, reason, at);
        }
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
