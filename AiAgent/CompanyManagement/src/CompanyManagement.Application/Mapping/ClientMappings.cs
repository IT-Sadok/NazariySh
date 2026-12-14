using CompanyManagement.Application.Models.Clients;
using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.Mapping;

public static class ClientMappings
{
    public static ClientResponse ToResponse(this Client client)
    {
        return new ClientResponse(client.Id, client.Name);
    }
}
