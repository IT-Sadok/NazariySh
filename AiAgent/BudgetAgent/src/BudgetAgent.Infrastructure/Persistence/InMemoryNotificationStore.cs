using System.Collections.Concurrent;
using BudgetAgent.Application.Common;
using BudgetAgent.Application.DTOs.Notifications;
using BudgetAgent.Application.Notifications;
using Microsoft.Extensions.Logging;

namespace BudgetAgent.Infrastructure.Persistence;

internal sealed class InMemoryNotificationStore(ITimeProvider clock, ILogger<InMemoryNotificationStore> logger) : INotificationStore
{
    private readonly ConcurrentQueue<Notification> _items = new();

    public Notification Add(string severity, int brandId, string title, string message, string? proposalId = null, string? runId = null)
    {
        var notification = new Notification($"ntf-{Guid.NewGuid():N}"[..16], clock.UtcNow, severity, brandId, title, message, proposalId, runId);
        _items.Enqueue(notification);
        logger.LogInformation("Notification [{Severity}] {BrandId}: {Title}", severity, brandId, title);
        return notification;
    }

    public IReadOnlyList<Notification> List(int? brandId = null)
    {
        return _items.Where(n => brandId is null || n.BrandId == brandId).Reverse().ToList();
    }
}
