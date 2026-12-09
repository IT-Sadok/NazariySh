using BudgetAgent.McpServer.Models;

namespace BudgetAgent.McpServer.Interfaces;

public interface IInvoiceService
{
    Task<InvoicePageResult> GetInvoicesAsync(InvoicePageRequest request, CancellationToken ct);
}
