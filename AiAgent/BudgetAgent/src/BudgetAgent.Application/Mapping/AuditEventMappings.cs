using BudgetAgent.Application.Audit;
using BudgetAgent.Application.Models.Audit;

namespace BudgetAgent.Application.Mapping;

public static class AuditEventMappings
{
    public static AuditEventResponse ToResponse(this AuditEvent auditEvent)
    {
        return new AuditEventResponse(
            auditEvent.Id,
            auditEvent.RunId,
            auditEvent.At,
            auditEvent.Type,
            auditEvent.Data);
    }
}
