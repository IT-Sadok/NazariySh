using CompanyManagement.Application.DTOs.Campaigns;
using CompanyManagement.Application.DTOs.Orders;
using CompanyManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CampaignsController(
    ICampaignService campaignService,
    ICampaignBudgetService campaignBudgetService,
    IDeliveryService deliveryService) : ControllerBase
{
    [HttpGet("{campaignId}")]
    public async Task<ActionResult<CampaignResponse>> GetCampaignAsync(int campaignId, CancellationToken cancellationToken)
    {
        return Ok(await campaignService.GetByIdAsync(campaignId, cancellationToken));
    }

    [HttpGet("{campaignId}/suppliers/{supplierId}/has-deliveries")]
    public async Task<ActionResult<bool>> HasDeliveriesAsync(int campaignId, int supplierId, CancellationToken cancellationToken)
    {
        return Ok(await deliveryService.ExistsForCampaignSupplierAsync(campaignId, supplierId, cancellationToken));
    }

    [HttpPost("{campaignId}/budget-increases")]
    [ProducesResponseType<ExecutedOrderResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ExecutedOrderResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ExecutedOrderResponse>> IncreaseBudgetAsync(
        int campaignId,
        BudgetIncreaseRequest request,
        [FromHeader(Name = "Idempotency-Key")] string idempotencyKey,
        CancellationToken cancellationToken)
    {
        var result = await campaignBudgetService.IncreaseBudgetAsync(campaignId, request, idempotencyKey, cancellationToken);
        return result.Created ? Created($"/api/orders/{result.Order.Id}", result.Order) : Ok(result.Order);
    }
}
