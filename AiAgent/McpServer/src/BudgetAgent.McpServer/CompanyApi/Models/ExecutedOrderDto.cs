namespace BudgetAgent.McpServer.CompanyApi.Models;

public record ExecutedOrderDto(
    int Id,
    string Kind,
    int BrandId,
    int? CampaignId,
    int? PlacementId,
    decimal Amount,
    string Currency,
    DateTimeOffset CreatedAt);
