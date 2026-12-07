using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.DTOs.Suppliers;

public record PlacementResponse(int Id, int SupplierId, string Name, decimal Cpm)
{
    public static PlacementResponse From(Placement placement)
    {
        return new PlacementResponse(placement.Id, placement.SupplierId, placement.Name, placement.Cpm);
    }
}
