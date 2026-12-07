namespace CompanyManagement.Domain.Entities;

public class Placement
{
    public int Id { get; set; }

    public int SupplierId { get; set; }

    public string Name { get; set; } = null!;

    public decimal Cpm { get; set; }
}
