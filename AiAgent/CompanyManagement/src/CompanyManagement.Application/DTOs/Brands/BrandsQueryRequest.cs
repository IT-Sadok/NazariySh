namespace CompanyManagement.Application.DTOs.Brands;

public record BrandsQueryRequest(bool Active = false, int? ClientId = null, int[]? BrandIds = null);
