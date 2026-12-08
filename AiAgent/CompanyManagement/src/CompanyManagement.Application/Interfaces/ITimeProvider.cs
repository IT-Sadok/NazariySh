namespace CompanyManagement.Application.Interfaces;

public interface ITimeProvider
{
    DateTimeOffset UtcNow { get; }

    DateOnly Today { get; }
}
