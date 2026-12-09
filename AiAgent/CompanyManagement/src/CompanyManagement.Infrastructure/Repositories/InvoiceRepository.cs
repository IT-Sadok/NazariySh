using CompanyManagement.Application.DTOs.Invoices;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Repositories;

public class InvoiceRepository(CompanyDbContext db) : IInvoiceRepository
{
    public async Task<InvoicePageResponse> GetPageByBrandAsync(int brandId, InvoicesRequest request, CancellationToken cancellationToken)
    {
        var invoices = db.Invoices.AsNoTracking().Where(i => i.BrandId == brandId);

        if (request.From is not null)
        {
            invoices = invoices.Where(i => i.Date >= request.From);
        }

        if (request.To is not null)
        {
            invoices = invoices.Where(i => i.Date <= request.To);
        }

        if (request.PoId is not null)
        {
            invoices = invoices.Where(i => i.PoId == request.PoId);
        }

        var totalCount = await invoices.CountAsync(cancellationToken);
        var totalAmount = await invoices.SumAsync(i => i.Amount, cancellationToken);

        var skip = (int)Math.Min((long)(request.PageNumber - 1) * request.PageSize, int.MaxValue);
        var page = await invoices
            .OrderBy(i => i.Date)
            .ThenBy(i => i.Id)
            .Skip(skip)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return new InvoicePageResponse(
            page.Select(InvoiceResponse.From).ToList(),
            request.PageNumber,
            request.PageSize,
            totalCount,
            totalAmount);
    }

    public void Add(Invoice invoice)
    {
        db.Invoices.Add(invoice);
    }
}
