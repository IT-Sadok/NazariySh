namespace BudgetAgent.McpServer.Models;

public record PerformanceRequest(int BrandId, int SupplierId, DateOnly? From, DateOnly? To);
