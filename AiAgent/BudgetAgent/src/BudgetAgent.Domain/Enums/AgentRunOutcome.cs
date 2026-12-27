namespace BudgetAgent.Domain.Enums;

public enum AgentRunOutcome
{
    Answered,
    Refused,
    LoopLimitReached,
    TokenBudgetExceeded,
    TimedOut,
    Failed
}
