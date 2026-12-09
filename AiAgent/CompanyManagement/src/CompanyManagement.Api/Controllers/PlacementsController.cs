using CompanyManagement.Application.DTOs.Suppliers;
using CompanyManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlacementsController(IPlacementService placementService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PlacementResponse>>> GetPlacementsAsync([FromQuery] int? supplierId, CancellationToken cancellationToken)
    {
        return Ok(await placementService.GetAllAsync(supplierId, cancellationToken));
    }

    [HttpGet("{placementId}")]
    public async Task<ActionResult<PlacementResponse>> GetPlacementAsync(int placementId, CancellationToken cancellationToken)
    {
        return Ok(await placementService.GetByIdAsync(placementId, cancellationToken));
    }
}
