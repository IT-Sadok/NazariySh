namespace BudgetAgent.Application.Models.Execution;

public record PlacementOrderRequest(
    int BrandId,
    int CampaignId, 
    int PlacementId, 
    decimal Amount, 
    string Currency);
