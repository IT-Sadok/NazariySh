using CompanyManagement.Application.DTOs.Orders;
using CompanyManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers;

[ApiController]
[Route("api/placement-orders")]
public class PlacementOrdersController(IPlacementOrderService placementOrderService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<ExecutedOrderResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ExecutedOrderResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ExecutedOrderResponse>> OrderPlacementAsync(
        PlacementOrderRequest request,
        [FromHeader(Name = "Idempotency-Key")] string idempotencyKey,
        CancellationToken cancellationToken)
    {
        var result = await placementOrderService.OrderAsync(request, idempotencyKey, cancellationToken);
        return result.Created ? Created($"/api/orders/{result.Order.Id}", result.Order) : Ok(result.Order);
    }
}
