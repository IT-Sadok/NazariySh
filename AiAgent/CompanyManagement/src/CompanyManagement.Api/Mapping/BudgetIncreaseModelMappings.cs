using CompanyManagement.Api.Models;
using CompanyManagement.Application.Models.Campaigns;

namespace CompanyManagement.Api.Mapping;

public static class BudgetIncreaseModelMappings
{
    public static BudgetIncreaseRequest ToRequest(this BudgetIncreaseModel model, int campaignId)
    {
        return new BudgetIncreaseRequest(campaignId, model.Amount, model.Currency);
    }
}
