using Microsoft.Extensions.AI;

namespace BudgetAgent.Application.Agent.Models;

public class RunTokenBudget(long maxTokens)
{
    public const string OptionsKey = "budget_agent.run_token_budget";

    private long _inputTokens;
    private long _outputTokens;
    private long _totalTokens;
    private int _modelCalls;

    public long MaxTokens { get; } = maxTokens;

    public long TotalTokens => Interlocked.Read(ref _totalTokens);

    public bool IsExhausted => TotalTokens >= MaxTokens;

    public void Add(UsageDetails? usage)
    {
        Interlocked.Increment(ref _modelCalls);

        if (usage is null)
        {
            return;
        }

        var input = usage.InputTokenCount ?? 0;
        var output = usage.OutputTokenCount ?? 0;

        Interlocked.Add(ref _inputTokens, input);
        Interlocked.Add(ref _outputTokens, output);
        Interlocked.Add(ref _totalTokens, usage.TotalTokenCount ?? input + output);
    }

    public RunUsage ToUsage()
    {
        return new RunUsage(
            Interlocked.Read(ref _inputTokens),
            Interlocked.Read(ref _outputTokens),
            TotalTokens,
            Volatile.Read(ref _modelCalls));
    }
}
