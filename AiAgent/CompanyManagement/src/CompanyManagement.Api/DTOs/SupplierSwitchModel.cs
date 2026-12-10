namespace CompanyManagement.Api.DTOs;

public record SupplierSwitchModel(int BrandId, int FromSupplierId, int ToSupplierId, decimal Amount, string Currency);
