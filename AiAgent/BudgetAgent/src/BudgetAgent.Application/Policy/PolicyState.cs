using BudgetAgent.Domain.Options;
using Microsoft.Extensions.Options;

namespace BudgetAgent.Application.Policy;

public class PolicyState(IOptionsMonitor<PolicyOptions> monitor) : IPolicyState
{
    private volatile object? _killSwitchOverride;

    public PolicyOptions Current
    {
        get
        {
            var options = monitor.CurrentValue;
            if (_killSwitchOverride is not bool killSwitch)
            {
                return options;
            }

            var copy = options.Clone();
            copy.KillSwitch = killSwitch;
            return copy;
        }
    }

    public void SetKillSwitch(bool enabled)
    {
        _killSwitchOverride = enabled;
    }
}
