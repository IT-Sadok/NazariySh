using Microsoft.Extensions.AI;

namespace BudgetAgent.Application.Agent;

public interface IAgentToolSession : IAsyncDisposable
{
    IReadOnlyList<AITool> Tools { get; }
}
