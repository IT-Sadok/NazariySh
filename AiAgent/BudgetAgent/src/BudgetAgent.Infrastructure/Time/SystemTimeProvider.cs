using BudgetAgent.Application.Common;

namespace BudgetAgent.Infrastructure.Time;

internal sealed class SystemTimeProvider : ITimeProvider
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
