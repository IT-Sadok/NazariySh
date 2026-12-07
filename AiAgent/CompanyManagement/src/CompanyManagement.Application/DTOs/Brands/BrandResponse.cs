using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.DTOs.Brands;

public record BrandResponse(int Id, string Name, int ClientId)
{
    public static BrandResponse From(Brand brand)
    {
        return new BrandResponse(brand.Id, brand.Name, brand.ClientId);
    }
}
