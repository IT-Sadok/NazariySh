using CompanyManagement.Application.DTOs.PurchaseOrders;
using CompanyManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers;

[ApiController]
[Route("api/purchase-orders")]
public class PurchaseOrdersController(IPurchaseOrderService purchaseOrderService) : ControllerBase
{
    [HttpGet("{poId}")]
    public async Task<ActionResult<PurchaseOrderResponse>> GetPurchaseOrderAsync(int poId, CancellationToken cancellationToken)
    {
        return Ok(await purchaseOrderService.GetByIdAsync(poId, cancellationToken));
    }
}
