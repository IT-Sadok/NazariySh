namespace CompanyManagement.Infrastructure.Seeding;

internal sealed record SeedUser(Guid Id, string Name, string Email, string Password, string Role, int[] ClientIds);
