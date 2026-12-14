namespace CompanyManagement.Application.Models.Orders;

public record OrderDraft(
    string Kind,
    int BrandId,
    int? CampaignId,
    int? PlacementId,
    int? FromSupplierId,
    int? ToSupplierId,
    decimal Amount,
    string Currency);
