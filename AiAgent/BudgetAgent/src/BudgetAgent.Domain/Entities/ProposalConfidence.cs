using BudgetAgent.Domain.Enums;

namespace BudgetAgent.Domain.Entities;

public class ProposalConfidence : BaseEntity
{
    public int ProposalId { get; set; }

    public ActionType BaselineType { get; set; }

    public double Freshness { get; set; }

    public double ForecastStability { get; set; }

    public double HistoricalAcceptRate { get; set; }

    public double BaselineAgreement { get; set; }
}
