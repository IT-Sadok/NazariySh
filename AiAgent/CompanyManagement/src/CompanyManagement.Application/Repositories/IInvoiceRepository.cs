using CompanyManagement.Application.DTOs.Invoices;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Repositories;

public interface IInvoiceRepository
{
    Task<InvoicePageResponse> GetPageByBrandAsync(int brandId, InvoicesRequest request, CancellationToken cancellationToken);

    void Add(Invoice invoice);
}
