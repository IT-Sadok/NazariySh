namespace CompanyManagement.Application.DTOs.Orders;

public record PlacementOrderRequest(int BrandId, int CampaignId, int PlacementId, decimal Amount, string Currency) : IMoneyRequest;
