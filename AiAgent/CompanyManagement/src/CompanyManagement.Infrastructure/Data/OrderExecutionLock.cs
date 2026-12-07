using CompanyManagement.Application.Interfaces;

namespace CompanyManagement.Infrastructure.Data;

public sealed class OrderExecutionLock : IOrderExecutionLock
{
    // Checking the idempotency key and the available balance, then writing, must not interleave, so orders are
    // placed one at a time per API instance. Several instances would need a database lock or serializable transactions.
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    public Task WaitAsync(CancellationToken cancellationToken)
    {
        return _semaphore.WaitAsync(cancellationToken);
    }

    public void Release()
    {
        _semaphore.Release();
    }
}
