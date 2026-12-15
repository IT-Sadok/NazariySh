using BudgetAgent.McpServer.CompanyApi;
using BudgetAgent.McpServer.CompanyApi.Models;
using BudgetAgent.McpServer.Interfaces;
using BudgetAgent.McpServer.Tools;

namespace BudgetAgent.McpServer.Services;

public class PurchaseOrderService(ICompanyApiClient companyApi) : IPurchaseOrderService
{
    public async Task<PurchaseOrderModel> GetByIdAsync(int poId, CancellationToken ct)
    {
        return await companyApi.GetPurchaseOrderAsync(poId, ct)
            ?? throw ToolErrors.NotFound($"PO '{poId}' was not found.");
    }
}
