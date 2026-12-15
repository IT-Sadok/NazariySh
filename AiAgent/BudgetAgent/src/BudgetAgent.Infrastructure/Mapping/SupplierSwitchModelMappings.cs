using BudgetAgent.Application.Models.Execution;
using BudgetAgent.Infrastructure.CompanyApi.Models;

namespace BudgetAgent.Infrastructure.Mapping;

public static class SupplierSwitchModelMappings
{
    public static SupplierSwitchModel ToModel(this SupplierSwitchRequest request)
    {
        return new SupplierSwitchModel(
            request.BrandId,
            request.FromSupplierId,
            request.ToSupplierId,
            request.Amount,
            request.Currency);
    }
}
