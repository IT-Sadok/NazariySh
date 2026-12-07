using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Repositories;

public interface IInvoiceRepository
{
    Task<IReadOnlyList<Invoice>> GetByBrandAsync(int brandId, DateOnly? from, DateOnly? to, CancellationToken cancellationToken);

    void Add(Invoice invoice);
}
