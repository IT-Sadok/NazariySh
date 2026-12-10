namespace BudgetAgent.McpServer.CompanyApi.Models;

public record DeliveryQuery(DateOnly From, DateOnly To, int? SupplierId = null, int? CampaignId = null);
