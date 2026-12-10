using CompanyManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class UsersController(IUserAccessService userAccessService) : ControllerBase
{
    [HttpGet("me/clients")]
    public async Task<IActionResult> GetClientsAsync(CancellationToken cancellationToken)
    {
        return Ok(await userAccessService.GetClientIdsAsync(cancellationToken));
    }

    [HttpGet("me/brands")]
    public async Task<IActionResult> GetBrandsAsync(CancellationToken cancellationToken)
    {
        return Ok(await userAccessService.GetBrandIdsAsync(cancellationToken));
    }
}
