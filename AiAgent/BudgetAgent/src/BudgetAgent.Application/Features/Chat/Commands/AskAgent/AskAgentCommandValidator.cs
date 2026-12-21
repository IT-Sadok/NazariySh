using FluentValidation;

namespace BudgetAgent.Application.Features.Chat.Commands.AskAgent;

internal sealed class AskAgentCommandValidator : AbstractValidator<AskAgentCommand>
{
    public const int MaxMessageLength = 4000;

    public AskAgentCommandValidator()
    {
        RuleFor(x => x.Request.Message)
            .NotEmpty().WithMessage("Message is required.")
            .MaximumLength(MaxMessageLength).WithMessage($"Message must be at most {MaxMessageLength} characters.");
    }
}
