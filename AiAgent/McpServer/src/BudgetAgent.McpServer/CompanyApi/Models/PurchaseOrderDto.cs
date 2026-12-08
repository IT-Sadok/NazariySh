namespace BudgetAgent.McpServer.CompanyApi.Models;

public record PurchaseOrderDto(
    int Id,
    int BrandId,
    string Currency,
    DateOnly StartDate,
    DateOnly EndDate,
    IReadOnlyList<PoLineDto> Lines,
    decimal Total,
    decimal Allocated,
    DateTimeOffset LastSyncedAt);
