using BudgetAgent.Api.Models;
using BudgetAgent.Application.Models.Agent;
using BudgetAgent.Domain.Proposals;

namespace BudgetAgent.Api.Mapping;

public static class ChatRequestMappings
{
    public static AgentRunRequest ToRunRequest(this ChatRequest request, string userId)
    {
        return new AgentRunRequest(userId, request.Message, RunTrigger.OnDemand);
    }
}
