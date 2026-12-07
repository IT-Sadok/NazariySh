namespace CompanyManagement.Domain.Entities;

public class PurchaseOrder
{
    public int Id { get; set; }

    public int ClientId { get; set; }

    public int BrandId { get; set; }

    public string Currency { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public DateTimeOffset LastSyncedAt { get; set; }

    public List<PoLine> Lines { get; set; } = [];

    public decimal Total
    {
        get
        {
            return Lines
                .Where(l => string.Equals(l.Currency, Currency, StringComparison.OrdinalIgnoreCase))
                .Sum(l => l.Amount);
        }
    }
}
