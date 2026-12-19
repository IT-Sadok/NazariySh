using CompanyManagement.Application.Models.PurchaseOrders;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Mapping;

public static class PurchaseOrderMappings
{
    public static PurchaseOrderResponse ToResponse(this PurchaseOrder po, PoBalance balance)
    {
        return new PurchaseOrderResponse(
            po.Id,
            po.ClientId,
            po.BrandId,
            po.Currency,
            po.StartDate,
            po.EndDate,
            po.Lines.Select(l => l.ToResponse()).ToList(),
            balance.Total,
            balance.Allocated,
            po.LastSyncedAt);
    }
}
