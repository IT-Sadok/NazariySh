namespace BudgetAgent.Domain.Policy;

public record ConfidenceResult(double Score, ConfidenceSignals Signals);
