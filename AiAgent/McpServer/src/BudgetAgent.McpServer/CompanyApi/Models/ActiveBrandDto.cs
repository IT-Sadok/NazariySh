namespace BudgetAgent.McpServer.CompanyApi.Models;

public record ActiveBrandDto(int BrandId, string BrandName, int PoId, DateOnly PoStart, DateOnly PoEnd, string Currency);
