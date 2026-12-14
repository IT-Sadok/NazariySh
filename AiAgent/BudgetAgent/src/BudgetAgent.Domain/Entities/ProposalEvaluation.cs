namespace BudgetAgent.Domain.Entities;

public class ProposalEvaluation : BaseEntity
{
    public int ProposalId { get; set; }

    public double AutoThreshold { get; set; }

    public double ApprovalThreshold { get; set; }

    public decimal SpendLimit { get; set; }

    public bool ShadowDowngraded { get; set; }
}
