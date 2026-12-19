using System.Data;
using BudgetAgent.Application.Repositories;
using BudgetAgent.Infrastructure.Data;
using CompanyManagement.Common.Exceptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace BudgetAgent.Infrastructure.Repositories;

public class UnitOfWork(BudgetAgentDbContext db) : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await db.SaveChangesAsync(cancellationToken);
    }

    public void DiscardChanges()
    {
        db.ChangeTracker.Clear();
    }

    public async Task<IDbContextTransaction> BeginTransactionAsync(
        IsolationLevel isolationLevel = IsolationLevel.ReadCommitted,
        CancellationToken cancellationToken = default)
    {
        return await db.Database.BeginTransactionAsync(isolationLevel, cancellationToken);
    }
}
