using BudgetAgent.Domain.Proposals;

namespace BudgetAgent.Application.Models.Agent;

public record AgentRunRequest(string UserId, string Message, RunTrigger Trigger, string? BrandId = null);
