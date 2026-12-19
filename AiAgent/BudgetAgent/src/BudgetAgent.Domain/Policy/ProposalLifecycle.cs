using BudgetAgent.Domain.Enums;

namespace BudgetAgent.Domain.Policy;

public static class ProposalLifecycle
{
    private static readonly Dictionary<ProposalStatus, ProposalStatus[]> Allowed = new()
    {
        [ProposalStatus.Proposed] = [ProposalStatus.PendingApproval, ProposalStatus.AutoApproved, ProposalStatus.Notified, ProposalStatus.RejectedByPolicy],
        [ProposalStatus.PendingApproval] = [ProposalStatus.Accepted, ProposalStatus.Rejected, ProposalStatus.Expired],
        [ProposalStatus.Accepted] = [ProposalStatus.Executed, ProposalStatus.Failed],
        [ProposalStatus.AutoApproved] = [ProposalStatus.Executed, ProposalStatus.Failed],
    };

    public static bool CanTransition(ProposalStatus from, ProposalStatus to)
    {
        return Allowed.TryGetValue(from, out var targets) && targets.Contains(to);
    }

    public static ProposalStatus StatusFor(PolicyDecision decision)
    {
        return decision switch
        {
            PolicyDecision.AutoExecute => ProposalStatus.AutoApproved,
            PolicyDecision.AskHuman => ProposalStatus.PendingApproval,
            PolicyDecision.NotifyOnly => ProposalStatus.Notified,
            PolicyDecision.Reject => ProposalStatus.RejectedByPolicy,
            _ => throw new ArgumentOutOfRangeException(nameof(decision), decision, null)
        };
    }

    public static bool IsActive(ProposalStatus status)
    {
        return status is ProposalStatus.Proposed or ProposalStatus.PendingApproval or ProposalStatus.AutoApproved
            or ProposalStatus.Accepted or ProposalStatus.Executed;
    }
}
