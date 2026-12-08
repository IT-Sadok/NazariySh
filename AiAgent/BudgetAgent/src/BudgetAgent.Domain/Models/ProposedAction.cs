using BudgetAgent.Domain.Enums;

namespace BudgetAgent.Domain.Models;

public record ProposedAction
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

    public IReadOnlyList<string> EvidenceRefs { get; init; } = [];

    public required bool Reversible { get; init; }

    public required DateTimeOffset ExpiresAt { get; init; }

    public required string IdempotencyKey { get; init; }
}
