using BudgetAgent.McpServer.CompanyApi.Models;
using BudgetAgent.McpServer.Models;

namespace BudgetAgent.McpServer.Interfaces;

public interface ISnapshotService
{
    Task<PurchaseOrderModel> GetActivePoAsync(int brandId, CancellationToken ct);

    Task<BudgetSnapshot> GetSnapshotAsync(int brandId, CancellationToken ct);
}
