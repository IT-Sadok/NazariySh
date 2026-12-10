using CompanyManagement.Common.Auth;

namespace CompanyManagement.Infrastructure.Seeding;

internal static class SeedUsers
{
    public static readonly SeedUser Planner1 = new(
        Guid.Parse("00000000-0000-0000-0000-000000000001"),
        "planner-1",
        "planner-1@company.local",
        "Planner1!Pass",
        AuthRoles.User,
        [SeedData.HealthCo, SeedData.NovaMed]);

    public static readonly SeedUser Planner2 = new(
        Guid.Parse("00000000-0000-0000-0000-000000000002"),
        "planner-2",
        "planner-2@company.local",
        "Planner2!Pass",
        AuthRoles.User,
        [SeedData.NovaMed]);

    public static readonly SeedUser SystemAgent = new(
        Guid.Parse("00000000-0000-0000-0000-000000000003"),
        "system-agent",
        "system-agent@company.local",
        "SystemAgent!Pass1",
        AuthRoles.SystemAgent,
        []);

    public static readonly IReadOnlyList<SeedUser> All = [Planner1, Planner2, SystemAgent];

    public static readonly IReadOnlyList<string> Roles = [AuthRoles.User, AuthRoles.SystemAgent];
}
