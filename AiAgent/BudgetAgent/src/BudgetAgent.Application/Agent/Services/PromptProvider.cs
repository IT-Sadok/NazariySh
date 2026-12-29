using System.Globalization;
using BudgetAgent.Domain.Options;
using Microsoft.Extensions.Options;

namespace BudgetAgent.Application.Agent.Services;

internal sealed class PromptProvider(IOptionsMonitor<PromptOptions> options, TimeProvider timeProvider) : IPromptProvider
{
    private const string TodayPlaceholder = "{today}";
    private const string DateFormat = "yyyy-MM-dd";

    public string BuildSystemPrompt()
    {
        var today = timeProvider.GetUtcNow().ToString(DateFormat, CultureInfo.InvariantCulture);

        return string.Join('\n', options.CurrentValue.System)
            .Replace(TodayPlaceholder, today, StringComparison.Ordinal);
    }
}
