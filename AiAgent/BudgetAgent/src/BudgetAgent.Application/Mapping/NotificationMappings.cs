using BudgetAgent.Application.Models.Notifications;
using BudgetAgent.Domain.Entities;
using BudgetAgent.Domain.Enums;

namespace BudgetAgent.Application.Mapping;

public static class NotificationMappings
{
    public static NotificationResponse ToResponse(this Notification notification)
    {
        return new NotificationResponse(
            notification.Id,
            notification.CreatedAt,
            notification.Severity,
            notification.BrandId,
            notification.Title,
            notification.Message,
            notification.ProposalId,
            notification.RunId);
    }

    public static Notification ToNotification(
        this Proposal proposal,
        NotificationSeverity severity,
        string title,
        string message,
        DateTimeOffset createdAt)
    {
        return new Notification
        {
            CreatedAt = createdAt,
            Severity = severity,
            BrandId = proposal.BrandId,
            Title = title,
            Message = message,
            ProposalId = proposal.Id,
            RunId = proposal.RunId
        };
    }
}
