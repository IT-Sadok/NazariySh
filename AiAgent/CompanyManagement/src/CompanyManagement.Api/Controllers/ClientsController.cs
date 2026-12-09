using CompanyManagement.Application.DTOs.Brands;
using CompanyManagement.Application.DTOs.Campaigns;
using CompanyManagement.Application.DTOs.Clients;
using CompanyManagement.Application.DTOs.PurchaseOrders;
using CompanyManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientsController(
    IClientService clientService,
    IBrandService brandService,
    IPurchaseOrderService purchaseOrderService,
    ICampaignService campaignService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ClientResponse>>> GetClientsAsync(CancellationToken cancellationToken)
    {
        return Ok(await clientService.GetAllAsync(cancellationToken));
    }

    [HttpGet("{clientId}")]
    public async Task<ActionResult<ClientResponse>> GetClientAsync(int clientId, CancellationToken cancellationToken)
    {
        return Ok(await clientService.GetByIdAsync(clientId, cancellationToken));
    }

    [HttpGet("{clientId}/brands")]
    public async Task<ActionResult<IReadOnlyList<BrandResponse>>> GetBrandsAsync(int clientId, CancellationToken cancellationToken)
    {
        await clientService.EnsureExistsAsync(clientId, cancellationToken);
        return Ok(await brandService.GetByClientAsync(clientId, cancellationToken));
    }

    [HttpGet("{clientId}/purchase-orders")]
    public async Task<ActionResult<IReadOnlyList<PurchaseOrderResponse>>> GetPurchaseOrdersAsync(int clientId, CancellationToken cancellationToken)
    {
        await clientService.EnsureExistsAsync(clientId, cancellationToken);
        return Ok(await purchaseOrderService.GetByClientAsync(clientId, cancellationToken));
    }

    [HttpGet("{clientId}/campaigns")]
    public async Task<ActionResult<IReadOnlyList<CampaignResponse>>> GetCampaignsAsync(int clientId, CancellationToken cancellationToken)
    {
        await clientService.EnsureExistsAsync(clientId, cancellationToken);
        return Ok(await campaignService.GetByClientAsync(clientId, cancellationToken));
    }
}
