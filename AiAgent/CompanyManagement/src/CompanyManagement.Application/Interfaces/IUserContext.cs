namespace CompanyManagement.Application.Interfaces;

public interface IUserContext
{
    Guid UserId { get; }

    bool HasAllClientsAccess { get; }
}
