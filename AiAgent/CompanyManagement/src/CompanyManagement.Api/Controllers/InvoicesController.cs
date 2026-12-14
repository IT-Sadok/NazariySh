using CompanyManagement.Application.Models.Invoices;
using CompanyManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoicesController(IInvoiceService invoiceService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetInvoicesAsync(
        [FromQuery] InvoicesQueryRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await invoiceService.GetAllPagedAsync(request, cancellationToken));
    }
}
