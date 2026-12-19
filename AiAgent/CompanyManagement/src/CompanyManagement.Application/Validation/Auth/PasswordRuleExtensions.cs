using FluentValidation;

namespace CompanyManagement.Application.Validation.Auth;

public static class PasswordRuleExtensions
{
    private const int MinimumLength = 8;
    private const int MaximumLength = 100;

    public static IRuleBuilderOptions<T, string> MustBeStrongPassword<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(MinimumLength).WithMessage($"Password must be at least {MinimumLength} characters.")
            .MaximumLength(MaximumLength).WithMessage($"Password must be at most {MaximumLength} characters.")
            .Matches("[A-Z]").WithMessage("Password must contain an uppercase letter.")
            .Matches("[a-z]").WithMessage("Password must contain a lowercase letter.")
            .Matches("[0-9]").WithMessage("Password must contain a digit.")
            .Matches("[^a-zA-Z0-9]").WithMessage("Password must contain a special character.");
    }
}
