using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.DTOs.Campaigns;

public record CampaignResponse(
    int Id,
    int ClientId,
    int BrandId,
    int PoId,
    string Name,
    DateOnly StartDate,
    DateOnly EndDate,
    decimal Budget,
    long TargetImpressions,
    string Currency)
{
    public static CampaignResponse From(Campaign campaign)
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
