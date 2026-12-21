using Microsoft.Extensions.DependencyInjection;

namespace CompanyManagement.Common.Mediator;

internal sealed class Sender(IServiceProvider serviceProvider) : ISender
{
    public Task SendAsync<TCommand>(TCommand command, CancellationToken cancellationToken)
        where TCommand : ICommand
    {
        ArgumentNullException.ThrowIfNull(command);

        var handler = serviceProvider.GetRequiredService<ICommandHandler<TCommand>>();

        return handler.HandleAsync(command, cancellationToken);
    }

    public Task<TResponse> SendAsync<TCommand, TResponse>(TCommand command, CancellationToken cancellationToken)
        where TCommand : ICommand<TResponse>
    {
        ArgumentNullException.ThrowIfNull(command);

        var handler = serviceProvider.GetRequiredService<ICommandHandler<TCommand, TResponse>>();

        return handler.HandleAsync(command, cancellationToken);
    }

    public Task<TResponse> QueryAsync<TQuery, TResponse>(TQuery query, CancellationToken cancellationToken)
        where TQuery : IQuery<TResponse>
    {
        ArgumentNullException.ThrowIfNull(query);

        var handler = serviceProvider.GetRequiredService<IQueryHandler<TQuery, TResponse>>();

        return handler.HandleAsync(query, cancellationToken);
    }
}
