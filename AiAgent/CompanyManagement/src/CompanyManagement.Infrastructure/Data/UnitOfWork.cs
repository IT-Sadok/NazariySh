using CompanyManagement.Application.Interfaces;

namespace CompanyManagement.Infrastructure.Data;

public class UnitOfWork(CompanyDbContext dbContext) : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
