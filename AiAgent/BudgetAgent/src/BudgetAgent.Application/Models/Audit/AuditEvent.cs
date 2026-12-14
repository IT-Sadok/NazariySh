using BudgetAgent.Application.Audit;

namespace BudgetAgent.Application.Models.Audit;

public record AuditEvent(string Id, string RunId, DateTimeOffset At, AuditEventType Type, object? Data);
