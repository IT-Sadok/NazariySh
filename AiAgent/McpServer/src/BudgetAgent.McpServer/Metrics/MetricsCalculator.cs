using BudgetAgent.McpServer.Enums;
using BudgetAgent.McpServer.Metrics.Models;
using BudgetAgent.McpServer.Models;
using BudgetAgent.McpServer.Options;
using Microsoft.Extensions.Options;

namespace BudgetAgent.McpServer.Metrics;

public class MetricsCalculator(IOptions<MetricsOptions> options, IEffectivenessCalculator effectivenessCalculator) : IMetricsCalculator
{
    private readonly MetricsOptions _options = options.Value;

    public BudgetSnapshot Calculate(SnapshotInput input, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(input);

        var today = DateOnly.FromDateTime(now.UtcDateTime);
        // Today's deliveries are still incomplete, so only full days count.
        var deliveries = input.Deliveries.Where(d => d.Date < today && d.Date >= input.PoStart && d.Date <= input.PoEnd).ToList();

        var delivered = deliveries.Sum(d => d.Cost);
        var allocated = input.Campaigns.Sum(c => c.Budget);

        var totalDays = input.PoEnd.DayNumber - input.PoStart.DayNumber + 1;
        var daysElapsed = Math.Clamp(today.DayNumber - input.PoStart.DayNumber, 0, totalDays);
        var daysRemaining = Math.Clamp(input.PoEnd.DayNumber - today.DayNumber + 1, 0, totalDays);

        var expectedToDate = totalDays > 0 ? allocated * daysElapsed / totalDays : 0m;
        var pacing = expectedToDate > 0 ? delivered / expectedToDate : 0m;

        var dailyCosts = DailyCostsInWindow(deliveries, input.PoStart, today, out var windowDays, out var missingDays);
        var burnRate = windowDays > 0 ? dailyCosts.Sum() / windowDays : 0m;
        var forecastCv = CoefficientOfVariation(dailyCosts);

        var committed = input.Campaigns.Sum(c => c.Committed);
        var allocatedRemaining = allocated - delivered;
        var uncommittedRemaining = allocatedRemaining - committed;
        DateOnly? depletion = null;
        if (uncommittedRemaining <= 0)
        {
            depletion = today;
        }
        else if (burnRate > 0)
        {
            depletion = today.AddDays((int)Math.Ceiling(uncommittedRemaining / burnRate));
        }

        var flags = new List<DataQualityFlag>();
        if (now - input.LastSyncedAt > TimeSpan.FromMinutes(_options.MaxDataAgeInMinutes))
        {
            flags.Add(DataQualityFlag.StaleData);
        }

        if (input.Invoiced > delivered * (1 + _options.InvoiceTolerance))
        {
            flags.Add(DataQualityFlag.InvoicedExceedsDelivered);
        }

        if (missingDays > 0)
        {
            flags.Add(DataQualityFlag.MissingDeliveryDays);
        }

        if (input.MixedCurrency)
        {
            flags.Add(DataQualityFlag.MixedCurrency);
        }

        return new BudgetSnapshot
        {
            BrandId = input.BrandId,
            BrandName = input.BrandName,
            PoId = input.PoId,
            Currency = input.Currency,
            PoStart = input.PoStart,
            PoEnd = input.PoEnd,
            PoTotal = Money(input.PoTotal),
            Allocated = Money(allocated),
            AvailableToAllocate = Money(input.PoTotal - allocated),
            Delivered = Money(delivered),
            Invoiced = Money(input.Invoiced),
            AllocatedRemaining = Money(allocatedRemaining),
            PoRemaining = Money(input.PoTotal - delivered),
            BurnRatePerDay = Money(burnRate),
            BurnWindowDays = windowDays,
            PacingRatio = Math.Round(pacing, 2),
            ExpectedToDate = Money(expectedToDate),
            DaysElapsed = daysElapsed,
            DaysRemaining = daysRemaining,
            ProjectedDepletionDate = depletion,
            ProjectedEndSpend = Money(delivered + committed + burnRate * daysRemaining),
            ForecastCv = Math.Round(forecastCv, 2),
            Suppliers = SupplierBreakdown(input.Suppliers, deliveries, delivered),
            Campaigns = input.Campaigns
                .Select(c =>
                {
                    var campaignDelivered = deliveries.Where(d => d.CampaignId == c.CampaignId).Sum(d => d.Cost);
                    return new CampaignBudget(
                        c.CampaignId, c.Name, Money(c.Budget), Money(campaignDelivered), Money(c.Committed), Money(c.Budget - campaignDelivered - c.Committed));
                })
                .ToList(),
            AsOf = now,
            LastSyncedAt = input.LastSyncedAt,
            DataQualityFlags = flags
        };
    }

    public static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private List<decimal> DailyCostsInWindow(
        List<DeliveryFact> deliveries,
        DateOnly poStart,
        DateOnly today,
        out int windowDays,
        out int missingDays)
    {
        var windowEnd = today.AddDays(-1);
        var windowStart = today.AddDays(-_options.BurnWindowDays);
        if (windowStart < poStart)
        {
            windowStart = poStart;
        }

        var byDay = deliveries
            .GroupBy(d => d.Date)
            .ToDictionary(g => g.Key, g => g.Sum(d => d.Cost));

        var costs = new List<decimal>();
        missingDays = 0;
        for (var day = windowStart; day <= windowEnd; day = day.AddDays(1))
        {
            if (byDay.TryGetValue(day, out var cost))
            {
                costs.Add(cost);
            }
            else
            {
                costs.Add(0m);
                missingDays++;
            }
        }

        windowDays = costs.Count;
        return costs;
    }

    private static decimal CoefficientOfVariation(List<decimal> values)
    {
        if (values.Count < 2)
        {
            return 1m;
        }

        var mean = values.Average();
        if (mean == 0)
        {
            return 1m;
        }

        var variance = values.Sum(v => (v - mean) * (v - mean)) / values.Count;
        return (decimal)Math.Sqrt((double)variance) / mean;
    }

    private List<SupplierSpend> SupplierBreakdown(
        IReadOnlyList<SupplierInput> suppliers,
        List<DeliveryFact> deliveries,
        decimal totalDelivered)
    {
        var names = suppliers.ToDictionary(s => s.SupplierId, s => s.Name);

        return deliveries
            .GroupBy(d => d.SupplierId)
            .Select(g =>
            {
                var metrics = effectivenessCalculator.Calculate(g.Key, names.GetValueOrDefault(g.Key, $"Supplier {g.Key}"), g.ToList());
                var share = totalDelivered > 0 ? metrics.Cost / totalDelivered * 100 : 0m;
                return new SupplierSpend(
                    g.Key,
                    metrics.Name,
                    metrics.Cost,
                    metrics.Impressions,
                    metrics.Clicks,
                    metrics.CtrPercent,
                    metrics.Ecpm,
                    Math.Round(share, 1));
            })
            .OrderByDescending(s => s.Cost)
            .ToList();
    }
}
