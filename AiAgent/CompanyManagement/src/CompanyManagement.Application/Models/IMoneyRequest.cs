namespace CompanyManagement.Application.Models;

public interface IMoneyRequest
{
    decimal Amount { get; }

    string Currency { get; }
}
