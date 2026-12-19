using CompanyManagement.Application.Repositories;
using CompanyManagement.Domain.Entities;
using CompanyManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.Infrastructure.Repositories;

public abstract class Repository<TEntity>(CompanyDbContext dbContext) : IRepository<TEntity>
    where TEntity : BaseEntity
{
    protected CompanyDbContext DbContext { get; } = dbContext;

    public void Add(TEntity entity)
    {
        DbContext.Set<TEntity>().Add(entity);
    }

    public virtual async Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await DbContext.Set<TEntity>().AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken)
    {
        return await DbContext.Set<TEntity>()
            .AnyAsync(e => e.Id == id, cancellationToken);
    }
}
