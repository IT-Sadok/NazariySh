using Microsoft.Extensions.AI;

namespace BudgetAgent.Infrastructure.Llm;

public interface IChatClientFactory
{
    IChatClient Create();
}
