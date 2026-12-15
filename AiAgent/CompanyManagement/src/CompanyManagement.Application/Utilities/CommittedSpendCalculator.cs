using CompanyManagement.Application.Interfaces;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Utilities;

public class CommittedSpendCalculator : ICommittedSpendCalculator
{
    // A placement order stays committed until that placement has delivered its amount after the order date.
    public decimal Outstanding(IEnumerable<ExecutedOrder> placementOrders, IReadOnlyList<DeliveryRecord> deliveries)
    {
        return placementOrders
            .Where(o => o.PlacementId is not null)
            .GroupBy(o => o.PlacementId!.Value)
            .Sum(placement =>
            {
                var orderedOn = DateOnly.FromDateTime(placement.Min(o => o.CreatedAt).UtcDateTime);
                var deliveredSince = deliveries
                    .Where(d => d.PlacementId == placement.Key && d.Date > orderedOn)
                    .Sum(d => d.Cost);

                return Math.Max(0m, placement.Sum(o => o.Amount) - deliveredSince);
            });
    }
}
