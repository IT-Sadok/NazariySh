using BudgetAgent.Application.DTOs.Audit;
using BudgetAgent.Application.DTOs.Notifications;

namespace BudgetAgent.Application.Monitoring;

public interface IMonitoringService
{
    Task<IReadOnlyList<Notification>> GetNotificationsAsync(int? brandId, CancellationToken cancellationToken);

    IReadOnlyList<AuditEvent> GetRun(string runId);

    IReadOnlyList<AuditEvent> GetRecent(int limit);
}
