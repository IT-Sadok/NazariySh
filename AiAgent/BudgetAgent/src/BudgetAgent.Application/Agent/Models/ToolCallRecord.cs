namespace BudgetAgent.Application.Agent.Models;

public record ToolCallRecord(string CallId, string Name, string Arguments, string Result, bool IsError);
