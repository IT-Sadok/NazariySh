using CompanyManagement.Application.DTOs.Placements;
using CompanyManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class PlacementsController(IPlacementService placementService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetPlacementsAsync([FromQuery] PlacementsQueryRequest request, CancellationToken cancellationToken)
    {
        return Ok(await placementService.GetAllAsync(request, cancellationToken));
    }

    [HttpGet("{placementId}")]
    public async Task<IActionResult> GetPlacementAsync(int placementId, CancellationToken cancellationToken)
    {
        return Ok(await placementService.GetByIdAsync(placementId, cancellationToken));
    }
}
