using BudgetAgent.Domain.Enums;
using BudgetAgent.Domain.Models;

namespace BudgetAgent.Domain.Policy;

public record ConfidenceInput(ProposedAction Action, BudgetSnapshot Snapshot, ActionType Baseline, DecisionHistory History);
