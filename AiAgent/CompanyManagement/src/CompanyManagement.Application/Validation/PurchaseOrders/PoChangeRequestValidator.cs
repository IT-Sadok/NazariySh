using CompanyManagement.Application.Models.PurchaseOrders;
using FluentValidation;

namespace CompanyManagement.Application.Validation.PurchaseOrders;

public class PoChangeRequestValidator : AbstractValidator<PoChangeRequest>
{
    public PoChangeRequestValidator()
    {
        RuleFor(x => x.AddAmount)
            .GreaterThan(0).WithMessage("AddAmount must be positive.");
    }
}
