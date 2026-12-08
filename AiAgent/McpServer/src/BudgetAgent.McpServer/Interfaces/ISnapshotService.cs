using BudgetAgent.McpServer.CompanyApi.Models;
using BudgetAgent.McpServer.Models;

namespace BudgetAgent.McpServer.Interfaces;

public interface ISnapshotService
{
    Task<PurchaseOrderDto?> FindActivePoAsync(int brandId, CancellationToken ct);

    Task<PurchaseOrderDto> GetActivePoAsync(int brandId, CancellationToken ct);

    Task<BudgetSnapshot> GetSnapshotAsync(int brandId, CancellationToken ct);
}
