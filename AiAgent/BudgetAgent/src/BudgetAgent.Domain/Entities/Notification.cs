using BudgetAgent.Domain.Enums;

namespace BudgetAgent.Domain.Entities;

public class Notification : BaseEntity
{
    public DateTimeOffset CreatedAt { get; set; }

    public NotificationSeverity Severity { get; set; }

    public int BrandId { get; set; }

    public string Title { get; set; } = null!;

    public string Message { get; set; } = null!;

    public int? ProposalId { get; set; }

    public string? RunId { get; set; }
}
