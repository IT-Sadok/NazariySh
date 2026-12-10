using CompanyManagement.Application.DTOs.PurchaseOrders;
using CompanyManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/purchase-orders")]
public class PurchaseOrdersController(IPurchaseOrderService purchaseOrderService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetPurchaseOrdersAsync([FromQuery] PurchaseOrdersQueryRequest request, CancellationToken cancellationToken)
    {
        return Ok(await purchaseOrderService.GetAllAsync(request, cancellationToken));
    }

    [HttpGet("{poId}")]
    public async Task<IActionResult> GetPurchaseOrderAsync(int poId, CancellationToken cancellationToken)
    {
        return Ok(await purchaseOrderService.GetByIdAsync(poId, cancellationToken));
    }
}
