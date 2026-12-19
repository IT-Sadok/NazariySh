using System.Globalization;
using BudgetAgent.Application.Options;
using Microsoft.Extensions.Options;

namespace BudgetAgent.Application.Agent;

public class PromptProvider(IOptionsMonitor<PromptOptions> options) : IPromptProvider
{
    public string Version => options.CurrentValue.Version;

    public string System(DateTimeOffset now)
    {
        var today = now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        return Join(options.CurrentValue.System).Replace("{today}", today, StringComparison.Ordinal);
    }

    public string GroundingCorrection(IEnumerable<string> figures)
    {
        return Join(options.CurrentValue.GroundingCorrection)
            .Replace("{figures}", string.Join(", ", figures), StringComparison.Ordinal);
    }

    private static string Join(string[] lines)
    {
        return string.Join('\n', lines);
    }
}
