using CompanyManagement.Application.Models.Orders;
using CompanyManagement.Domain.Enums;

namespace CompanyManagement.Application.Mapping;

public static class SupplierSwitchRequestMappings
{
    public static OrderFingerprint ToFingerprint(this SupplierSwitchRequest request)
    {
        return new OrderFingerprint(OrderKind.SupplierSwitch, request.BrandId, request.CampaignId, null, request.FromSupplierId, request.ToSupplierId, request.Amount, request.Currency);
    }

    public static OrderDraft ToDraft(this SupplierSwitchRequest request)
    {
        return new OrderDraft(OrderKind.SupplierSwitch, request.BrandId, request.CampaignId, null, request.FromSupplierId, request.ToSupplierId, request.Amount, request.Currency);
    }
}
