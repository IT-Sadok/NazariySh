namespace CompanyManagement.Application.Models.Campaigns;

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
    string Currency);
