using CompanyManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers;

[ApiController]
[Route("users")]
public class UsersController(IUserAccessService access) : ControllerBase
{
    [HttpGet("{userId}/clients")]
    public async Task<ActionResult<IReadOnlyList<int>>> GetClients(string userId, CancellationToken cancellationToken)
    {
        return Ok(await access.GetClientIdsAsync(userId, cancellationToken));
    }

    [HttpGet("{userId}/brands")]
    public async Task<ActionResult<IReadOnlyList<int>>> GetBrands(string userId, CancellationToken cancellationToken)
    {
        return Ok(await access.GetBrandIdsAsync(userId, cancellationToken));
    }
}
