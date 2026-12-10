using System.Globalization;
using BudgetAgent.Domain.Enums;

namespace BudgetAgent.Domain.Models;

public static class ActionCatalog
{
    public static readonly TimeSpan ProposalLifetime = TimeSpan.FromHours(72);

    public static bool IsReversible(ActionType type)
    {
        return type switch
        {
            ActionType.TopUp => true, // a campaign budget increase can be reduced again
            ActionType.SwitchSupplier => true, // budget can be moved back
            ActionType.BuyPlacements => false, // bought media cannot be returned
            _ => true
        };
    }

    public static string IdempotencyKey(ActionDraft draft, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(draft);

        var date = now.UtcDateTime;
        return string.Create(
            CultureInfo.InvariantCulture,
            $"{draft.BrandId}:{draft.Type}:{draft.PoId}:{Id(draft.CampaignId)}:{Id(draft.PlacementId)}:{Id(draft.FromSupplierId)}:{Id(draft.ToSupplierId)}:{draft.Amount:0.00}:{ISOWeek.GetYear(date)}-W{ISOWeek.GetWeekOfYear(date):00}");
    }

    public static ProposedAction ToProposedAction(ActionDraft draft, IReadOnlyList<string> evidenceRefs, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(draft);

        return new ProposedAction
        {
            DraftId = draft.DraftId,
            Type = draft.Type,
            BrandId = draft.BrandId,
            PoId = draft.PoId,
            CampaignId = draft.CampaignId,
            PlacementId = draft.PlacementId,
            FromSupplierId = draft.FromSupplierId,
            ToSupplierId = draft.ToSupplierId,
            Amount = draft.Amount,
            Currency = draft.Currency,
            Rationale = draft.Rationale,
            EvidenceRefs = evidenceRefs,
            Reversible = IsReversible(draft.Type),
            ExpiresAt = now + ProposalLifetime,
            IdempotencyKey = IdempotencyKey(draft, now)
        };
    }

    private static string Id(int? id)
    {
        return id?.ToString(CultureInfo.InvariantCulture) ?? "-";
    }
}
