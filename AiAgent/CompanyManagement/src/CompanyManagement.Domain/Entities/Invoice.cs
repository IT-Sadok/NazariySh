namespace CompanyManagement.Domain.Entities;

public class Invoice
{
    public int Id { get; set; }

    public int BrandId { get; set; }

    public int PoId { get; set; }

    public int SupplierId { get; set; }

    public DateOnly Date { get; set; }

    public decimal Amount { get; set; }

    public string Currency { get; set; } = null!;
}
