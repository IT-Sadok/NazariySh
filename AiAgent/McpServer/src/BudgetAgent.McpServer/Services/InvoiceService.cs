using BudgetAgent.McpServer.CompanyApi;
using BudgetAgent.McpServer.Interfaces;
using BudgetAgent.McpServer.Models;

namespace BudgetAgent.McpServer.Services;

public class InvoiceService(ICompanyApiClient companyApi, ISnapshotService snapshots, ITimeProvider clock) : IInvoiceService
{
    private const int MaxPageSize = 100;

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
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var invoices = await companyApi.GetInvoicesAsync(brandId, start, end, ct);

        return new InvoicePageResult(
            brandId,
            po.Currency,
            start,
            end,
            invoices.Sum(i => i.Amount),
            invoices.Count,
            page,
            pageSize,
            (int)Math.Ceiling(invoices.Count / (double)pageSize),
            invoices.Skip((page - 1) * pageSize).Take(pageSize).ToList(),
            clock.UtcNow);
    }
}
