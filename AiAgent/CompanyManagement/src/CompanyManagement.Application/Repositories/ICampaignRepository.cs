using CompanyManagement.Application.Models.Campaigns;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Repositories;

public interface ICampaignRepository : IRepository<Campaign>
{
    Task<Campaign?> FindForBrandAsync(int campaignId, int brandId, CancellationToken cancellationToken);

    Task<Campaign?> FindForUpdateAsync(int campaignId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Campaign>> GetAllAsync(CampaignsQueryRequest request, CancellationToken cancellationToken);

    Task<decimal> SumBudgetsByPoAsync(int poId, CancellationToken cancellationToken);

    Task<IReadOnlyDictionary<int, decimal>> SumBudgetsByPosAsync(IReadOnlyCollection<int> poIds, CancellationToken cancellationToken);
}
