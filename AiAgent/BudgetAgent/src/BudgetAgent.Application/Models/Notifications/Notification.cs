namespace BudgetAgent.Application.Models.Notifications;

public record Notification(
    string Id,
    DateTimeOffset At,
    string Severity,
    int BrandId,
    string Title,
    string Message,
    string? ProposalId,
    string? RunId);
