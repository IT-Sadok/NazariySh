namespace CompanyManagement.Domain.Entities;

public class Brand
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int ClientId { get; set; }
}
