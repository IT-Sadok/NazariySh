namespace CompanyManagement.Application.DTOs.Deliveries;

public record DeliveriesRequest(DateOnly? From, DateOnly? To, int? SupplierId, int? CampaignId);
