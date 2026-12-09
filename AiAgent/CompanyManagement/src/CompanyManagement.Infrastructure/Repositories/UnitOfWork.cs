using CompanyManagement.Application.Repositories;
using CompanyManagement.Infrastructure.Data;

namespace CompanyManagement.Infrastructure.Repositories;

public class UnitOfWork(CompanyDbContext dbContext) : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
