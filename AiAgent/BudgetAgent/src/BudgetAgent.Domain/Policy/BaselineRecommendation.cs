using BudgetAgent.Domain.Enums;

namespace BudgetAgent.Domain.Policy;

public record BaselineRecommendation(ActionType Type, string Reason);
