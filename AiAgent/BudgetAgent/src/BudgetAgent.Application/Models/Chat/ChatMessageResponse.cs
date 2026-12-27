using BudgetAgent.Application.Agent.Models;
using BudgetAgent.Domain.Enums;

namespace BudgetAgent.Application.Models.Chat;

public record ChatMessageResponse(
    string Answer,
    AgentRunOutcome Outcome,
    RunUsage Usage,
    IReadOnlyList<ToolCallResponse> ToolCalls);
