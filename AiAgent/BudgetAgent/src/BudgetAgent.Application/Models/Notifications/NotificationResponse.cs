using BudgetAgent.Domain.Enums;

namespace BudgetAgent.Application.Models.Notifications;

public record NotificationResponse(
    int Id,
    DateTimeOffset At,
    NotificationSeverity Severity,
    int BrandId,
    string Title,
    string Message,
    int? ProposalId,
    string? RunId);
