namespace CompanyManagement.Application.DTOs.Deliveries;

public record DeliveriesQueryRequest(int BrandId, DateOnly? From, DateOnly? To, int? SupplierId, int? CampaignId);
