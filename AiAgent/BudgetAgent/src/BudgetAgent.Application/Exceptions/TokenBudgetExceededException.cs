using BudgetAgent.Application.Agent.Models;

namespace BudgetAgent.Application.Exceptions;

public class TokenBudgetExceededException(RunTokenBudget budget)
    : Exception($"Token budget of {budget.MaxTokens} tokens for this run is used up ({budget.TotalTokens} used).");
