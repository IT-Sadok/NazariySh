namespace BudgetAgent.Application.Models.Notifications;

public record NewNotification(
    string Severity,
    int BrandId,
    string Title,
    string Message,
    string? ProposalId = null,
    string? RunId = null);
