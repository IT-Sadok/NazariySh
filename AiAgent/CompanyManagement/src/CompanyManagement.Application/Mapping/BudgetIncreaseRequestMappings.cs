using CompanyManagement.Application.Models.Campaigns;
using CompanyManagement.Application.Models.Orders;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Mapping;

public static class BudgetIncreaseRequestMappings
{
    public static OrderFingerprint ToFingerprint(this BudgetIncreaseRequest request)
    {
        return new OrderFingerprint(OrderKinds.BudgetIncrease, null, request.CampaignId, null, null, null, request.Amount, request.Currency);
    }

    public static OrderDraft ToDraft(this BudgetIncreaseRequest request, int brandId)
    {
        return new OrderDraft(OrderKinds.BudgetIncrease, brandId, request.CampaignId, null, null, null, request.Amount, request.Currency);
    }
}
