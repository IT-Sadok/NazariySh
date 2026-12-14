namespace BudgetAgent.Domain.Entities;

public class ProposalSnapshotSupplier : BaseEntity
{
    public int ProposalSnapshotId { get; set; }

    public int SupplierId { get; set; }

    public string SupplierName { get; set; } = null!;

    public decimal Cost { get; set; }

    public long Impressions { get; set; }

    public long Clicks { get; set; }

    public decimal CtrPercent { get; set; }

    public decimal Ecpm { get; set; }

    public decimal ShareOfSpendPercent { get; set; }
}
