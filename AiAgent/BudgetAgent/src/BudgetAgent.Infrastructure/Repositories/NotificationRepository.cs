using BudgetAgent.Application.Repositories;
using BudgetAgent.Domain.Entities;
using BudgetAgent.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BudgetAgent.Infrastructure.Repositories;

public class NotificationRepository(BudgetAgentDbContext db) : INotificationRepository
{
    public void Add(Notification notification)
    {
        db.Notifications.Add(notification);
    }

    public async Task<IReadOnlyList<Notification>> GetAllAsync(
        int? brandId,
        IReadOnlyCollection<int> brandIds,
        CancellationToken cancellationToken)
    {
        var query = db.Notifications.AsNoTracking()
            .Where(n => brandIds.Contains(n.BrandId));

        if (brandId is not null)
        {
            query = query.Where(n => n.BrandId == brandId);
        }

        return await query
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
