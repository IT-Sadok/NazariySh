using CompanyManagement.Application.DTOs.Invoices;

namespace CompanyManagement.Application.Interfaces;

public interface IInvoiceService
{
    Task<InvoicePageResponse> GetAllPagedAsync(InvoicesQueryRequest request, CancellationToken cancellationToken);

    Task<InvoiceResponse> AddAsync(NewInvoiceRequest request, CancellationToken cancellationToken);
}
