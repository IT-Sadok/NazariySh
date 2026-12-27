using CompanyManagement.Application.Validation.Auth;
using FluentValidation;

namespace CompanyManagement.Application.Features.Auth.Commands.Register;

internal sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    private const int MaximumNameLength = 100;
    private const int MaximumEmailLength = 255;

    public RegisterCommandValidator()
    {
        RuleFor(x => x.Request.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(MaximumNameLength).WithMessage($"Name must be at most {MaximumNameLength} characters.");

        RuleFor(x => x.Request.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email format.")
            .MaximumLength(MaximumEmailLength);

        RuleFor(x => x.Request.Password)
            .MustBeStrongPassword();
    }
}
