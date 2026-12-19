using BudgetAgent.Application.Models.Agent;
using FluentValidation;

namespace BudgetAgent.Application.Validation.Agent;

public class AgentRunRequestValidator : AbstractValidator<AgentRunRequest>
{
    public const int MaxMessageLength = 4000;

    public AgentRunRequestValidator()
    {
        RuleFor(x => x.Message)
            .NotEmpty().WithMessage("Message is required.")
            .MaximumLength(MaxMessageLength).WithMessage($"Message must be at most {MaxMessageLength} characters.");
    }
}
