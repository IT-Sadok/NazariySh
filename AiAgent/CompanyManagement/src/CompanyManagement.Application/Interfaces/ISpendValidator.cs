namespace CompanyManagement.Application.Interfaces;

public interface ISpendValidator
{
    void EnsureCanSpend(decimal amount, string currency, string expectedCurrency, decimal available);
}
