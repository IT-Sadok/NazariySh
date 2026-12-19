using BudgetAgent.Domain.Options;

namespace BudgetAgent.Domain.Policy;

public class ConfidenceCalculator : IConfidenceCalculator
{
    public ConfidenceResult Compute(ConfidenceInput input, PolicyOptions options, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(options);

        var (action, snapshot, baseline, history) = input;
        var weights = options.ConfidenceWeights;
        var maxDataAge = TimeSpan.FromMinutes(options.MaxDataAgeInMinutes);

        var freshness = Freshness(now - snapshot.LastSyncedAt, maxDataAge);
        var stability = Clamp(1 - (double)snapshot.ForecastCv);

        // Laplace smoothing: no history = 0.5.
        var acceptRate = (history.Accepted + 1.0) / (history.Accepted + history.Rejected + 2.0);
        var agreement = action.Type == baseline ? 1.0 : 0.0;

        var signals = new ConfidenceSignals(
            Math.Round(freshness, 3),
            Math.Round(stability, 3),
            Math.Round(acceptRate, 3),
            agreement);

        var totalWeight = weights.Freshness + weights.ForecastStability + weights.HistoricalAcceptRate + weights.BaselineAgreement;
        if (totalWeight <= 0)
        {
            return new ConfidenceResult(0, signals);
        }

        var score = (freshness * weights.Freshness
            + stability * weights.ForecastStability
            + acceptRate * weights.HistoricalAcceptRate
            + agreement * weights.BaselineAgreement) / totalWeight;

        return new ConfidenceResult(Math.Round(score, 3), signals);
    }

    // LastSyncedAt only moves when the PO or its invoices change, so data within half the allowed age counts as fully fresh.
    private static double Freshness(TimeSpan age, TimeSpan maxDataAge)
    {
        if (maxDataAge <= TimeSpan.Zero)
        {
            return 0;
        }

        var plateau = maxDataAge / 2;
        if (age <= plateau)
        {
            return 1;
        }

        return Clamp(1 - (age - plateau) / (maxDataAge - plateau));
    }

    private static double Clamp(double value)
    {
        return Math.Clamp(value, 0, 1);
    }
}
