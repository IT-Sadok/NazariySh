using CompanyManagement.Application.DTOs.Deliveries;
using CompanyManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DeliveriesController(IDeliveryService deliveryService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DeliveryResponse>>> GetDeliveriesAsync(
        [FromQuery] DeliveriesQueryRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await deliveryService.GetAllAsync(request, cancellationToken));
    }
}
