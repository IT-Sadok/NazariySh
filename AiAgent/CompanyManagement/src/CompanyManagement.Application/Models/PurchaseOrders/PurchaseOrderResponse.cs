namespace CompanyManagement.Application.Models.PurchaseOrders;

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
    DateTimeOffset LastSyncedAt);
