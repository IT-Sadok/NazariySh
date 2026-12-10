namespace CompanyManagement.Infrastructure.Seeding;

internal sealed record SeedScenario(
    int ClientId,
    int BrandId,
    string Name,
    string Currency,
    decimal PoTotal,
    decimal CampaignBudget,
    int DaysElapsed,
    Func<int, decimal> DailyCost,
    SeedMix[] Mixes,
    decimal InvoiceFactor = 1m,
    int SyncAgeHours = 1,
    bool ForeignCurrencyLine = false);
