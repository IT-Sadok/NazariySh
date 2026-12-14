using CompanyManagement.Application.Models.Invoices;
using FluentValidation;

namespace CompanyManagement.Application.Validation.Invoices;

public class NewInvoiceRequestValidator : AbstractValidator<NewInvoiceRequest>
{
    public NewInvoiceRequestValidator()
    {
        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Amount must be positive.");
    }
}
