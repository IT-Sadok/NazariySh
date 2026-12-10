namespace BudgetAgent.Domain.Policy;

public class ActionTypePolicy
{
    public bool AutoExecuteEnabled { get; set; }

    public double AutoThreshold { get; set; } = 0.9;

    public double ApprovalThreshold { get; set; } = 0.5;
}
