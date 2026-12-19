using CompanyManagement.Application.Models.Orders;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Mapping;

public static class ExecutedOrderMappings
{
    public static ExecutedOrderResponse ToResponse(this ExecutedOrder order)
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
