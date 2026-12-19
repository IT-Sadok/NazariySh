namespace CompanyManagement.Application.Interfaces;

public interface IDemoDataService
{
    Task InitializeAsync(CancellationToken cancellationToken);

    Task ResetAsync(CancellationToken cancellationToken);
}
