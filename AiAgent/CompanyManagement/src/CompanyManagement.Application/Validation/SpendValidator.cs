using CompanyManagement.Common.Exceptions;


namespace CompanyManagement.Application.Validation;

public static class SpendValidator
{
    public static void EnsureCanSpend(decimal amount, string currency, string expectedCurrency, decimal available)
    {
        if (amount <= 0)
        {
            throw new ValidationException("Amount must be positive.");
        }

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
