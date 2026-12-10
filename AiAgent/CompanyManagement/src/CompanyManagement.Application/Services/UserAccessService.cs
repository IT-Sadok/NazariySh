using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Repositories;

namespace CompanyManagement.Application.Services;

public class UserAccessService(
    IUserContext userContext,
    IUserClientRepository userClientRepository,
    IClientRepository clientRepository,
    IBrandRepository brandRepository) : IUserAccessService
{
    public async Task<IReadOnlyList<int>> GetClientIdsAsync(CancellationToken cancellationToken)
    {
        if (userContext.HasAllClientsAccess)
        {
            return await clientRepository.GetAllIdsAsync(cancellationToken);
        }

        return await userClientRepository.GetClientIdsAsync(userContext.UserId, cancellationToken);
    }

    public async Task<IReadOnlyList<int>> GetBrandIdsAsync(CancellationToken cancellationToken)
    {
        var clientIds = await GetClientIdsAsync(cancellationToken);
        return await brandRepository.GetIdsByClientsAsync(clientIds.ToList(), cancellationToken);
    }
}
