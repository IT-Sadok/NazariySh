namespace BudgetAgent.Infrastructure.CompanyApi.Models;

public record PlacementOrderModel(int BrandId, int PlacementId, decimal Amount, string Currency);
