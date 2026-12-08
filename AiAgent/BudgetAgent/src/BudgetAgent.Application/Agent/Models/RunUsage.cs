namespace BudgetAgent.Application.Agent.Models;

public record RunUsage(long InputTokens, long OutputTokens, long TotalTokens, int ModelCalls);
