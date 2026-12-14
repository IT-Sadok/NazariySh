namespace CompanyManagement.Api.Models;

public record SupplierSwitchModel(int BrandId, int FromSupplierId, int ToSupplierId, decimal Amount, string Currency);
