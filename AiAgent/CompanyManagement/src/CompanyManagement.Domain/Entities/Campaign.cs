namespace CompanyManagement.Domain.Entities;

public class Campaign
{
    public int Id { get; set; }

    public int ClientId { get; set; }

    public int BrandId { get; set; }

    public int PoId { get; set; }

    public string Name { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public decimal Budget { get; set; }

    public long TargetImpressions { get; set; }

    public string Currency { get; set; } = null!;
}
