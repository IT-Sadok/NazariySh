using BudgetAgent.Application.Agent.Models;
using BudgetAgent.Application.Models.Chat;

namespace BudgetAgent.Application.Mapping;

public static class ToolCallRecordMappings
{
    public static ToolCallResponse ToResponse(this ToolCallRecord record)
    {
        return new ToolCallResponse(record.Name, record.IsError);
    }
}
