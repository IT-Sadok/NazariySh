using BudgetAgent.Application.Models.Audit;

namespace BudgetAgent.Application.Audit;

public interface IAuditLog
{
    void StartRun(string runId, string userId, object? data = null);

    void Write(string runId, AuditEventType type, object? data = null);

    string? GetRunOwner(string runId);

    IReadOnlyList<AuditEvent> GetRun(string runId);

    IReadOnlyList<AuditEvent> Recent(int limit, string? ownerId = null);
}
