using CompanyManagement.Application.DTOs.Campaigns;
using CompanyManagement.Application.DTOs.Orders;
using CompanyManagement.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CompanyManagement.Api.Controllers;

[ApiController]
[Route("campaigns")]
public class CampaignsController(
    ICampaignService campaigns,
    ICampaignBudgetService campaignBudgets,
    IDeliveryService deliveries) : ControllerBase
{
    [HttpGet("{campaignId}")]
    public async Task<ActionResult<CampaignResponse>> GetCampaign(int campaignId, CancellationToken cancellationToken)
    {
        return Ok(await campaigns.GetByIdAsync(campaignId, cancellationToken));
    }

    [HttpGet("{campaignId}/suppliers/{supplierId}/has-deliveries")]
    public async Task<ActionResult<bool>> HasDeliveries(int campaignId, int supplierId, CancellationToken cancellationToken)
    {
        return Ok(await deliveries.ExistsForCampaignSupplierAsync(campaignId, supplierId, cancellationToken));
    }

    [HttpPost("{campaignId}/budget-increases")]
    [ProducesResponseType<ExecutedOrderResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ExecutedOrderResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ExecutedOrderResponse>> IncreaseBudget(
        int campaignId,
        BudgetIncreaseRequest request,
        [FromHeader(Name = "Idempotency-Key")] string idempotencyKey,
        CancellationToken cancellationToken)
    {
        var result = await campaignBudgets.IncreaseBudgetAsync(campaignId, request, idempotencyKey, cancellationToken);
        return result.Created ? Created($"/orders/{result.Order.Id}", result.Order) : Ok(result.Order);
    }
}
