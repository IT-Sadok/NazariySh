namespace BudgetAgent.Application.Common;

public interface ITimeProvider
{
    DateTimeOffset UtcNow { get; }
}
