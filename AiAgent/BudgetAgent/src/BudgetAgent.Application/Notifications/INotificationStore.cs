using BudgetAgent.Application.DTOs.Notifications;

namespace BudgetAgent.Application.Notifications;

public interface INotificationStore
{
    Notification Add(NewNotification notification);

    IReadOnlyList<Notification> List(int? brandId = null);
}
