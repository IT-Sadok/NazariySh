using CompanyManagement.Application.Models.PurchaseOrders;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Interfaces;

public interface IPoBalanceService
{
    Task<PoBalance> GetAsync(int poId, CancellationToken cancellationToken);

    Task<PoBalance> GetAsync(PurchaseOrder po, CancellationToken cancellationToken);

    Task<IReadOnlyDictionary<int, PoBalance>> GetAllAsync(IReadOnlyCollection<PurchaseOrder> pos, CancellationToken cancellationToken);
}
