namespace CompanyManagement.Application.Interfaces;

public interface IUserContext
{
    string UserId { get; }

    bool HasAllClientsAccess { get; }
}
