using BudgetAgent.McpServer.Enums;

namespace BudgetAgent.McpServer.Models;

public record ProposeActionRequest(
    int BrandId,
    ActionType Type,
    decimal Amount,
    string Currency,
    string Rationale,
    int? CampaignId,
    int? PlacementId,
    int? FromSupplierId,
    int? ToSupplierId,
    IReadOnlyList<string> Evidence);
