using CompanyManagement.Application.DTOs.Campaigns;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Application.Utilities;
using CompanyManagement.Common.Exceptions;

namespace CompanyManagement.Application.Services;

public class CampaignService(ICampaignRepository campaignRepository, IDeliveryRepository deliveryRepository, IExecutedOrderRepository executedOrderRepository) : ICampaignService
{
    public async Task<CampaignResponse> GetByIdAsync(int campaignId, CancellationToken cancellationToken)
    {
        var campaign = await campaignRepository.FindAsync(campaignId, cancellationToken)
            ?? throw new NotFoundException($"Campaign '{campaignId}' was not found.");

        return CampaignResponse.From(campaign);
    }

    public async Task<CampaignResponse> GetForBrandAsync(int campaignId, int brandId, CancellationToken cancellationToken)
    {
        var campaign = await campaignRepository.FindForBrandAsync(campaignId, brandId, cancellationToken)
            ?? throw new NotFoundException($"Campaign '{campaignId}' of brand '{brandId}' was not found.");

        return CampaignResponse.From(campaign);
    }

    public async Task<IReadOnlyList<CampaignResponse>> GetByBrandAsync(int brandId, CancellationToken cancellationToken)
    {
        var byBrand = await campaignRepository.GetByBrandAsync(brandId, cancellationToken);
        return byBrand.Select(CampaignResponse.From).ToList();
    }

    public async Task<IReadOnlyList<CampaignResponse>> GetByClientAsync(int clientId, CancellationToken cancellationToken)
    {
        var byClient = await campaignRepository.GetByClientAsync(clientId, cancellationToken);
        return byClient.Select(CampaignResponse.From).ToList();
    }

    public async Task<decimal> GetRemainingBudgetAsync(int campaignId, CancellationToken cancellationToken)
    {
        var campaign = await campaignRepository.FindAsync(campaignId, cancellationToken)
            ?? throw new NotFoundException($"Campaign '{campaignId}' was not found.");

        var campaignDeliveries = await deliveryRepository.GetByCampaignAsync(campaignId, cancellationToken);
        var placementOrders = await executedOrderRepository.GetPlacementOrdersByCampaignAsync(campaignId, cancellationToken);

        var delivered = campaignDeliveries.Sum(d => d.Cost);
        var committed = CommittedSpendCalculator.Outstanding(placementOrders, campaignDeliveries);
        return campaign.Budget - delivered - committed;
    }
}
