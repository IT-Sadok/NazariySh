using CompanyManagement.Application.DTOs.Orders;
using CompanyManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(IOrderLedger ledger) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ExecutedOrderResponse>>> GetOrdersAsync([FromQuery] int? brandId, CancellationToken cancellationToken)
    {
        return Ok(await ledger.GetAllAsync(brandId, cancellationToken));
    }

    [HttpGet("{orderId}")]
    public async Task<ActionResult<ExecutedOrderResponse>> GetOrderAsync(int orderId, CancellationToken cancellationToken)
    {
        return Ok(await ledger.GetByIdAsync(orderId, cancellationToken));
    }
}
