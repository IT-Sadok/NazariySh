namespace CompanyManagement.Application.Models.Brands;

public record BrandsQueryRequest(bool Active = false, int? ClientId = null, int[]? BrandIds = null);
