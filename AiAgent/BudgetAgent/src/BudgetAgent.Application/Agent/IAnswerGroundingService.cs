using BudgetAgent.Application.Agent.Models;
using BudgetAgent.Domain.Grounding;

namespace BudgetAgent.Application.Agent;

public interface IAnswerGroundingService
{
    GroundingResult Check(string answer, IEnumerable<ToolCallRecord> toolCalls, string userMessage);
}
