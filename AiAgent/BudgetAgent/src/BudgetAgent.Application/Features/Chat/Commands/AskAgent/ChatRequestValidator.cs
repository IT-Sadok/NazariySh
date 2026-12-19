using BudgetAgent.Application.Models.Chat;
using FluentValidation;

namespace BudgetAgent.Application.Features.Chat.Commands.AskAgent;

internal sealed class ChatRequestValidator : AbstractValidator<ChatRequest>
{
    public const int MaxMessageLength = 4000;

    public ChatRequestValidator()
    {
        RuleFor(x => x.Message)
            .NotEmpty().WithMessage("Message is required.")
            .MaximumLength(MaxMessageLength).WithMessage($"Message must be at most {MaxMessageLength} characters.");
    }
}
