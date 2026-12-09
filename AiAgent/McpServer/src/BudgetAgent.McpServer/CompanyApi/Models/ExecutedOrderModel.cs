namespace BudgetAgent.McpServer.CompanyApi.Models;

public record ExecutedOrderModel(
    int Id,
    string Kind,
    int BrandId,
    int? CampaignId,
    int? PlacementId,
    decimal Amount,
    string Currency,
    DateTimeOffset CreatedAt);
