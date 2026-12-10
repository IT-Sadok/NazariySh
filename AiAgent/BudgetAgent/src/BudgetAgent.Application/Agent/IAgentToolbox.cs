namespace BudgetAgent.Application.Agent;

public interface IAgentToolbox
{
    Task<IAgentToolSession> OpenAsync(string userId, CancellationToken cancellationToken);
}
