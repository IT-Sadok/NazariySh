using CompanyManagement.Common.Time;

namespace BudgetAgent.McpServer.Tests.Fakes;

public class FakeTimeProvider(DateTimeOffset utcNow) : ITimeProvider
{
    public DateTimeOffset UtcNow { get; } = utcNow;

    public DateOnly Today => DateOnly.FromDateTime(UtcNow.UtcDateTime);
}
