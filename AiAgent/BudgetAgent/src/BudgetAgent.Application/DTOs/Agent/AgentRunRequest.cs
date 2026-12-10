using BudgetAgent.Domain.Proposals;

namespace BudgetAgent.Application.DTOs.Agent;

public record AgentRunRequest(string UserId, string Message, RunTrigger Trigger, string? BrandId = null);
