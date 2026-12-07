namespace CompanyManagement.Application.Interfaces;

public interface IOrderExecutionLock
{
    Task WaitAsync(CancellationToken cancellationToken);

    void Release();
}
