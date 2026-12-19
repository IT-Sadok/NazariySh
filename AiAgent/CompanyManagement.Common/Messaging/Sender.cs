using System.Collections.Concurrent;

namespace CompanyManagement.Common.Messaging;

internal sealed class Sender(IServiceProvider serviceProvider) : ISender
{
    private static readonly ConcurrentDictionary<(Type Message, Type Response), object> QueryInvokers = new();
    private static readonly ConcurrentDictionary<Type, CommandInvokerBase> CommandInvokers = new();
    private static readonly ConcurrentDictionary<(Type Message, Type Response), object> CommandWithResponseInvokers = new();

    public Task<TResponse> SendAsync<TResponse>(IQuery<TResponse> query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        var invoker = (QueryInvokerBase<TResponse>)QueryInvokers.GetOrAdd(
            (query.GetType(), typeof(TResponse)),
            static key => CreateInvoker(typeof(QueryInvoker<,>), key.Message, key.Response));

        return invoker.InvokeAsync(query, serviceProvider, cancellationToken);
    }

    public Task SendAsync(ICommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        var invoker = CommandInvokers.GetOrAdd(
            command.GetType(),
            static messageType => (CommandInvokerBase)CreateInvoker(typeof(CommandInvoker<>), messageType));

        return invoker.InvokeAsync(command, serviceProvider, cancellationToken);
    }

    public Task<TResponse> SendAsync<TResponse>(ICommand<TResponse> command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        var invoker = (CommandInvokerBase<TResponse>)CommandWithResponseInvokers.GetOrAdd(
            (command.GetType(), typeof(TResponse)),
            static key => CreateInvoker(typeof(CommandInvoker<,>), key.Message, key.Response));

        return invoker.InvokeAsync(command, serviceProvider, cancellationToken);
    }

    private static object CreateInvoker(Type openInvokerType, params Type[] typeArguments)
    {
        return Activator.CreateInstance(openInvokerType.MakeGenericType(typeArguments))!;
    }
}
