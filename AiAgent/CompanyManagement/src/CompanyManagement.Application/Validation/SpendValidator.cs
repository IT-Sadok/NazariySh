using CompanyManagement.Application.Interfaces;
using CompanyManagement.Common.Exceptions;

namespace CompanyManagement.Application.Validation;

public class SpendValidator : ISpendValidator
{
    public void EnsureCanSpend(decimal amount, string currency, string expectedCurrency, decimal available)
    {
        if (!string.Equals(currency, expectedCurrency, StringComparison.OrdinalIgnoreCase))
        {
            throw new ValidationException($"Currency must be {expectedCurrency}.");
        }

        if (amount > available)
        {
            throw new ConflictException($"Amount {amount} exceeds the available {available} {expectedCurrency}.");
        }
    }
}
