namespace BudgetAgent.Domain.Policy;

public class ConfidenceWeights
{
    public double Freshness { get; set; } = 0.15;

    public double ForecastStability { get; set; } = 0.20;

    public double HistoricalAcceptRate { get; set; } = 0.20;

    public double BaselineAgreement { get; set; } = 0.30;
}
