namespace CompanyManagement.Application.DTOs.Brands;

public record ActiveBrandResponse(
    int BrandId,
    string BrandName,
    int PoId,
    DateOnly PoStart,
    DateOnly PoEnd,
    string Currency);
