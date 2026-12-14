using System.Text.Json.Serialization;

namespace BudgetAgent.Application.Audit;

[JsonConverter(typeof(JsonStringEnumConverter<AuditEventType>))]
public enum AuditEventType
{
    RunStarted,
    RunCompleted,
    ToolCall,
    GroundingFailed,
    ExtraProposalsIgnored,
    NoActionProposed,
    ProposalDiscarded,
    ProposalDeduplicated,
    PolicyDecision,
    ProposalAccepted,
    ProposalRejected,
    ProposalExpired,
    ProposalExecuted,
    ProposalExecutionReplayed,
    ProposalFailed
}
