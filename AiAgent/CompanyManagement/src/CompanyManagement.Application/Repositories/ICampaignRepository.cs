using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Repositories;

public interface ICampaignRepository
{
    Task<Campaign?> FindAsync(int campaignId, CancellationToken cancellationToken);

    Task<Campaign?> FindForBrandAsync(int campaignId, int brandId, CancellationToken cancellationToken);

    Task<Campaign?> FindForUpdateAsync(int campaignId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Campaign>> GetByBrandAsync(int brandId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Campaign>> GetByClientAsync(int clientId, CancellationToken cancellationToken);

    Task<decimal> SumBudgetsByPoAsync(int poId, CancellationToken cancellationToken);
}
