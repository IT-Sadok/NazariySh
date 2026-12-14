using BudgetAgent.Domain.Enums;

namespace BudgetAgent.Domain.Entities;

public class ProposalTransitionHistory : BaseEntity
{
    public int ProposalId { get; set; }

    public ProposalStatus From { get; set; }

    public ProposalStatus To { get; set; }

    public DateTimeOffset At { get; set; }

    public string Actor { get; set; } = null!;

    public string Reason { get; set; } = null!;

    public string PolicyVersion { get; set; } = null!;
}
