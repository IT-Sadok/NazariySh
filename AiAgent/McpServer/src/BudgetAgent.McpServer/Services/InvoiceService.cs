using BudgetAgent.McpServer.CompanyApi;
using BudgetAgent.McpServer.CompanyApi.Models;
using BudgetAgent.McpServer.Interfaces;
using BudgetAgent.McpServer.Models;
using CompanyManagement.Common.Time;

namespace BudgetAgent.McpServer.Services;

public class InvoiceService(ICompanyApiClient companyApi, ISnapshotService snapshots, ITimeProvider clock) : IInvoiceService
{
    public async Task<InvoicePageResult> GetInvoicesAsync(
        int brandId,
        DateOnly? from,
        DateOnly? to,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        var po = await snapshots.GetActivePoAsync(brandId, ct);
        var start = from ?? po.StartDate;
        var end = to ?? po.EndDate;

        var query = new InvoicesQuery(start, end, Page: Math.Max(1, page), PageSize: Math.Max(1, pageSize));
        var result = await companyApi.GetInvoicesAsync(brandId, query, ct);

        return new InvoicePageResult(
            brandId,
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
