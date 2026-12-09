namespace BudgetAgent.Application.DTOs.Notifications;

public record NewNotification(
    string Severity,
    int BrandId,
    string Title,
    string Message,
    string? ProposalId = null,
    string? RunId = null);
