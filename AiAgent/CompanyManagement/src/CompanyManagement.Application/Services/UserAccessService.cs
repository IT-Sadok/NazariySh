using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Repositories;

namespace CompanyManagement.Application.Services;

public class UserAccessService(IUserClientRepository userClientRepository, IClientRepository clientRepository, IBrandRepository brandRepository) : IUserAccessService
{
    public const string SystemUserId = "system-agent";

    public async Task<IReadOnlyList<int>> GetClientIdsAsync(string userId, CancellationToken cancellationToken)
    {
        if (userId == SystemUserId)
        {
            return await clientRepository.GetAllIdsAsync(cancellationToken);
        }

        return await userClientRepository.GetClientIdsAsync(userId, cancellationToken);
    }

    public async Task<IReadOnlyList<int>> GetBrandIdsAsync(string userId, CancellationToken cancellationToken)
    {
        var clientIds = await GetClientIdsAsync(userId, cancellationToken);
        return await brandRepository.GetIdsByClientsAsync(clientIds.ToList(), cancellationToken);
    }
}
