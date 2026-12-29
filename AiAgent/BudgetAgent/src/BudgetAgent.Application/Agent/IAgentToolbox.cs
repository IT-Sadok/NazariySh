namespace BudgetAgent.Application.Agent;

public interface IAgentToolbox
{
    Task<IAgentToolSession> OpenAsync(CancellationToken cancellationToken);
}
