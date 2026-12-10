using CompanyManagement.Application.Repositories;
using CompanyManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace CompanyManagement.Infrastructure.Repositories;

public class UnitOfWork(CompanyDbContext dbContext) : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Database.BeginTransactionAsync(cancellationToken);
    }
}
