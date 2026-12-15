namespace BudgetAgent.Infrastructure.CompanyApi.Models;

public record SupplierSwitchModel(int BrandId, int FromSupplierId, int ToSupplierId, decimal Amount, string Currency);
