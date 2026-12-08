using BudgetAgent.Domain.Enums;

namespace BudgetAgent.Domain.Proposals;

public record ProposalTransition(
    ProposalStatus From,
    ProposalStatus To,
    DateTimeOffset At,
    string Actor,
    string Reason,
    string PolicyVersion);
