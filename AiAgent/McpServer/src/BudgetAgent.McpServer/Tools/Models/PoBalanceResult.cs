using BudgetAgent.McpServer.CompanyApi.Models;

namespace BudgetAgent.McpServer.Tools.Models;

public record PoBalanceResult(
    int PoId,
    int BrandId,
    string Currency,
    DateOnly PoStart,
    DateOnly PoEnd,
    IReadOnlyList<PoLineModel> Lines,
    decimal Total,
    decimal Allocated,
    decimal AvailableToAllocate,
    bool MixedCurrency,
    DateTimeOffset AsOf,
    DateTimeOffset LastSyncedAt);
