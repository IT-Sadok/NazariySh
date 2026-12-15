using BudgetAgent.McpServer.CompanyApi.Models;

namespace BudgetAgent.McpServer.Interfaces;

public interface IPurchaseOrderService
{
    Task<PurchaseOrderModel> GetByIdAsync(int poId, CancellationToken ct);
}
