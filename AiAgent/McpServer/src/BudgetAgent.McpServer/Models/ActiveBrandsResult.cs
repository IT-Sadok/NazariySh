namespace BudgetAgent.McpServer.Models;

public record ActiveBrandsResult(IReadOnlyList<ActiveBrand> Brands, int Count, DateTimeOffset AsOf);
