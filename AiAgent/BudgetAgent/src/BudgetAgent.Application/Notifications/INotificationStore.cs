using BudgetAgent.Application.DTOs.Notifications;

namespace BudgetAgent.Application.Notifications;

public interface INotificationStore
{
    Notification Add(string severity, int brandId, string title, string message, string? proposalId = null, string? runId = null);

    IReadOnlyList<Notification> List(int? brandId = null);
}
