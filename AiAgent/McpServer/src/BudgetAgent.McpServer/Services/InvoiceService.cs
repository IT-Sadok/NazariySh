using BudgetAgent.McpServer.CompanyApi;
using BudgetAgent.McpServer.CompanyApi.Models;
using BudgetAgent.McpServer.Interfaces;
using BudgetAgent.McpServer.Models;
using CompanyManagement.Common.Time;

namespace BudgetAgent.McpServer.Services;

public class InvoiceService(ICompanyApiClient companyApi, ISnapshotService snapshots, ITimeProvider clock) : IInvoiceService
{
    public async Task<InvoicePageResult> GetInvoicesAsync(InvoicePageRequest request, CancellationToken ct)
    {
        var po = await snapshots.GetActivePoAsync(request.BrandId, ct);
        var start = request.From ?? po.StartDate;
        var end = request.To ?? po.EndDate;

        var query = new InvoicesQueryRequest { From = start, To = end, PageNumber = Math.Max(1, request.Page), PageSize = Math.Max(1, request.PageSize) };
        var result = await companyApi.GetInvoicesAsync(request.BrandId, query, ct);

        return new InvoicePageResult(
            request.BrandId,
            po.Currency,
            start,
            end,
            result.TotalAmount,
            result.TotalCount,
            result.PageNumber,
            result.PageSize,
            (int)Math.Ceiling(result.TotalCount / (double)result.PageSize),
            result.Items,
            clock.UtcNow);
    }
}
