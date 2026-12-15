using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Interfaces;

public interface ICommittedSpendCalculator
{
    decimal Outstanding(IEnumerable<ExecutedOrder> placementOrders, IReadOnlyList<DeliveryRecord> deliveries);
}
