using CompanyManagement.Application.Interfaces;

namespace CompanyManagement.Application.Services;

public class DemoDataService(IDatabaseSeeder seeder) : IDemoDataService
{
    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        await seeder.InitializeAsync(cancellationToken);
    }

    public async Task ResetAsync(CancellationToken cancellationToken)
    {
        await seeder.ResetAsync(cancellationToken);
    }
}
