using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Repositories;

namespace CompanyManagement.Application.Services;

public class UserAccessService(IUserClientRepository userClients, IClientRepository clients, IBrandRepository brands) : IUserAccessService
{
    public const string SystemUserId = "system-agent";

    public async Task<IReadOnlyList<int>> GetClientIdsAsync(string userId, CancellationToken cancellationToken)
    {
        if (userId == SystemUserId)
        {
            return await clients.GetAllIdsAsync(cancellationToken);
        }

        return await userClients.GetClientIdsAsync(userId, cancellationToken);
    }

    public async Task<IReadOnlyList<int>> GetBrandIdsAsync(string userId, CancellationToken cancellationToken)
    {
        var clientIds = await GetClientIdsAsync(userId, cancellationToken);
        return await brands.GetIdsByClientsAsync(clientIds.ToList(), cancellationToken);
    }
}
