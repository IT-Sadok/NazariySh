using CompanyManagement.Domain.Entities;

namespace CompanyManagement.Infrastructure.Seeding;

internal sealed class SeedData
{
    public const int HealthCo = 1;
    public const int NovaMed = 2;

    // Brand ids (the campaign of each brand has the same number; its PO is 1000 + the brand id).
    public const int Cardiovex = 1;
    public const int Dermalux = 2;
    public const int Neurafen = 3;
    public const int Pulmora = 4;
    public const int Glucentra = 5;

    public const int MediReach = 1;
    public const int AdWave = 2;
    public const int PharmaCast = 3;

    public const int HcpDisplay = 1;
    public const int HcpNewsletter = 2;
    public const int OpenExchange = 3;
    public const int PreRoll = 4;

    private const int PoLengthDays = 90;

    public List<Client> Clients { get; init; } = [];
    public List<Brand> Brands { get; init; } = [];
    public List<PurchaseOrder> PurchaseOrders { get; init; } = [];
    public List<Supplier> Suppliers { get; init; } = [];
    public List<Placement> Placements { get; init; } = [];
    public List<Campaign> Campaigns { get; init; } = [];
    public List<DeliveryRecord> Deliveries { get; init; } = [];
    public List<Invoice> Invoices { get; init; } = [];
    public List<UserClient> UserClients { get; init; } = [];

