namespace BudgetAgent.McpServer.CompanyApi.Models;

public record PurchaseOrderModel(
    int Id,
    int BrandId,
    string Currency,
    DateOnly StartDate,
    DateOnly EndDate,
    IReadOnlyList<PoLineModel> Lines,
    decimal Total,
    decimal Allocated,
    DateTimeOffset LastSyncedAt);
