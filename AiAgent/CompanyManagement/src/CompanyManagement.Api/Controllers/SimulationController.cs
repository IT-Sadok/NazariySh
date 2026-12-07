using CompanyManagement.Application.DTOs.Invoices;
using CompanyManagement.Application.DTOs.PurchaseOrders;
using CompanyManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers;

[ApiController]
[Route("mock")]
public class SimulationController(
    IInvoiceService invoices,
    IPurchaseOrderService purchaseOrders,
    IDemoDataService demoData) : ControllerBase
{
    [HttpPost("invoices")]
    [ProducesResponseType<InvoiceResponse>(StatusCodes.Status201Created)]
    public async Task<ActionResult<InvoiceResponse>> AddInvoice(NewInvoiceRequest request, CancellationToken cancellationToken)
    {
        var invoice = await invoices.AddAsync(request, cancellationToken);
        return Created($"/brands/{invoice.BrandId}/invoices", invoice);
    }

    [HttpPost("purchase-orders/{poId}/change")]
    public async Task<IActionResult> AmendPurchaseOrder(int poId, PoChangeRequest request, CancellationToken cancellationToken)
    {
        await purchaseOrders.AddLineAsync(poId, request, cancellationToken);
        return NoContent();
    }

    [HttpPost("reset")]
    public async Task<IActionResult> Reset(CancellationToken cancellationToken)
    {
        await demoData.ResetAsync(cancellationToken);
        return NoContent();
    }
}
