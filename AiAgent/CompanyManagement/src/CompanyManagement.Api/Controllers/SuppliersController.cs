using CompanyManagement.Application.DTOs.Suppliers;
using CompanyManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class SuppliersController(ISupplierService supplierService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetSuppliersAsync([FromQuery] SuppliersQueryRequest request, CancellationToken cancellationToken)
    {
        return Ok(await supplierService.GetAllAsync(request, cancellationToken));
    }

    [HttpGet("{supplierId}")]
    public async Task<IActionResult> GetSupplierAsync(int supplierId, CancellationToken cancellationToken)
    {
        return Ok(await supplierService.GetByIdAsync(supplierId, cancellationToken));
    }
}
