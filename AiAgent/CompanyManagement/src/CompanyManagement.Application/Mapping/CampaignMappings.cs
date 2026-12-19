using CompanyManagement.Application.Models.Campaigns;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Mapping;

public static class CampaignMappings
{
    public static CampaignResponse ToResponse(this Campaign campaign)
    {
        return new CampaignResponse(
            campaign.Id,
            campaign.ClientId,
            campaign.BrandId,
            campaign.PoId,
            campaign.Name,
            campaign.StartDate,
            campaign.EndDate,
            campaign.Budget,
            campaign.TargetImpressions,
            campaign.Currency);
    }
}
