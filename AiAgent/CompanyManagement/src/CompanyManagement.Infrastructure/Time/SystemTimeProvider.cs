using CompanyManagement.Application.Interfaces;

namespace CompanyManagement.Infrastructure.Time;

internal sealed class SystemTimeProvider : ITimeProvider
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;

    public DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);
}
