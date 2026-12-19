using CompanyManagement.Application.Models.Brands;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Common.Exceptions;
using CompanyManagement.Common.Time;

namespace CompanyManagement.Application.Services;

public class BrandService(
    IBrandRepository brandRepository,
    IClientRepository clientRepository,
    ITimeProvider clock) : IBrandService
{
    public async Task<IReadOnlyList<BrandResponse>> GetAllAsync(BrandsQueryRequest request, CancellationToken cancellationToken)
    {
        if (request.ClientId is { } clientId && !await clientRepository.ExistsAsync(clientId, cancellationToken))
        {
            throw new NotFoundException($"Client '{clientId}' was not found.");
        }

        return await brandRepository.GetAllAsync(request, clock.Today, cancellationToken);
    }

    public async Task<BrandResponse> GetByIdAsync(int brandId, CancellationToken cancellationToken)
    {
        return await brandRepository.GetByIdAsync(brandId, clock.Today, cancellationToken)
            ?? throw new NotFoundException($"Brand '{brandId}' was not found.");
    }
}
