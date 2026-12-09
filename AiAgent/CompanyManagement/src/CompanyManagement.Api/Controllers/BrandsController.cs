using CompanyManagement.Application.DTOs.Brands;
using CompanyManagement.Application.DTOs.Campaigns;
using CompanyManagement.Application.DTOs.Deliveries;
using CompanyManagement.Application.DTOs.Invoices;
using CompanyManagement.Application.DTOs.PurchaseOrders;
using CompanyManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers;

[ApiController]
[Route("brands")]
public class BrandsController(
    IBrandService brands,
    IPurchaseOrderService purchaseOrders,
    ICampaignService campaigns,
    IDeliveryService deliveries,
    IInvoiceService invoices) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BrandResponse>>> GetBrands([FromQuery] bool active = false, CancellationToken cancellationToken = default)
    {
        return Ok(await brands.GetAllAsync(active, cancellationToken));
    }

    [HttpGet("active")]
    public async Task<ActionResult<IReadOnlyList<ActiveBrandResponse>>> GetActiveBrands([FromQuery] int[] brandIds, CancellationToken cancellationToken)
    {
        return Ok(await brands.GetActiveAsync(brandIds, cancellationToken));
    }

    [HttpGet("{brandId}")]
    public async Task<ActionResult<BrandResponse>> GetBrand(int brandId, CancellationToken cancellationToken)
    {
        return Ok(await brands.GetByIdAsync(brandId, cancellationToken));
    }

    [HttpGet("{brandId}/purchase-orders")]
    public async Task<ActionResult<IReadOnlyList<PurchaseOrderResponse>>> GetPurchaseOrders(int brandId, CancellationToken cancellationToken)
    {
        return Ok(await purchaseOrders.GetByBrandAsync(brandId, cancellationToken));
    }

    [HttpGet("{brandId}/campaigns")]
    public async Task<ActionResult<IReadOnlyList<CampaignResponse>>> GetCampaigns(int brandId, CancellationToken cancellationToken)
    {
        return Ok(await campaigns.GetByBrandAsync(brandId, cancellationToken));
    }

    [HttpGet("{brandId}/deliveries")]
    public async Task<ActionResult<IReadOnlyList<DeliveryResponse>>> GetDeliveries(
        int brandId,
        [FromQuery] DeliveriesRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await deliveries.GetByBrandAsync(brandId, request, cancellationToken));
    }

    [HttpGet("{brandId}/invoices")]
    public async Task<ActionResult<InvoicePageResponse>> GetInvoices(
        int brandId,
        [FromQuery] InvoicesRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await invoices.GetPageByBrandAsync(brandId, request, cancellationToken));
    }
}
