using Microsoft.Extensions.AI;

namespace BudgetAgent.Application.Agent.Models;

public class RunTokenBudget(long maxTokens)
{
    public const string OptionsKey = "budget_agent.run_token_budget";

    private long _input;
    private long _output;
    private long _total;
    private int _calls;

    public long MaxTokens { get; } = maxTokens;

    public long InputTokens
    {
        get
        {
            return Interlocked.Read(ref _input);
        }
    }

    public long OutputTokens
    {
        get
        {
            return Interlocked.Read(ref _output);
        }
    }

    public long TotalTokens
    {
        get
        {
            return Interlocked.Read(ref _total);
        }
    }

    public int ModelCalls
    {
        get
        {
            return Volatile.Read(ref _calls);
        }
    }

    public bool Exhausted
    {
        get
        {
            return TotalTokens >= MaxTokens;
        }
    }

    public void Add(UsageDetails? usage)
    {
        Interlocked.Increment(ref _calls);
        if (usage is null)
        {
            return;
        }

        var input = usage.InputTokenCount ?? 0;
        var output = usage.OutputTokenCount ?? 0;
        Interlocked.Add(ref _input, input);
        Interlocked.Add(ref _output, output);
        Interlocked.Add(ref _total, usage.TotalTokenCount ?? input + output);
    }
}
