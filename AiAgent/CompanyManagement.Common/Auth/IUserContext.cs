namespace CompanyManagement.Common.Auth;

public interface IUserContext
{
    Guid UserId { get; }

    bool HasAllClientsAccess { get; }

    bool IsInRole(string role);
}
