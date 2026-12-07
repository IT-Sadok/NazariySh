using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Application.DTOs.Clients;

public record ClientResponse(int Id, string Name)
{
    public static ClientResponse From(Client client)
    {
        return new ClientResponse(client.Id, client.Name);
    }
}
