namespace BudgetAgent.Domain.Enums;

public enum ProposalStatus
{
    Proposed,
    PendingApproval,
    AutoApproved,
    Notified,
    RejectedByPolicy,
    Accepted,
    Rejected,
    Expired,
    Executed,
    Failed
}
