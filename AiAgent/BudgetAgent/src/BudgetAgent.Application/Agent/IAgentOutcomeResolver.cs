using BudgetAgent.Domain.Enums;
using Microsoft.Extensions.AI;

namespace BudgetAgent.Application.Agent;

public interface IAgentOutcomeResolver
{
    AgentRunOutcome Resolve(ChatResponse response);
}
