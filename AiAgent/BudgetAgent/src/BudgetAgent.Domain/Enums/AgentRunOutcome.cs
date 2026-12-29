namespace BudgetAgent.Domain.Enums;

public enum AgentRunOutcome
{
    Answered,
    Refused,
    LoopLimitReached,
    LimitReached,
    TimedOut,
    Failed
}
