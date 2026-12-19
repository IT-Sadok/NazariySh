namespace BudgetAgent.McpServer.Models;

public record CampaignBudget(int CampaignId, string Name, decimal Budget, decimal Delivered, decimal Committed, decimal Remaining);
