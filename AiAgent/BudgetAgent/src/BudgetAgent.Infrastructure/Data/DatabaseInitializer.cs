using BudgetAgent.Application.Common;
using Microsoft.EntityFrameworkCore;

namespace BudgetAgent.Infrastructure.Data;

public class DatabaseInitializer(BudgetAgentDbContext db) : IDatabaseInitializer
{
    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        await db.Database.MigrateAsync(cancellationToken);
    }
}
