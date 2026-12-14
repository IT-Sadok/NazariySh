namespace CompanyManagement.Application.Models.Deliveries;

public record DeliveriesQueryRequest(int BrandId, DateOnly? From, DateOnly? To, int? SupplierId, int? CampaignId);
