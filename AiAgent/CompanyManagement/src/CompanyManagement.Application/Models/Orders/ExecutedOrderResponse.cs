namespace CompanyManagement.Application.Models.Orders;

public record ExecutedOrderResponse(
    int Id,
    string Kind,
    int BrandId,
    int? CampaignId,
    int? PlacementId,
    int? FromSupplierId,
    int? ToSupplierId,
    decimal Amount,
    string Currency,
    string IdempotencyKey,
    DateTimeOffset CreatedAt);
