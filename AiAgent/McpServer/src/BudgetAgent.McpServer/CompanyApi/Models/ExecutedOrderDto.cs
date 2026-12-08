namespace BudgetAgent.McpServer.CompanyApi.Models;

public record ExecutedOrderDto(int Id, string Kind, int BrandId, int? CampaignId, decimal Amount, string Currency);
