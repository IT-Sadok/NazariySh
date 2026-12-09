using CompanyManagement.Application.DTOs.Brands;
using CompanyManagement.Application.DTOs.Campaigns;
using CompanyManagement.Application.DTOs.PurchaseOrders;
using CompanyManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BrandsController(
    IBrandService brandService,
    IPurchaseOrderService purchaseOrderService,
    ICampaignService campaignService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BrandResponse>>> GetBrandsAsync([FromQuery] bool active = false, CancellationToken cancellationToken = default)
    {
        return Ok(await brandService.GetAllAsync(active, cancellationToken));
    }

    [HttpGet("active")]
    public async Task<ActionResult<IReadOnlyList<ActiveBrandResponse>>> GetActiveBrandsAsync([FromQuery] int[] brandIds, CancellationToken cancellationToken)
    {
        return Ok(await brandService.GetActiveAsync(brandIds, cancellationToken));
    }

    [HttpGet("{brandId}")]
    public async Task<ActionResult<BrandResponse>> GetBrandAsync(int brandId, CancellationToken cancellationToken)
    {
        return Ok(await brandService.GetByIdAsync(brandId, cancellationToken));
    }

    [HttpGet("{brandId}/purchase-orders")]
    public async Task<ActionResult<IReadOnlyList<PurchaseOrderResponse>>> GetPurchaseOrdersAsync(int brandId, CancellationToken cancellationToken)
    {
        return Ok(await purchaseOrderService.GetByBrandAsync(brandId, cancellationToken));
    }

    [HttpGet("{brandId}/campaigns")]
    public async Task<ActionResult<IReadOnlyList<CampaignResponse>>> GetCampaignsAsync(int brandId, CancellationToken cancellationToken)
    {
        return Ok(await campaignService.GetByBrandAsync(brandId, cancellationToken));
    }
}
