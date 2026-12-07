using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.DTOs.Orders;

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
    DateTimeOffset CreatedAt)
{
    public static ExecutedOrderResponse From(ExecutedOrder order)
    {
        return new ExecutedOrderResponse(
            order.Id,
            order.Kind,
            order.BrandId,
            order.CampaignId,
            order.PlacementId,
            order.FromSupplierId,
            order.ToSupplierId,
            order.Amount,
            order.Currency,
            order.IdempotencyKey,
            order.CreatedAt);
    }
}
