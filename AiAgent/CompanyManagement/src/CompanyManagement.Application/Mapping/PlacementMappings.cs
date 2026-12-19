using CompanyManagement.Application.Models.Placements;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Mapping;

public static class PlacementMappings
{
    public static PlacementResponse ToResponse(this Placement placement)
    {
        return new PlacementResponse(placement.Id, placement.SupplierId, placement.Name, placement.Cpm);
    }
}
