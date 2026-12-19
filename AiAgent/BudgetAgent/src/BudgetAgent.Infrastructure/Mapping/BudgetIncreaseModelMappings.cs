using BudgetAgent.Application.Models.Execution;
using BudgetAgent.Infrastructure.CompanyApi.Models;

namespace BudgetAgent.Infrastructure.Mapping;

public static class BudgetIncreaseModelMappings
{
    public static BudgetIncreaseModel ToModel(this IncreaseBudgetRequest request)
    {
        return new BudgetIncreaseModel(request.Amount, request.Currency);
    }
}
