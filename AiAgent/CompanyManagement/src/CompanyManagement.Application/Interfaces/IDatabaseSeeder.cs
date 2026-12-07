namespace CompanyManagement.Application.Interfaces;

public interface IDatabaseSeeder
{
    Task InitializeAsync(CancellationToken cancellationToken);

    Task ResetAsync(CancellationToken cancellationToken);
}
