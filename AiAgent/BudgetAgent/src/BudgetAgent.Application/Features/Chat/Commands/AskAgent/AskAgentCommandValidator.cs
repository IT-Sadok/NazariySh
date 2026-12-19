using BudgetAgent.Application.Models.Chat;
using FluentValidation;

namespace BudgetAgent.Application.Features.Chat.Commands.AskAgent;

internal sealed class AskAgentCommandValidator : AbstractValidator<AskAgentCommand>
{
    public AskAgentCommandValidator(IValidator<ChatRequest> requestValidator)
    {
        RuleFor(x => x.Request)
            .NotNull()
            .SetValidator(requestValidator);
    }
}
