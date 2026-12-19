using CompanyManagement.Application.Models.Invoices;
using CompanyManagement.Application.Mapping;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Infrastructure.Data;
using CompanyManagement.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Repositories;

public class InvoiceRepository(CompanyDbContext db) : Repository<Invoice>(db), IInvoiceRepository
{
    public async Task<InvoicePageResponse> GetAllPagedAsync(InvoicesQueryRequest request, CancellationToken cancellationToken)
    {
        var invoices = db.Invoices.AsNoTracking()
            .Where(i => i.BrandId == request.BrandId)
            .WhereIf(request.From is not null, i => i.Date >= request.From)
            .WhereIf(request.To is not null, i => i.Date <= request.To)
            .WhereIf(request.PoId is not null, i => i.PoId == request.PoId);

        var totalAmount = await invoices.SumAsync(i => i.Amount, cancellationToken);
        var page = await invoices
            .OrderBy(i => i.Date)
            .ThenBy(i => i.Id)
            .PaginateAsync(request, cancellationToken);

        return new InvoicePageResponse(
            page.Items.Select(x => x.ToResponse()).ToList(),
            page.PageNumber,
            page.PageSize,
            page.TotalCount,
            totalAmount);
    }
}
