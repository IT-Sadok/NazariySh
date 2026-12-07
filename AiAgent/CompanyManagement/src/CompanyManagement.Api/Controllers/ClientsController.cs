using CompanyManagement.Application.DTOs.Brands;
using CompanyManagement.Application.DTOs.Campaigns;
using CompanyManagement.Application.DTOs.Clients;
using CompanyManagement.Application.DTOs.PurchaseOrders;
using CompanyManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers;

[ApiController]
[Route("clients")]
public class ClientsController(
    IClientService clients,
    IBrandService brands,
    IPurchaseOrderService purchaseOrders,
    ICampaignService campaigns) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ClientResponse>>> GetClients(CancellationToken cancellationToken)
    {
        return Ok(await clients.GetAllAsync(cancellationToken));
    }

    [HttpGet("{clientId}")]
    public async Task<ActionResult<ClientResponse>> GetClient(int clientId, CancellationToken cancellationToken)
    {
        return Ok(await clients.GetByIdAsync(clientId, cancellationToken));
    }

    [HttpGet("{clientId}/brands")]
    public async Task<ActionResult<IReadOnlyList<BrandResponse>>> GetBrands(int clientId, CancellationToken cancellationToken)
    {
        await clients.EnsureExistsAsync(clientId, cancellationToken);
        return Ok(await brands.GetByClientAsync(clientId, cancellationToken));
    }

    [HttpGet("{clientId}/purchase-orders")]
    public async Task<ActionResult<IReadOnlyList<PurchaseOrderResponse>>> GetPurchaseOrders(int clientId, CancellationToken cancellationToken)
    {
        await clients.EnsureExistsAsync(clientId, cancellationToken);
        return Ok(await purchaseOrders.GetByClientAsync(clientId, cancellationToken));
    }

    [HttpGet("{clientId}/campaigns")]
    public async Task<ActionResult<IReadOnlyList<CampaignResponse>>> GetCampaigns(int clientId, CancellationToken cancellationToken)
    {
        await clients.EnsureExistsAsync(clientId, cancellationToken);
        return Ok(await campaigns.GetByClientAsync(clientId, cancellationToken));
    }
}
