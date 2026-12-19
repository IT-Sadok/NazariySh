using BudgetAgent.McpServer.Enums;

namespace BudgetAgent.McpServer.Models;

public record ActionDraft
{
    public required string DraftId { get; init; }

    public required ActionType Type { get; init; }

    public required int BrandId { get; init; }

    public required int PoId { get; init; }

    public int? CampaignId { get; init; }

    public int? PlacementId { get; init; }

    public int? FromSupplierId { get; init; }

    public int? ToSupplierId { get; init; }

    public required decimal Amount { get; init; }

    public required string Currency { get; init; }

    public required string Rationale { get; init; }

    public IReadOnlyList<string> Evidence { get; init; } = [];
}
