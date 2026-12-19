namespace BudgetAgent.Application.Audit;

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
