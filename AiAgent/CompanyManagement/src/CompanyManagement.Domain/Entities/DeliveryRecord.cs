namespace CompanyManagement.Domain.Entities;

public class DeliveryRecord
{
    public int Id { get; set; }

    public DateOnly Date { get; set; }

    public int BrandId { get; set; }

    public int CampaignId { get; set; }

    public int SupplierId { get; set; }

    public int PlacementId { get; set; }

    public long Impressions { get; set; }

    public long Clicks { get; set; }

    public decimal Cost { get; set; }

    public string Currency { get; set; } = null!;
}
