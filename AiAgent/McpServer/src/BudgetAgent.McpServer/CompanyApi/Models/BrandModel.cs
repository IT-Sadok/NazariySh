namespace BudgetAgent.McpServer.CompanyApi.Models;

public record BrandModel(
    int Id,
    string Name,
    int ClientId,
    int? PoId,
    DateOnly? PoStart,
    DateOnly? PoEnd,
    string? Currency);
