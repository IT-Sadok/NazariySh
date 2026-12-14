namespace BudgetAgent.Application.Models.Execution;

public record SupplierSwitchRequest(
    int BrandId,
    int CampaignId,
    int FromSupplierId,
    int ToSupplierId,
    decimal Amount,
    string Currency);
