using CompanyManagement.Application.DTOs.Orders;
using CompanyManagement.Application.DTOs.Suppliers;
using CompanyManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SuppliersController(
    ISupplierService supplierService,
    ISupplierSwitchService supplierSwitchService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SupplierResponse>>> GetSuppliersAsync(CancellationToken cancellationToken)
    {
        return Ok(await supplierService.GetAllAsync(cancellationToken));
    }

    [HttpGet("{supplierId}")]
    public async Task<ActionResult<SupplierResponse>> GetSupplierAsync(int supplierId, CancellationToken cancellationToken)
    {
        return Ok(await supplierService.GetByIdAsync(supplierId, cancellationToken));
    }

    [HttpPost("switch")]
    [ProducesResponseType<ExecutedOrderResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ExecutedOrderResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ExecutedOrderResponse>> SwitchSupplierAsync(
        SupplierSwitchRequest request,
        [FromHeader(Name = "Idempotency-Key")] string idempotencyKey,
        CancellationToken cancellationToken)
    {
        var result = await supplierSwitchService.SwitchAsync(request, idempotencyKey, cancellationToken);
        return result.Created ? Created($"/api/orders/{result.Order.Id}", result.Order) : Ok(result.Order);
    }
}
