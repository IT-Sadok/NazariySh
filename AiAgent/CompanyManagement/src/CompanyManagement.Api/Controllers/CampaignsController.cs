using CompanyManagement.Application.DTOs.Campaigns;
using CompanyManagement.Application.DTOs.Orders;
using CompanyManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CompanyManagement.Api.DTOs;

namespace CompanyManagement.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class CampaignsController(
    ICampaignService campaignService,
    ICampaignBudgetService campaignBudgetService,
    IDeliveryService deliveryService,
    ISupplierSwitchService supplierSwitchService,
    IPlacementOrderService placementOrderService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetCampaignsAsync([FromQuery] CampaignsQueryRequest request, CancellationToken cancellationToken)
    {
        return Ok(await campaignService.GetAllAsync(request, cancellationToken));
    }

    [HttpGet("{campaignId}")]
    public async Task<IActionResult> GetCampaignAsync(int campaignId, CancellationToken cancellationToken)
    {
        return Ok(await campaignService.GetByIdAsync(campaignId, cancellationToken));
    }

    [HttpGet("{campaignId}/suppliers/{supplierId}/has-deliveries")]
    public async Task<IActionResult> HasDeliveriesAsync(int campaignId, int supplierId, CancellationToken cancellationToken)
    {
        return Ok(await deliveryService.ExistsForCampaignSupplierAsync(campaignId, supplierId, cancellationToken));
    }

    [HttpPost("{campaignId}/budget-increases")]
    [ProducesResponseType<ExecutedOrderResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ExecutedOrderResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> IncreaseBudgetAsync(
        int campaignId,
        BudgetIncreaseModel model,
        [FromHeader(Name = "Idempotency-Key")] string idempotencyKey,
        CancellationToken cancellationToken)
    {
        var request = new BudgetIncreaseRequest(campaignId, model.Amount, model.Currency);
        var result = await campaignBudgetService.IncreaseBudgetAsync(request, idempotencyKey, cancellationToken);
        return ToActionResult(result);
    }

    [HttpPost("{campaignId}/order-placement")]
    [ProducesResponseType<ExecutedOrderResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ExecutedOrderResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> OrderPlacementAsync(
        int campaignId,
        PlacementOrderModel model,
        [FromHeader(Name = "Idempotency-Key")] string idempotencyKey,
        CancellationToken cancellationToken)
    {
        var request = new PlacementOrderRequest(model.BrandId, campaignId, model.PlacementId, model.Amount, model.Currency);
        var result = await placementOrderService.OrderAsync(request, idempotencyKey, cancellationToken);
        return ToActionResult(result);
    }

    [HttpPost("{campaignId}/switch-supplier")]
    [ProducesResponseType<ExecutedOrderResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ExecutedOrderResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> SwitchSupplierAsync(
        int campaignId,
        SupplierSwitchModel model,
        [FromHeader(Name = "Idempotency-Key")] string idempotencyKey,
        CancellationToken cancellationToken)
    {
        var request = new SupplierSwitchRequest(model.BrandId, campaignId, model.FromSupplierId, model.ToSupplierId, model.Amount, model.Currency);
        var result = await supplierSwitchService.SwitchAsync(request, idempotencyKey, cancellationToken);
        return ToActionResult(result);
    }

    private IActionResult ToActionResult(OrderResult result)
    {
        return result.Created
            ? Created($"/api/orders/{result.Order.Id}", result.Order)
            : Ok(result.Order);
    }
}
