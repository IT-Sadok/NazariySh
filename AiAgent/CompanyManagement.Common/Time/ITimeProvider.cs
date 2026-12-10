namespace CompanyManagement.Common.Time;

public interface ITimeProvider
{
    DateTimeOffset UtcNow { get; }

    DateOnly Today { get; }
}
