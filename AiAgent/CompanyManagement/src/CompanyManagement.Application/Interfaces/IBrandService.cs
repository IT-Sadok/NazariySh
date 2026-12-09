using CompanyManagement.Application.DTOs.Brands;

namespace CompanyManagement.Application.Interfaces;

public interface IBrandService
{
    Task<IReadOnlyList<BrandResponse>> GetAllAsync(bool activeOnly, CancellationToken cancellationToken);

    Task<IReadOnlyList<ActiveBrandResponse>> GetActiveAsync(IReadOnlyCollection<int> brandIds, CancellationToken cancellationToken);

    Task<BrandResponse> GetByIdAsync(int brandId, CancellationToken cancellationToken);

    Task<IReadOnlyList<BrandResponse>> GetByClientAsync(int clientId, CancellationToken cancellationToken);
}
