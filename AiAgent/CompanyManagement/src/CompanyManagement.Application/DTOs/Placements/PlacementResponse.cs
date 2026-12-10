namespace CompanyManagement.Application.DTOs.Placements;

public record PlacementResponse(int Id, int SupplierId, string Name, decimal Cpm);
