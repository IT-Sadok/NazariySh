namespace BudgetAgent.Application.Audit;

public record AuditEvent(string Id, string RunId, DateTimeOffset At, AuditEventType Type, object? Data);
