using BudgetAgent.Domain.Enums;
using BudgetAgent.Domain.Policy;

namespace BudgetAgent.Domain.Options;

public class PolicyOptions
{
    public const string SectionName = "Policy";

    public string Version { get; set; } = "2026-12-08.1";

    public bool KillSwitch { get; set; }

    public bool ShadowMode { get; set; }

    public int MaxDataAgeInMinutes { get; set; } = 1440;

    public decimal DefaultSpendLimit { get; set; } = 10_000m;

    public Dictionary<int, decimal> BrandSpendLimits { get; set; } = new();

    public Dictionary<ActionType, ActionTypePolicy> ActionTypes { get; set; } = new();

    public ConfidenceWeights ConfidenceWeights { get; set; } = new();

    public decimal SpendLimitFor(int brandId)
    {
        return BrandSpendLimits.TryGetValue(brandId, out var limit) ? limit : DefaultSpendLimit;
    }

    public ActionTypePolicy For(ActionType type)
    {
        return ActionTypes.TryGetValue(type, out var policy) ? policy : new ActionTypePolicy();
    }

    public PolicyOptions Clone()
    {
        return (PolicyOptions)MemberwiseClone();
    }
}
