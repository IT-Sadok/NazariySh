using BudgetAgent.Domain.Enums;
using BudgetAgent.Domain.Models;

namespace BudgetAgent.Domain.Policy;

public class BaselineRecommender : IBaselineRecommender
{
    public const decimal OverspendTolerance = 0.05m;
    public const decimal UnderPacing = 0.80m;
    public const decimal UnderspendShare = 0.95m;
    public const decimal SupplierEcpmRatio = 1.3m;
    public const decimal SupplierCtrRatio = 0.7m;

    public BaselineRecommendation Recommend(BudgetSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);

        if (snapshot.DataQualityFlags.Count > 0)
        {
            return new(ActionType.NoAction, $"Data-quality flags present: {string.Join(", ", snapshot.DataQualityFlags)}.");
        }

        if (snapshot.ProjectedEndSpend > snapshot.Allocated * (1 + OverspendTolerance))
        {
            return new(ActionType.TopUp, "Projected spend to the end of the PO exceeds the allocated budget.");
        }

        if (HasUnderperformingSupplier(snapshot))
        {
            return new(ActionType.SwitchSupplier, "One supplier costs much more per impression and gets far fewer clicks than another.");
        }

        if (snapshot.PacingRatio < UnderPacing
            && snapshot.ProjectedEndSpend < snapshot.Allocated * UnderspendShare
            && snapshot.DaysRemaining > 7)
        {
            return new(ActionType.BuyPlacements, "Spend is well behind plan and, counting orders already placed, budget will be left unused.");
        }

        return new(ActionType.NoAction, "Spend is on plan and suppliers perform comparably.");
    }

    private static bool HasUnderperformingSupplier(BudgetSnapshot snapshot)
    {
        var active = snapshot.Suppliers.Where(s => s.Impressions > 0).ToList();
        if (active.Count < 2)
        {
            return false;
        }

        var best = active.OrderBy(s => s.Ecpm).First();
        var worst = active.OrderByDescending(s => s.Ecpm).First();

        return worst.Ecpm > best.Ecpm * SupplierEcpmRatio
            && worst.CtrPercent < best.CtrPercent * SupplierCtrRatio
            && worst.ShareOfSpendPercent >= 20m;
    }
}
