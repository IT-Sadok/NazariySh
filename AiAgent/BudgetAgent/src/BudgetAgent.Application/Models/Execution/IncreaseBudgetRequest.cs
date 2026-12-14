using BudgetAgent.Application.Common;
using BudgetAgent.Domain.Models;

namespace BudgetAgent.Application.Models.Execution;

public record IncreaseBudgetRequest(int CampaignId, decimal Amount, string Currency)
{
    public static IncreaseBudgetRequest From(ProposedAction action)
    {
        return new IncreaseBudgetRequest(
            RequestGuard.RequiredId(action.CampaignId),
            action.Amount,
            action.Currency);
    }
}
