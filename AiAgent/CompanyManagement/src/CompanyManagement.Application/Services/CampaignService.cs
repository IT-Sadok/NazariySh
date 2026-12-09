using CompanyManagement.Application.DTOs.Campaigns;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Application.Utilities;
using CompanyManagement.Domain.Exceptions;

namespace CompanyManagement.Application.Services;

public class CampaignService(ICampaignRepository campaigns, IDeliveryRepository deliveries, IExecutedOrderRepository orders) : ICampaignService
{
    public async Task<CampaignResponse> GetByIdAsync(int campaignId, CancellationToken cancellationToken)
    {
        var campaign = await campaigns.FindAsync(campaignId, cancellationToken)
            ?? throw new NotFoundException($"Campaign '{campaignId}' was not found.");

        return CampaignResponse.From(campaign);
    }

    public async Task<CampaignResponse> GetForBrandAsync(int campaignId, int brandId, CancellationToken cancellationToken)
    {
        var campaign = await campaigns.FindForBrandAsync(campaignId, brandId, cancellationToken)
            ?? throw new NotFoundException($"Campaign '{campaignId}' of brand '{brandId}' was not found.");

        return CampaignResponse.From(campaign);
    }

    public async Task<IReadOnlyList<CampaignResponse>> GetByBrandAsync(int brandId, CancellationToken cancellationToken)
    {
        var byBrand = await campaigns.GetByBrandAsync(brandId, cancellationToken);
        return byBrand.Select(CampaignResponse.From).ToList();
    }

    public async Task<IReadOnlyList<CampaignResponse>> GetByClientAsync(int clientId, CancellationToken cancellationToken)
    {
        var byClient = await campaigns.GetByClientAsync(clientId, cancellationToken);
        return byClient.Select(CampaignResponse.From).ToList();
    }

    public async Task<decimal> GetRemainingBudgetAsync(int campaignId, CancellationToken cancellationToken)
    {
        var campaign = await campaigns.FindAsync(campaignId, cancellationToken)
            ?? throw new NotFoundException($"Campaign '{campaignId}' was not found.");

        var campaignDeliveries = await deliveries.GetByCampaignAsync(campaignId, cancellationToken);
        var placementOrders = await orders.GetPlacementOrdersByCampaignAsync(campaignId, cancellationToken);

        var delivered = campaignDeliveries.Sum(d => d.Cost);
        var committed = CommittedSpendCalculator.Outstanding(placementOrders, campaignDeliveries);
        return campaign.Budget - delivered - committed;
    }
}
