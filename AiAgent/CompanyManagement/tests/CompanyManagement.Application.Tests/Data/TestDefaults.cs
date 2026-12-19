namespace CompanyManagement.Application.Tests.Data;

public static class TestDefaults
{
    public static readonly DateOnly Today = new(2026, 12, 15);
    public static readonly DateTimeOffset UtcNow = new(2026, 12, 15, 12, 0, 0, TimeSpan.Zero);
}
