using CompanyManagement.Application.DTOs.PurchaseOrders;
using CompanyManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers;

[ApiController]
[Route("purchase-orders")]
public class PurchaseOrdersController(IPurchaseOrderService purchaseOrders) : ControllerBase
{
    [HttpGet("{poId}")]
    public async Task<ActionResult<PurchaseOrderResponse>> GetPurchaseOrder(int poId, CancellationToken cancellationToken)
    {
        return Ok(await purchaseOrders.GetByIdAsync(poId, cancellationToken));
    }
}
