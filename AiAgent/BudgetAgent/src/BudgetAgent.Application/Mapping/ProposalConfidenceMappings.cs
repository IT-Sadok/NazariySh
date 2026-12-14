using BudgetAgent.Domain.Entities;
using BudgetAgent.Domain.Enums;
using BudgetAgent.Domain.Policy;

namespace BudgetAgent.Application.Mapping;

public static class ProposalConfidenceMappings
{
    public static ProposalConfidence ToEntity(this ConfidenceResult confidence, ActionType baselineType)
    {
        return new ProposalConfidence
        {
            BaselineType = baselineType,
            Freshness = confidence.Signals.Freshness,
            ForecastStability = confidence.Signals.ForecastStability,
            HistoricalAcceptRate = confidence.Signals.HistoricalAcceptRate,
            BaselineAgreement = confidence.Signals.BaselineAgreement
        };
    }
}
