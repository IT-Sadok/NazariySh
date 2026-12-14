using System.Collections.Concurrent;
using BudgetAgent.Application.Models.Notifications;
using BudgetAgent.Application.Notifications;
using CompanyManagement.Common.Time;
using Microsoft.Extensions.Logging;

namespace BudgetAgent.Infrastructure.Persistence;

internal sealed class InMemoryNotificationStore(ITimeProvider clock, ILogger<InMemoryNotificationStore> logger) : INotificationStore
{
    private readonly ConcurrentQueue<Notification> _items = new();

    public Notification Add(NewNotification newNotification)
    {
        var notification = new Notification($"ntf-{Guid.NewGuid():N}"[..16], clock.UtcNow, newNotification.Severity, newNotification.BrandId, newNotification.Title, newNotification.Message, newNotification.ProposalId, newNotification.RunId);
        _items.Enqueue(notification);
        logger.LogInformation("Notification [{Severity}] {BrandId}: {Title}", newNotification.Severity, newNotification.BrandId, newNotification.Title);
        return notification;
    }

    public IReadOnlyList<Notification> List(int? brandId = null)
    {
        return _items.Where(n => brandId is null || n.BrandId == brandId).Reverse().ToList();
    }
}
