using BudgetAgent.Domain.Enums;

namespace BudgetAgent.Domain.Models;

public record BudgetSnapshot
{
    public required int BrandId { get; init; }

    public required string BrandName { get; init; }

    public required int PoId { get; init; }

    public required string Currency { get; init; }

    public required DateOnly PoStart { get; init; }

    public required DateOnly PoEnd { get; init; }

    public required decimal PoTotal { get; init; }

    public required decimal Allocated { get; init; }

    public required decimal AvailableToAllocate { get; init; }

    public required decimal Delivered { get; init; }

    public required decimal Invoiced { get; init; }

    public required decimal AllocatedRemaining { get; init; }

    public required decimal PoRemaining { get; init; }

    public required decimal BurnRatePerDay { get; init; }

    public required int BurnWindowDays { get; init; }

    public required decimal PacingRatio { get; init; }

    public required decimal ExpectedToDate { get; init; }

    public required int DaysElapsed { get; init; }

    public required int DaysRemaining { get; init; }

    public DateOnly? ProjectedDepletionDate { get; init; }

    public required decimal ProjectedEndSpend { get; init; }

    public required decimal ForecastCv { get; init; }

    public required IReadOnlyList<SupplierSpend> Suppliers { get; init; }

    public required IReadOnlyList<CampaignBudget> Campaigns { get; init; }

    public required DateTimeOffset AsOf { get; init; }

    public required DateTimeOffset LastSyncedAt { get; init; }

    public required IReadOnlyList<DataQualityFlag> DataQualityFlags { get; init; }

    public decimal AvailableFor(ProposedAction action)
    {
        return action.Type switch
        {
            ActionType.TopUp => AvailableToAllocate,
            ActionType.BuyPlacements or ActionType.SwitchSupplier => CampaignRemaining(action.CampaignId),
            _ => 0m
        };
    }

    private decimal CampaignRemaining(int? campaignId)
    {
        return Campaigns.FirstOrDefault(c => c.CampaignId == campaignId)?.Remaining ?? 0m;
    }
}
