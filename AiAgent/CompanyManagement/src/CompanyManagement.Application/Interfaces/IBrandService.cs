using CompanyManagement.Application.DTOs.Brands;

namespace CompanyManagement.Application.Interfaces;

public interface IBrandService
{
    Task<IReadOnlyList<BrandResponse>> GetAllAsync(BrandsQueryRequest request, CancellationToken cancellationToken);

    Task<BrandResponse> GetByIdAsync(int brandId, CancellationToken cancellationToken);
}
