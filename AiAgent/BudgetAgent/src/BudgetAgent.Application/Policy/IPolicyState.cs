using BudgetAgent.Domain.Options;

namespace BudgetAgent.Application.Policy;

public interface IPolicyState
{
    PolicyOptions Current { get; }

    void SetKillSwitch(bool enabled);
}
