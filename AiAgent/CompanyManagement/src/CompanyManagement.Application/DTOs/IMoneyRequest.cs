namespace CompanyManagement.Application.DTOs;

public interface IMoneyRequest
{
    decimal Amount { get; }

    string Currency { get; }
}
