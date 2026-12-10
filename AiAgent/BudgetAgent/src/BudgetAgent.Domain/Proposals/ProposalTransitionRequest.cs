using BudgetAgent.Domain.Enums;

namespace BudgetAgent.Domain.Proposals;

public record ProposalTransitionRequest(ProposalStatus To, string Actor, string Reason, DateTimeOffset At);
