using Microsoft.Extensions.DependencyInjection;

namespace CompanyManagement.Common.Messaging;

internal sealed class QueryInvoker<TQuery, TResponse> : QueryInvokerBase<TResponse>
    where TQuery : IQuery<TResponse>
{
    public override Task<TResponse> InvokeAsync(IQuery<TResponse> query, IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        var handler = serviceProvider.GetRequiredService<IQueryHandler<TQuery, TResponse>>();
        return handler.HandleAsync((TQuery)query, cancellationToken);
    }
}
