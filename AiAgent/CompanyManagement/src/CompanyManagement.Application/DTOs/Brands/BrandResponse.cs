namespace CompanyManagement.Application.DTOs.Brands;

public record BrandResponse(
    int Id,
    string Name,
    int ClientId,
    int? PoId,
    DateOnly? PoStart,
    DateOnly? PoEnd,
    string? Currency);
