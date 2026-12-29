using BudgetAgent.Domain.Enums;

namespace BudgetAgent.Application.Agent.Models;

public record AgentLoopResult(string Answer, AgentRunOutcome Outcome, IReadOnlyList<ToolCallRecord> ToolCalls);
