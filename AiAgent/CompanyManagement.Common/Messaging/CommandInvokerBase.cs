namespace CompanyManagement.Common.Messaging;

internal abstract class CommandInvokerBase
{
    public abstract Task InvokeAsync(ICommand command, IServiceProvider serviceProvider, CancellationToken cancellationToken);
}

internal abstract class CommandInvokerBase<TResponse>
{
    public abstract Task<TResponse> InvokeAsync(ICommand<TResponse> command, IServiceProvider serviceProvider, CancellationToken cancellationToken);
}
