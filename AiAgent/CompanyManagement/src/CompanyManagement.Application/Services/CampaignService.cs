using CompanyManagement.Application.Models.Campaigns;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Mapping;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Common.Exceptions;

namespace CompanyManagement.Application.Services;

public class CampaignService(
    ICampaignRepository campaignRepository,
    IClientRepository clientRepository,
    IDeliveryRepository deliveryRepository,
    IExecutedOrderRepository executedOrderRepository,
    ICommittedSpendCalculator committedSpendCalculator) : ICampaignService
{
    public async Task<CampaignResponse> GetByIdAsync(int campaignId, CancellationToken cancellationToken)
    {
        var campaign = await campaignRepository.GetByIdAsync(campaignId, cancellationToken)
            ?? throw new NotFoundException($"Campaign '{campaignId}' was not found.");

        return campaign.ToResponse();
    }

    public async Task<CampaignResponse> GetForBrandAsync(int campaignId, int brandId, CancellationToken cancellationToken)
    {
        var campaign = await campaignRepository.FindForBrandAsync(campaignId, brandId, cancellationToken)
            ?? throw new NotFoundException($"Campaign '{campaignId}' of brand '{brandId}' was not found.");

        return campaign.ToResponse();
    }

    public async Task<IReadOnlyList<CampaignResponse>> GetAllAsync(CampaignsQueryRequest request, CancellationToken cancellationToken)
    {
        if (request.ClientId is { } clientId && !await clientRepository.ExistsAsync(clientId, cancellationToken))
        {
            throw new NotFoundException($"Client '{clientId}' was not found.");
        }

        var campaigns = await campaignRepository.GetAllAsync(request, cancellationToken);
        return campaigns.Select(x => x.ToResponse()).ToList();
    }

    public async Task<decimal> GetRemainingBudgetAsync(int campaignId, CancellationToken cancellationToken)
    {
        var campaign = await campaignRepository.GetByIdAsync(campaignId, cancellationToken)
            ?? throw new NotFoundException($"Campaign '{campaignId}' was not found.");

        var campaignDeliveries = await deliveryRepository.GetByCampaignAsync(campaignId, cancellationToken);
        var placementOrders = await executedOrderRepository.GetPlacementOrdersByCampaignAsync(campaignId, cancellationToken);

        var delivered = campaignDeliveries.Sum(d => d.Cost);
        var committed = committedSpendCalculator.Outstanding(placementOrders, campaignDeliveries);
        return campaign.Budget - delivered - committed;
    }
}
