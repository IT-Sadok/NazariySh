namespace BudgetAgent.Domain.Policy;

public record ConfidenceSignals(
    double Freshness,
    double ForecastStability,
    double HistoricalAcceptRate,
    double BaselineAgreement);
