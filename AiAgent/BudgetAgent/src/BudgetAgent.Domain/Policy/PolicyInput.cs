using BudgetAgent.Domain.Models;

namespace BudgetAgent.Domain.Policy;

public record PolicyInput(ProposedAction Action, BudgetSnapshot Snapshot, double Confidence);
