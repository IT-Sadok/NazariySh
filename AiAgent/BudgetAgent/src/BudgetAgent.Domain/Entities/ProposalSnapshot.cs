using BudgetAgent.Domain.Enums;

namespace BudgetAgent.Domain.Entities;

public class ProposalSnapshot : BaseEntity
{
    public int ProposalId { get; set; }

    public int BrandId { get; set; }

    public string BrandName { get; set; } = null!;

    public int PoId { get; set; }

    public string Currency { get; set; } = null!;

    public DateOnly PoStart { get; set; }

    public DateOnly PoEnd { get; set; }

    public decimal PoTotal { get; set; }

    public decimal Allocated { get; set; }

    public decimal AvailableToAllocate { get; set; }

    public decimal Delivered { get; set; }

    public decimal Invoiced { get; set; }

    public decimal AllocatedRemaining { get; set; }

    public decimal PoRemaining { get; set; }

    public decimal BurnRatePerDay { get; set; }

    public int BurnWindowDays { get; set; }

    public decimal PacingRatio { get; set; }

    public decimal ExpectedToDate { get; set; }

    public int DaysElapsed { get; set; }

    public int DaysRemaining { get; set; }

    public DateOnly? ProjectedDepletionDate { get; set; }

    public decimal ProjectedEndSpend { get; set; }

    public decimal ForecastCv { get; set; }

    public DateTimeOffset AsOf { get; set; }

    public DateTimeOffset LastSyncedAt { get; set; }

    public ICollection<DataQualityFlag> DataQualityFlags { get; set; } = [];

    public ICollection<ProposalSnapshotSupplier> Suppliers { get; set; } = [];

    public ICollection<ProposalSnapshotCampaign> Campaigns { get; set; } = [];
}
