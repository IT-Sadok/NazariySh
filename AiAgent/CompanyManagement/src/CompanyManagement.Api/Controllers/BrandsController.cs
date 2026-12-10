using CompanyManagement.Application.DTOs.Brands;
using CompanyManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class BrandsController(IBrandService brandService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetBrandsAsync([FromQuery] BrandsQueryRequest request, CancellationToken cancellationToken)
    {
        return Ok(await brandService.GetAllAsync(request, cancellationToken));
    }

    [HttpGet("{brandId}")]
    public async Task<IActionResult> GetBrandAsync(int brandId, CancellationToken cancellationToken)
    {
        return Ok(await brandService.GetByIdAsync(brandId, cancellationToken));
    }
}
