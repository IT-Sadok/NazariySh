using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Repositories;

public interface IRepository<TEntity>
    where TEntity : BaseEntity
{
    void Add(TEntity entity);

    Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken);
}
