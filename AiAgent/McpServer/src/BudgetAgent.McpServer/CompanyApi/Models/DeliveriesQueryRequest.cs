namespace BudgetAgent.McpServer.CompanyApi.Models;

public record DeliveriesQueryRequest(DateOnly From, DateOnly To, int? SupplierId = null, int? CampaignId = null);
