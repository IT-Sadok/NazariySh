using CompanyManagement.Api.Models;
using CompanyManagement.Application.Models.Orders;

namespace CompanyManagement.Api.Mapping;

public static class SupplierSwitchModelMappings
{
    public static SupplierSwitchRequest ToRequest(this SupplierSwitchModel model, int campaignId)
    {
        return new SupplierSwitchRequest(model.BrandId, campaignId, model.FromSupplierId, model.ToSupplierId, model.Amount, model.Currency);
    }
}
