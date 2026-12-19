using BudgetAgent.Application.Audit;
using BudgetAgent.Application.Budget;
using BudgetAgent.Application.Common;
using BudgetAgent.Application.Mapping;
using BudgetAgent.Application.Models.Audit;
using BudgetAgent.Application.Models.Notifications;
using BudgetAgent.Application.Repositories;
using CompanyManagement.Common.Exceptions;

namespace BudgetAgent.Application.Monitoring;

public class MonitoringService(
    INotificationRepository notificationRepository,
    IAuditLog audit,
    IBudgetDataReader dataReader,
    IUserContext userContext) : IMonitoringService
{
    public async Task<IReadOnlyList<NotificationResponse>> GetNotificationsAsync(int? brandId, CancellationToken cancellationToken)
    {
        var brandIds = await dataReader.ListActiveBrandIdsAsync(userContext.UserId, cancellationToken);
        var found = await notificationRepository.GetAllAsync(brandId, brandIds, cancellationToken);
        return found.Select(n => n.ToResponse()).ToList();
    }

    public IReadOnlyList<AuditEventResponse> GetRun(string runId)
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

        return audit.GetRun(runId).Select(e => e.ToResponse()).ToList();
    }

    public IReadOnlyList<AuditEventResponse> GetRecent(int limit)
    {
        return audit.Recent(limit, userContext.UserId).Select(e => e.ToResponse()).ToList();
    }
}
