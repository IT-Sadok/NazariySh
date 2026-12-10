using System.Text.Json.Serialization;

namespace BudgetAgent.Domain.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<ProposalStatus>))]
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
