using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.DTOs.PurchaseOrders;

public record PurchaseOrderResponse(
    int Id,
    int ClientId,
    int BrandId,
    string Currency,
    DateOnly StartDate,
    DateOnly EndDate,
    IReadOnlyList<PoLineResponse> Lines,
    decimal Total,
    decimal Allocated,
    DateTimeOffset LastSyncedAt)
{
    public static PurchaseOrderResponse From(PurchaseOrder po, PoBalance balance)
    {
        return new PurchaseOrderResponse(
            po.Id,
            po.ClientId,
            po.BrandId,
            po.Currency,
            po.StartDate,
            po.EndDate,
            po.Lines.Select(PoLineResponse.From).ToList(),
            balance.Total,
            balance.Allocated,
            po.LastSyncedAt);
    }
}
