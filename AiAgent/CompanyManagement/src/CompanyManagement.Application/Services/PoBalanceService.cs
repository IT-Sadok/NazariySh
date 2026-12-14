using CompanyManagement.Application.Models.PurchaseOrders;
using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Common.Exceptions;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Services;

public class PoBalanceService(
    IPurchaseOrderRepository purchaseOrderRepository,
    ICampaignRepository campaignRepository,
    IDeliveryRepository deliveryRepository) : IPoBalanceService
{
    public async Task<PoBalance> GetAsync(int poId, CancellationToken cancellationToken)
    {
        var po = await purchaseOrderRepository.GetByIdAsync(poId, cancellationToken)
            ?? throw new NotFoundException($"PO '{poId}' was not found.");

        return await GetAsync(po, cancellationToken);
    }

    public async Task<PoBalance> GetAsync(PurchaseOrder po, CancellationToken cancellationToken)
    {
        var allocated = await campaignRepository.SumBudgetsByPoAsync(po.Id, cancellationToken);
        var delivered = await deliveryRepository.SumCostByBrandAsync(po.BrandId, po.StartDate, po.EndDate, cancellationToken);

        return new PoBalance(po.Total, allocated, delivered);
    }

    public async Task<IReadOnlyDictionary<int, PoBalance>> GetAllAsync(IReadOnlyCollection<PurchaseOrder> pos, CancellationToken cancellationToken)
    {
        if (pos.Count == 0)
        {
            return new Dictionary<int, PoBalance>();
        }

        var poIds = pos.Select(p => p.Id).ToList();
        var allocated = await campaignRepository.SumBudgetsByPosAsync(poIds, cancellationToken);
        var delivered = await deliveryRepository.SumCostByPosAsync(poIds, cancellationToken);

        return pos.ToDictionary(
            p => p.Id,
            p => new PoBalance(p.Total, allocated.GetValueOrDefault(p.Id), delivered.GetValueOrDefault(p.Id)));
    }
}
