using CompanyManagement.Application.DTOs.Orders;
using CompanyManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class OrdersController(IOrderService orderService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetOrdersAsync([FromQuery] OrdersQueryRequest request, CancellationToken cancellationToken)
    {
        return Ok(await orderService.GetAllAsync(request, cancellationToken));
    }

    [HttpGet("{orderId}")]
    public async Task<IActionResult> GetOrderAsync(int orderId, CancellationToken cancellationToken)
    {
        return Ok(await orderService.GetByIdAsync(orderId, cancellationToken));
    }
}
