using BudgetAgent.Application.DTOs.Audit;
using BudgetAgent.Application.DTOs.Notifications;

namespace BudgetAgent.Application.Monitoring;

public interface IMonitoringService
{
    Task<IReadOnlyList<Notification>> GetNotificationsAsync(string userId, int? brandId, CancellationToken cancellationToken);

    IReadOnlyList<AuditEvent> GetRun(string userId, string runId);

    IReadOnlyList<AuditEvent> GetRecent(string userId, int limit);
}
