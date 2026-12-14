using BudgetAgent.Application.Audit;
using BudgetAgent.Application.Budget;
using BudgetAgent.Application.Common;
using BudgetAgent.Application.Models.Audit;
using BudgetAgent.Application.Models.Notifications;
using BudgetAgent.Application.Exceptions;
using BudgetAgent.Application.Notifications;
using CompanyManagement.Common.Exceptions;

namespace BudgetAgent.Application.Monitoring;

public class MonitoringService(
    INotificationStore notifications,
    IAuditLog audit,
    IBudgetDataReader dataReader,
    IUserContext userContext) : IMonitoringService
{
    public async Task<IReadOnlyList<Notification>> GetNotificationsAsync(int? brandId, CancellationToken cancellationToken)
    {
        var brands = await dataReader.ListActiveBrandIdsAsync(userContext.UserId, cancellationToken);
        return notifications.List(brandId).Where(n => brands.Contains(n.BrandId)).ToList();
    }

    public IReadOnlyList<AuditEvent> GetRun(string runId)
    {
        var userId = userContext.UserId;
        var owner = audit.GetRunOwner(runId);
        if (owner is null)
        {
            return [];
        }

        if (owner != userId)
        {
            throw new ForbiddenException($"User '{userId}' has no access to run '{runId}'.");
        }

        return audit.GetRun(runId);
    }

    public IReadOnlyList<AuditEvent> GetRecent(int limit)
    {
        return audit.Recent(limit, userContext.UserId);
    }
}
