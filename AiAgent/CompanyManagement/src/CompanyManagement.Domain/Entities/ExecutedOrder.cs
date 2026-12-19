using CompanyManagement.Domain.Enums;

namespace CompanyManagement.Domain.Entities;

public class ExecutedOrder : BaseEntity
{
    public OrderKind Kind { get; set; }

    public int BrandId { get; set; }

    public int? CampaignId { get; set; }

    public int? PlacementId { get; set; }

    public int? FromSupplierId { get; set; }

    public int? ToSupplierId { get; set; }

    public decimal Amount { get; set; }

    public string Currency { get; set; } = null!;

    public string IdempotencyKey { get; set; } = null!;

    public DateTimeOffset CreatedAt { get; set; }
}
