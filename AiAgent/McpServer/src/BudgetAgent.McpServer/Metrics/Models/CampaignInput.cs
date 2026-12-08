namespace BudgetAgent.McpServer.Metrics.Models;

public record CampaignInput(int CampaignId, string Name, decimal Budget, decimal Committed = 0m);
