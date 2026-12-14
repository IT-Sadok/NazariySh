using BudgetAgent.McpServer.Enums;

namespace BudgetAgent.McpServer.CompanyApi.Models;

public record ExecutedOrderModel(
    int Id,
    OrderKind Kind,
    int BrandId,
    int? CampaignId,
    int? PlacementId,
    decimal Amount,
    string Currency,
    DateTimeOffset CreatedAt);
