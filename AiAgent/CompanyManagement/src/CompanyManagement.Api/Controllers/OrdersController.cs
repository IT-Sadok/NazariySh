using CompanyManagement.Application.DTOs.Orders;
using CompanyManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers;

[ApiController]
public class OrdersController(
    IOrderLedger ledger,
    IPlacementOrderService placementOrders,
    ISupplierSwitchService supplierSwitches) : ControllerBase
{
    [HttpGet("orders")]
    public async Task<ActionResult<IReadOnlyList<ExecutedOrderResponse>>> GetOrders([FromQuery] int? brandId, CancellationToken cancellationToken)
    {
        return Ok(await ledger.GetAllAsync(brandId, cancellationToken));
    }

    [HttpGet("orders/{orderId}")]
    public async Task<ActionResult<ExecutedOrderResponse>> GetOrder(int orderId, CancellationToken cancellationToken)
    {
        return Ok(await ledger.GetByIdAsync(orderId, cancellationToken));
    }

    [HttpPost("placement-orders")]
    [ProducesResponseType<ExecutedOrderResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ExecutedOrderResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ExecutedOrderResponse>> OrderPlacement(
        PlacementOrderRequest request,
        [FromHeader(Name = "Idempotency-Key")] string idempotencyKey,
        CancellationToken cancellationToken)
    {
        return ToResult(await placementOrders.OrderAsync(request, idempotencyKey, cancellationToken));
    }

    [HttpPost("supplier-switches")]
    [ProducesResponseType<ExecutedOrderResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ExecutedOrderResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ExecutedOrderResponse>> SwitchSupplier(
        SupplierSwitchRequest request,
        [FromHeader(Name = "Idempotency-Key")] string idempotencyKey,
        CancellationToken cancellationToken)
    {
        return ToResult(await supplierSwitches.SwitchAsync(request, idempotencyKey, cancellationToken));
    }

    private ActionResult<ExecutedOrderResponse> ToResult(OrderResult result)
    {
        return result.Created ? Created($"/orders/{result.Order.Id}", result.Order) : Ok(result.Order);
    }
}
