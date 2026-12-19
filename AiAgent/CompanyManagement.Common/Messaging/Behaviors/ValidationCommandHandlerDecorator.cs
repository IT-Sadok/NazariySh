using FluentValidation;

namespace CompanyManagement.Common.Messaging.Behaviors;

internal sealed class ValidationCommandHandlerDecorator<TCommand, TResponse>(
    ICommandHandler<TCommand, TResponse> innerHandler,
    IEnumerable<IValidator<TCommand>> validators)
    : ICommandHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    public async Task<TResponse> HandleAsync(TCommand command, CancellationToken cancellationToken)
    {
        await validators.ValidateAllAndThrowAsync(command, cancellationToken);
        return await innerHandler.HandleAsync(command, cancellationToken);
    }
}
