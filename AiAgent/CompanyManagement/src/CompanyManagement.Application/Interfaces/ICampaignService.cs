using CompanyManagement.Application.DTOs.Campaigns;

namespace CompanyManagement.Application.Interfaces;

public interface ICampaignService
{
    Task<CampaignResponse> GetByIdAsync(int campaignId, CancellationToken cancellationToken);

    Task<CampaignResponse> GetForBrandAsync(int campaignId, int brandId, CancellationToken cancellationToken);

    Task<IReadOnlyList<CampaignResponse>> GetByBrandAsync(int brandId, CancellationToken cancellationToken);

    Task<IReadOnlyList<CampaignResponse>> GetByClientAsync(int clientId, CancellationToken cancellationToken);

    Task<decimal> GetRemainingBudgetAsync(int campaignId, CancellationToken cancellationToken);
}
