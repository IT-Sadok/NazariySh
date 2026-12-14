using BudgetAgent.Domain.Enums;

namespace BudgetAgent.Domain.Models;

public record ProposalTransitionRequest(ProposalStatus To, string Actor, string Reason, DateTimeOffset At);
