namespace CompanyManagement.Domain.Entities;

public class Placement : BaseEntity
{
    public int SupplierId { get; set; }

    public string Name { get; set; } = null!;

    public decimal Cpm { get; set; }
}
