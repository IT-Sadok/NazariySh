namespace BudgetAgent.McpServer.Models;

public record ActiveBrand(int BrandId, string BrandName, int PoId, DateOnly PoStart, DateOnly PoEnd, string Currency);
