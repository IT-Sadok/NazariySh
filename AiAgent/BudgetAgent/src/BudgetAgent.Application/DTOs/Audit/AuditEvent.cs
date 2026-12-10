namespace BudgetAgent.Application.DTOs.Audit;

public record AuditEvent(string Id, string RunId, DateTimeOffset At, string Type, object? Data);
