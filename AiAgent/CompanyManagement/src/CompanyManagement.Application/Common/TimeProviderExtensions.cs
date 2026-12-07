namespace CompanyManagement.Application.Common;

public static class TimeProviderExtensions
{
    public static DateOnly GetToday(this TimeProvider timeProvider)
    {
        return DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
    }
}
