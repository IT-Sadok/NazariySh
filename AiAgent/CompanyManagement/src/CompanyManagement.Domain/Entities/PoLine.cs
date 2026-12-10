namespace CompanyManagement.Domain.Entities;

public class PoLine
{
    public int LineId { get; set; }

    public int PoId { get; set; }

    public string Description { get; set; } = null!;

    public decimal Amount { get; set; }

    public string Currency { get; set; } = null!;
}
