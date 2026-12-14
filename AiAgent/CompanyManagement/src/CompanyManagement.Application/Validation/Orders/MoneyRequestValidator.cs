using CompanyManagement.Application.Models;
using FluentValidation;

namespace CompanyManagement.Application.Validation.Orders;

public abstract class MoneyRequestValidator<T> : AbstractValidator<T>
    where T : IMoneyRequest
{
    protected MoneyRequestValidator()
    {
        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Amount must be positive.");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("Currency is required.");
    }
}
