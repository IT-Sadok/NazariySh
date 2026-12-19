using BudgetAgent.McpServer.CompanyApi.Models;
using BudgetAgent.McpServer.Tools.Models;

namespace BudgetAgent.McpServer.Mapping;

public static class PurchaseOrderModelMappings
{
    public static PoBalanceResult ToBalanceResult(this PurchaseOrderModel po, DateTimeOffset asOf)
    {
        return new PoBalanceResult(
            po.Id,
            po.BrandId,
            po.Currency,
            po.StartDate,
            po.EndDate,
            po.Lines,
            po.Total,
            po.Allocated,
            po.Total - po.Allocated,
            po.Lines.Any(l => l.Currency != po.Currency),
            asOf,
            po.LastSyncedAt);
    }
}