    public static SeedData Create(DateTimeOffset now)
    {
        var today = DateOnly.FromDateTime(now.UtcDateTime);

        var clients = new List<Client>
        {
            new() { Id = HealthCo, Name = "HealthCo Pharma" },
            new() { Id = NovaMed, Name = "NovaMed Therapeutics" },
        };

        var suppliers = new List<Supplier>
        {
            new() { Id = MediReach, Name = "MediReach Health Network", Notes = "Healthcare professional display and newsletters." },
            new() { Id = AdWave, Name = "AdWave Programmatic", Notes = "Open-exchange programmatic display." },
            new() { Id = PharmaCast, Name = "PharmaCast Video", Notes = "Pre-roll video advertising." },
        };

        var placements = new List<Placement>
        {
            new() { Id = HcpDisplay, SupplierId = MediReach, Name = "HCP display", Cpm = 9m },
            new() { Id = HcpNewsletter, SupplierId = MediReach, Name = "HCP newsletter", Cpm = 12m },
            new() { Id = OpenExchange, SupplierId = AdWave, Name = "Open exchange display", Cpm = 18m },
            new() { Id = PreRoll, SupplierId = PharmaCast, Name = "Pre-roll video", Cpm = 22m },
        };
        var cpm = placements.ToDictionary(p => p.Id, p => p.Cpm);

        var scenarios = new[]
        {
            new SeedScenario(HealthCo, Cardiovex, "Cardiovex", "EUR", 120_000m, 90_000m, 45, _ => 980m,
                [new(MediReach, HcpDisplay, 0.5m, 0.25m), new(PharmaCast, PreRoll, 0.5m, 0.30m)]),
            new SeedScenario(HealthCo, Dermalux, "Dermalux", "EUR", 100_000m, 60_000m, 45, day => day < 30 ? 600m : 1_100m,
                [new(MediReach, HcpDisplay, 0.6m, 0.25m), new(MediReach, HcpNewsletter, 0.4m, 0.40m)]),
            new SeedScenario(NovaMed, Neurafen, "Neurafen", "USD", 80_000m, 80_000m, 40, _ => 530m,
                [new(MediReach, HcpNewsletter, 0.5m, 0.40m), new(PharmaCast, PreRoll, 0.5m, 0.30m)]),
            new SeedScenario(NovaMed, Pulmora, "Pulmora", "EUR", 90_000m, 90_000m, 30, _ => 1_000m,
                [new(MediReach, HcpDisplay, 0.5m, 0.25m), new(AdWave, OpenExchange, 0.5m, 0.08m)]),
            new SeedScenario(HealthCo, Glucentra, "Glucentra", "EUR", 65_000m, 60_000m, 20, _ => 650m,
                [new(MediReach, HcpDisplay, 1m, 0.25m)], InvoiceFactor: 1.2m, SyncAgeHours: 72, ForeignCurrencyLine: true),
        };

        var brands = new List<Brand>();
        var pos = new List<PurchaseOrder>();
        var campaigns = new List<Campaign>();
        var deliveries = new List<DeliveryRecord>();
        var invoices = new List<Invoice>();

        for (var i = 0; i < scenarios.Length; i++)
        {
            var s = scenarios[i];
            var random = new Random(42 + i);
            var start = today.AddDays(-s.DaysElapsed);
            var end = start.AddDays(PoLengthDays - 1);
            var poId = 1000 + s.BrandId;
            var campaignId = s.BrandId;

            brands.Add(new Brand { Id = s.BrandId, Name = s.Name, ClientId = s.ClientId });

            var lines = new List<PoLine>
            {
                new() { Description = "Digital media", Amount = s.PoTotal, Currency = s.Currency },
            };
            if (s.ForeignCurrencyLine)
            {
                lines.Add(new PoLine { Description = "US syndication", Amount = 5_000m, Currency = "USD" });
            }

            pos.Add(new PurchaseOrder
            {
                Id = poId,
                ClientId = s.ClientId,
                BrandId = s.BrandId,
                Currency = s.Currency,
                StartDate = start,
                EndDate = end,
                LastSyncedAt = now.AddHours(-s.SyncAgeHours),
                Lines = lines
            });

            var avgCpm = s.Mixes.Sum(m => cpm[m.PlacementId] * m.Share);
            campaigns.Add(new Campaign
            {
                Id = campaignId,
                ClientId = s.ClientId,
                BrandId = s.BrandId,
                PoId = poId,
                Name = $"{s.Name} Q4 awareness",
                StartDate = start,
                EndDate = end,
                Budget = s.CampaignBudget,
                TargetImpressions = (long)(s.CampaignBudget / avgCpm * 1000),
                Currency = s.Currency
            });

            var brandDeliveries = new List<DeliveryRecord>();
            for (var day = 0; day < s.DaysElapsed; day++)
            {
                var date = start.AddDays(day);
                var noise = 1m + (decimal)(random.NextDouble() * 0.1 - 0.05);
                var dailyCost = s.DailyCost(day) * noise;

                foreach (var mix in s.Mixes)
                {
                    var cost = Math.Round(dailyCost * mix.Share, 2);
                    var impressions = (long)(cost / cpm[mix.PlacementId] * 1000);
                    var clicks = (long)Math.Round(impressions * mix.CtrPercent / 100);
                    brandDeliveries.Add(new DeliveryRecord
                    {
                        Date = date,
                        BrandId = s.BrandId,
                        CampaignId = campaignId,
                        SupplierId = mix.SupplierId,
                        PlacementId = mix.PlacementId,
                        Impressions = impressions,
                        Clicks = clicks,
                        Cost = cost,
                        Currency = s.Currency
                    });
                }
            }

            deliveries.AddRange(brandDeliveries);
            invoices.AddRange(CreateInvoices(s.BrandId, poId, s.Currency, start, today, s.InvoiceFactor, brandDeliveries));
        }

        var userClients = new List<UserClient>
        {
            new() { UserId = "planner-1", ClientId = HealthCo },
            new() { UserId = "planner-1", ClientId = NovaMed },
            new() { UserId = "planner-2", ClientId = NovaMed },
        };

        return new SeedData
        {
            Clients = clients,
            Brands = brands,
            PurchaseOrders = pos,
            Suppliers = suppliers,
            Placements = placements,
            Campaigns = campaigns,
            Deliveries = deliveries,
            Invoices = invoices,
            UserClients = userClients
        };
    }

    private static List<Invoice> CreateInvoices(
        int brandId,
        int poId,
        string currency,
        DateOnly start,
        DateOnly today,
        decimal factor,
        List<DeliveryRecord> deliveries)
    {
        var invoices = new List<Invoice>();

        for (var blockStart = start; blockStart.AddDays(19) < today; blockStart = blockStart.AddDays(15))
        {
            var blockEnd = blockStart.AddDays(14);
            var bySupplier = deliveries
                .Where(d => d.Date >= blockStart && d.Date <= blockEnd)
                .GroupBy(d => d.SupplierId);

            foreach (var group in bySupplier)
            {
                invoices.Add(new Invoice
                {
                    BrandId = brandId,
                    PoId = poId,
                    SupplierId = group.Key,
                    Date = blockEnd.AddDays(5),
                    Amount = Math.Round(group.Sum(d => d.Cost) * factor, 2),
                    Currency = currency
                });
            }
        }

        if (factor > 1m)
        {
            // Inconsistent source data: an invoice for media that has not been delivered yet.
            invoices.Add(new Invoice
            {
                BrandId = brandId,
                PoId = poId,
                SupplierId = MediReach,
                Date = today.AddDays(-1),
                Amount = 9_000m,
                Currency = currency
            });
        }

        return invoices;
    }
}
