namespace BudgetAgent.Domain.Entities;

public class ProposalSnapshotCampaign : BaseEntity
{
    public int ProposalSnapshotId { get; set; }

    public int CampaignId { get; set; }

    public string Name { get; set; } = null!;

    public decimal Budget { get; set; }

    public decimal Delivered { get; set; }

    public decimal Committed { get; set; }

    public decimal Remaining { get; set; }
}
