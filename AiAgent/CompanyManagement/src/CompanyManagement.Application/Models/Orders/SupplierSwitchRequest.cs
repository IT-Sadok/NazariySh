namespace CompanyManagement.Application.Models.Orders;

public record SupplierSwitchRequest(int BrandId, int CampaignId, int FromSupplierId, int ToSupplierId, decimal Amount, string Currency) : IMoneyRequest;
