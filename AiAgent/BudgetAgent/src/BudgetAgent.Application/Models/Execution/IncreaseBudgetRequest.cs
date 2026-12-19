namespace BudgetAgent.Application.Models.Execution;

public record IncreaseBudgetRequest(
    int CampaignId,
    decimal Amount,
    string Currency);
