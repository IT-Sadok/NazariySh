namespace BudgetAgent.McpServer.CompanyApi.Models;

public record CampaignModel(
    int Id,
    int BrandId,
    int PoId,
    string Name,
    DateOnly StartDate,
    DateOnly EndDate,
    decimal Budget,
    long TargetImpressions,
    string Currency);
