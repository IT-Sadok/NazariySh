using CompanyManagement.Application.DTOs.PurchaseOrders;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Common.Exceptions;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Services;

public class PoBalanceService(
    IPurchaseOrderRepository purchaseOrders,
    ICampaignRepository campaigns,
    IDeliveryRepository deliveries) : IPoBalanceService
{
    public async Task<PoBalance> GetAsync(int poId, CancellationToken cancellationToken)
    {
        var po = await purchaseOrders.FindAsync(poId, cancellationToken)
            ?? throw new NotFoundException($"PO '{poId}' was not found.");

        return await GetAsync(po, cancellationToken);
    }

    public async Task<PoBalance> GetAsync(PurchaseOrder po, CancellationToken cancellationToken)
    {
        var allocated = await campaigns.SumBudgetsByPoAsync(po.Id, cancellationToken);
        var delivered = await deliveries.SumCostByBrandAsync(po.BrandId, po.StartDate, po.EndDate, cancellationToken);

        return new PoBalance(po.Total, allocated, delivered);
    }
}
