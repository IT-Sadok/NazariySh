using CompanyManagement.Application.DTOs.Invoices;
using CompanyManagement.Application.DTOs.PurchaseOrders;
using CompanyManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers;

[ApiController]
[Route("api/mock")]
public class SimulationController(
    IInvoiceService invoiceService,
    IPurchaseOrderService purchaseOrderService,
    IDemoDataService demoDataService) : ControllerBase
{
    [HttpPost("invoices")]
    [ProducesResponseType<InvoiceResponse>(StatusCodes.Status201Created)]
    public async Task<ActionResult<InvoiceResponse>> AddInvoiceAsync(NewInvoiceRequest request, CancellationToken cancellationToken)
    {
        var invoice = await invoiceService.AddAsync(request, cancellationToken);
        return Created($"/api/invoices?brandId={invoice.BrandId}", invoice);
    }

    [HttpPost("purchase-orders/change")]
    public async Task<IActionResult> AmendPurchaseOrderAsync(PoChangeRequest request, CancellationToken cancellationToken)
    {
        await purchaseOrderService.AddLineAsync(request, cancellationToken);
        return NoContent();
    }

    [HttpPost("reset")]
    public async Task<IActionResult> ResetAsync(CancellationToken cancellationToken)
    {
        await demoDataService.ResetAsync(cancellationToken);
        return NoContent();
    }
}
