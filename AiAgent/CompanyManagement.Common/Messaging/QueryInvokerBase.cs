namespace CompanyManagement.Common.Messaging;

internal abstract class QueryInvokerBase<TResponse>
{
    public abstract Task<TResponse> InvokeAsync(IQuery<TResponse> query, IServiceProvider serviceProvider, CancellationToken cancellationToken);
}
