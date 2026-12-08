namespace BudgetAgent.McpServer.CompanyApi.Models;

public record CampaignDto(
    int Id,
    int BrandId,
    int PoId,
    string Name,
    DateOnly StartDate,
    DateOnly EndDate,
    decimal Budget,
    long TargetImpressions,
    string Currency);
