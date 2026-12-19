namespace CompanyManagement.Domain.Entities;

public class Supplier : BaseEntity
{
    public string Name { get; set; } = null!;

    public string Notes { get; set; } = null!;
}
