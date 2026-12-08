using BudgetAgent.McpServer.Models;

namespace BudgetAgent.McpServer.Interfaces;

public interface IInvoiceService
{
    Task<InvoicePageResult> GetInvoicesAsync(
        int brandId,
        DateOnly? from,
        DateOnly? to,
        int page,
        int pageSize,
        CancellationToken ct);
}
