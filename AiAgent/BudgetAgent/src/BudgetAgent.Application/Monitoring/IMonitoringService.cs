using BudgetAgent.Application.Models.Audit;
using BudgetAgent.Application.Models.Notifications;

namespace BudgetAgent.Application.Monitoring;

public interface IMonitoringService
{
    Task<IReadOnlyList<NotificationResponse>> GetNotificationsAsync(int? brandId, CancellationToken cancellationToken);

    IReadOnlyList<AuditEventResponse> GetRun(string runId);

    IReadOnlyList<AuditEventResponse> GetRecent(int limit);
}
