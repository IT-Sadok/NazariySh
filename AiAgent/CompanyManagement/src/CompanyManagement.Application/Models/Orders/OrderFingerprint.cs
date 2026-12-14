using CompanyManagement.Domain.Entities;
using CompanyManagement.Domain.Enums;

namespace CompanyManagement.Application.Models.Orders;

public record OrderFingerprint(
    OrderKind Kind,
    int? BrandId,
    int CampaignId,
    int? PlacementId,
    int? FromSupplierId,
    int? ToSupplierId,
    decimal Amount,
    string Currency)
{
    public bool Matches(ExecutedOrder order)
    {
        return order.Kind == Kind
            && (BrandId is null || order.BrandId == BrandId)
            && order.CampaignId == CampaignId
            && order.PlacementId == PlacementId
            && order.FromSupplierId == FromSupplierId
            && order.ToSupplierId == ToSupplierId
            && order.Amount == Math.Round(Amount, 2, MidpointRounding.AwayFromZero)
            && string.Equals(order.Currency, Currency, StringComparison.OrdinalIgnoreCase);
    }
}
