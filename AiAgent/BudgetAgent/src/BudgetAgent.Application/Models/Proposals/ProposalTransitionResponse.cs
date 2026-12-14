using BudgetAgent.Domain.Enums;

namespace BudgetAgent.Application.Models.Proposals;

public record ProposalTransitionResponse(
    ProposalStatus From,
    ProposalStatus To,
    DateTimeOffset At,
    string Actor,
    string Reason,
    string PolicyVersion);
