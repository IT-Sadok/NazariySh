namespace BudgetAgent.Application.Agent.Constants;

public static class RunOutcome
{
    public const string Answered = "Answered";
    public const string LoopLimitReached = "LoopLimitReached";
    public const string TokenBudgetExceeded = "TokenBudgetExceeded";
    public const string TimedOut = "TimedOut";
    public const string Refused = "Refused";
    public const string Failed = "Failed";
}
