using CompanyManagement.Application.Models.Brands;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Repositories;

public interface IBrandRepository : IRepository<Brand>
{
    Task<IReadOnlyList<BrandResponse>> GetAllAsync(BrandsQueryRequest request, DateOnly today, CancellationToken cancellationToken);

    Task<BrandResponse?> GetByIdAsync(int brandId, DateOnly today, CancellationToken cancellationToken);

    Task<IReadOnlyList<int>> GetIdsByClientsAsync(ICollection<int> clientIds, CancellationToken cancellationToken);
}
