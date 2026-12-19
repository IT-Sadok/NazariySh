using Microsoft.Extensions.DependencyInjection;

namespace CompanyManagement.Common.Messaging;

internal sealed class CommandInvoker<TCommand> : CommandInvokerBase
    where TCommand : ICommand
{
    public override Task InvokeAsync(ICommand command, IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        var handler = serviceProvider.GetRequiredService<ICommandHandler<TCommand>>();
        return handler.HandleAsync((TCommand)command, cancellationToken);
    }
}

internal sealed class CommandInvoker<TCommand, TResponse> : CommandInvokerBase<TResponse>
    where TCommand : ICommand<TResponse>
{
    public override Task<TResponse> InvokeAsync(ICommand<TResponse> command, IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        var handler = serviceProvider.GetRequiredService<ICommandHandler<TCommand, TResponse>>();
        return handler.HandleAsync((TCommand)command, cancellationToken);
    }
}
