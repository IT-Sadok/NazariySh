using CompanyManagement.Application.DTOs.Invoices;

namespace CompanyManagement.Application.Interfaces;

public interface IInvoiceService
{
    Task<InvoicePageResponse> GetPageByBrandAsync(int brandId, InvoicesRequest request, CancellationToken cancellationToken);

    Task<InvoiceResponse> AddAsync(NewInvoiceRequest request, CancellationToken cancellationToken);
}
