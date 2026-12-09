using CompanyManagement.Application.Repositories;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Repositories;

public class InvoiceRepository(CompanyDbContext db) : IInvoiceRepository
{
    public async Task<IReadOnlyList<Invoice>> GetByBrandAsync(int brandId, DateOnly? from, DateOnly? to, CancellationToken cancellationToken)
    {
        var invoices = db.Invoices.AsNoTracking()
            .Where(i => i.BrandId == brandId);

        if (from is not null)
        {
            invoices = invoices.Where(i => i.Date >= from);
        }

        if (to is not null)
        {
            invoices = invoices.Where(i => i.Date <= to);
        }

        return await invoices
            .OrderBy(i => i.Date)
            .ThenBy(i => i.Id)
            .ToListAsync(cancellationToken);
    }

    public void Add(Invoice invoice)
    {
        db.Invoices.Add(invoice);
    }
}
