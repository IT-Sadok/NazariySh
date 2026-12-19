using BudgetAgent.Application.Audit;

namespace BudgetAgent.Application.Models.Audit;

public record AuditEventResponse(string Id, string RunId, DateTimeOffset At, AuditEventType Type, object? Data);
