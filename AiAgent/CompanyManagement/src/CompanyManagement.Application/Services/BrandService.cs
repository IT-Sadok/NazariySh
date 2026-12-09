using CompanyManagement.Application.DTOs.Brands;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Common.Exceptions;
using CompanyManagement.Common.Time;

namespace CompanyManagement.Application.Services;

public class BrandService(IBrandRepository brandRepository, ITimeProvider clock) : IBrandService
{
    public async Task<IReadOnlyList<BrandResponse>> GetAllAsync(bool activeOnly, CancellationToken cancellationToken)
    {
        DateOnly? activeOn = activeOnly ? clock.Today : null;
        var all = await brandRepository.GetAllAsync(activeOn, cancellationToken);
        return all.Select(BrandResponse.From).ToList();
    }

    public async Task<IReadOnlyList<ActiveBrandResponse>> GetActiveAsync(IReadOnlyCollection<int> brandIds, CancellationToken cancellationToken)
    {
        if (brandIds.Count == 0)
        {
            return [];
        }

        return await brandRepository.GetActiveAsync(clock.Today, brandIds, cancellationToken);
    }

    public async Task<BrandResponse> GetByIdAsync(int brandId, CancellationToken cancellationToken)
    {
        var brand = await brandRepository.FindAsync(brandId, cancellationToken)
            ?? throw new NotFoundException($"Brand '{brandId}' was not found.");

        return BrandResponse.From(brand);
    }

    public async Task<IReadOnlyList<BrandResponse>> GetByClientAsync(int clientId, CancellationToken cancellationToken)
    {
        var byClient = await brandRepository.GetByClientAsync(clientId, cancellationToken);
        return byClient.Select(BrandResponse.From).ToList();
    }
}
