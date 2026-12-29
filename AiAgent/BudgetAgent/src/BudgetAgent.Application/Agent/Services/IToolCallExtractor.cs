using BudgetAgent.Application.Agent.Models;
using Microsoft.Extensions.AI;

namespace BudgetAgent.Application.Agent.Services;

public interface IToolCallExtractor
{
    IReadOnlyList<ToolCallRecord> Extract(IEnumerable<ChatMessage> messages);
}
