namespace CompanyManagement.Domain.Entities;

public class Brand : BaseEntity
{
    public string Name { get; set; } = null!;

    public int ClientId { get; set; }
}
