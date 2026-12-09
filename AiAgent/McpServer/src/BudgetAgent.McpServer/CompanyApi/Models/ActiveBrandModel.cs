namespace BudgetAgent.McpServer.CompanyApi.Models;

public record ActiveBrandModel(
    int BrandId,
    string BrandName,
    int PoId,
    DateOnly PoStart,
    DateOnly PoEnd,
    string Currency);
