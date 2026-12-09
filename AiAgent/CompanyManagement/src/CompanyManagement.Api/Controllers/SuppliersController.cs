using CompanyManagement.Application.DTOs.Suppliers;
using CompanyManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers;

[ApiController]
public class SuppliersController(ISupplierService suppliers) : ControllerBase
{
    [HttpGet("suppliers")]
    public async Task<ActionResult<IReadOnlyList<SupplierResponse>>> GetSuppliers(CancellationToken cancellationToken)
    {
        return Ok(await suppliers.GetAllAsync(cancellationToken));
    }

    [HttpGet("suppliers/{supplierId}")]
    public async Task<ActionResult<SupplierResponse>> GetSupplier(int supplierId, CancellationToken cancellationToken)
    {
        return Ok(await suppliers.GetByIdAsync(supplierId, cancellationToken));
    }

    [HttpGet("placements")]
    public async Task<ActionResult<IReadOnlyList<PlacementResponse>>> GetPlacements([FromQuery] int? supplierId, CancellationToken cancellationToken)
    {
        return Ok(await suppliers.GetPlacementsAsync(supplierId, cancellationToken));
    }

    [HttpGet("placements/{placementId}")]
    public async Task<ActionResult<PlacementResponse>> GetPlacement(int placementId, CancellationToken cancellationToken)
    {
        return Ok(await suppliers.GetPlacementByIdAsync(placementId, cancellationToken));
    }
}
