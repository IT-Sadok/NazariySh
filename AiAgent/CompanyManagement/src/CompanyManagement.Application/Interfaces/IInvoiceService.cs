using CompanyManagement.Application.DTOs.Invoices;

namespace CompanyManagement.Application.Interfaces;

public interface IInvoiceService
{
    Task<IReadOnlyList<InvoiceResponse>> GetByBrandAsync(int brandId, DateOnly? from, DateOnly? to, CancellationToken cancellationToken);

    Task<InvoiceResponse> AddAsync(NewInvoiceRequest request, CancellationToken cancellationToken);
}
