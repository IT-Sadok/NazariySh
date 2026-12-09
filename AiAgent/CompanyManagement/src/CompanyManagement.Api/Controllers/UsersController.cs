using CompanyManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(IUserAccessService userAccessService) : ControllerBase
{
    [HttpGet("{userId}/clients")]
    public async Task<ActionResult<IReadOnlyList<int>>> GetClientsAsync(string userId, CancellationToken cancellationToken)
    {
        return Ok(await userAccessService.GetClientIdsAsync(userId, cancellationToken));
    }

    [HttpGet("{userId}/brands")]
    public async Task<ActionResult<IReadOnlyList<int>>> GetBrandsAsync(string userId, CancellationToken cancellationToken)
    {
        return Ok(await userAccessService.GetBrandIdsAsync(userId, cancellationToken));
    }
}
