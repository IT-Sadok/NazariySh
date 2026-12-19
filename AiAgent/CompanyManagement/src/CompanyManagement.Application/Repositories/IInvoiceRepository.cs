using CompanyManagement.Application.Models.Invoices;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Repositories;

public interface IInvoiceRepository : IRepository<Invoice>
{
    Task<InvoicePageResponse> GetAllPagedAsync(InvoicesQueryRequest request, CancellationToken cancellationToken);
}
