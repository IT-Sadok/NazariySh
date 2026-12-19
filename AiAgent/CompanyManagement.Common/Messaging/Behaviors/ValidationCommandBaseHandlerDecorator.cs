using FluentValidation;

namespace CompanyManagement.Common.Messaging.Behaviors;

internal sealed class ValidationCommandBaseHandlerDecorator<TCommand>(
    ICommandHandler<TCommand> innerHandler,
    IEnumerable<IValidator<TCommand>> validators)
    : ICommandHandler<TCommand>
    where TCommand : ICommand
{
    public async Task HandleAsync(TCommand command, CancellationToken cancellationToken)
    {
        await validators.ValidateAllAndThrowAsync(command, cancellationToken);
        await innerHandler.HandleAsync(command, cancellationToken);
    }
}
