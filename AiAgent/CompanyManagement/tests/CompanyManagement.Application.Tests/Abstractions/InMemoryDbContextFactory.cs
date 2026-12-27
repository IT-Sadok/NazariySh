using CompanyManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CompanyManagement.Application.Tests.Abstractions;

public static class InMemoryDbContextFactory
{
    public static CompanyDbContext Create()
    {
        var options = new DbContextOptionsBuilder<CompanyDbContext>()
            .UseInMemoryDatabase($"company-management-{Guid.NewGuid()}")
            .ConfigureWarnings(warnings => warnings.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        var context = new CompanyDbContext(options);

        context.Database.EnsureCreated();

        return context;
    }
}
