using CompanyManagement.Application.DTOs.Clients;
using CompanyManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ClientsController(IClientService clientService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetClientsAsync([FromQuery] ClientsQueryRequest request, CancellationToken cancellationToken)
    {
        return Ok(await clientService.GetAllPagedAsync(request, cancellationToken));
    }

    [HttpGet("{clientId}")]
    public async Task<IActionResult> GetClientAsync(int clientId, CancellationToken cancellationToken)
    {
        return Ok(await clientService.GetByIdAsync(clientId, cancellationToken));
    }
}
