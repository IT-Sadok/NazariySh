using CompanyManagement.Application.Tests.Data;
using CompanyManagement.Common.Time;
using CompanyManagement.Infrastructure.Data;

namespace CompanyManagement.Application.Tests.Abstractions;

public abstract class HandlerTestBase : IDisposable
{
    private bool disposed;

    protected HandlerTestBase()
    {
        DbContext = InMemoryDbContextFactory.Create();

        Clock = Substitute.For<ITimeProvider>();
        Clock.Today.Returns(TestDefaults.Today);
        Clock.UtcNow.Returns(TestDefaults.UtcNow);
    }

    protected CompanyDbContext DbContext { get; }

    protected ITimeProvider Clock { get; }

    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposed)
        {
            return;
        }

        if (disposing)
        {
            DbContext.Dispose();
        }

        disposed = true;
    }

    protected async Task SeedAsync(params object[] entities)
    {
        DbContext.AddRange(entities);
        await DbContext.SaveChangesAsync();

        DbContext.ChangeTracker.Clear();
    }
}
