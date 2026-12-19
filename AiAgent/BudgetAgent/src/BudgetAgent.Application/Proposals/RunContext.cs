using BudgetAgent.Domain.Enums;

namespace BudgetAgent.Application.Proposals;

public record RunContext(string RunId, string UserId, RunTrigger Trigger);
