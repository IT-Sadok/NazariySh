using CompanyManagement.Application.Models.Orders;
using FluentValidation;

namespace CompanyManagement.Application.Validation.Orders;

public class SupplierSwitchRequestValidator : MoneyRequestValidator<SupplierSwitchRequest>
{
    public SupplierSwitchRequestValidator()
    {
        RuleFor(x => x.ToSupplierId)
            .NotEqual(x => x.FromSupplierId).WithMessage("FromSupplierId and ToSupplierId must be different.");
    }
}
