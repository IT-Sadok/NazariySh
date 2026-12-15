using System.Diagnostics;
using BudgetAgent.Application.Agent.Constants;
using BudgetAgent.Application.Agent.Models;
using BudgetAgent.Application.Audit;
using BudgetAgent.Application.Exceptions;
using BudgetAgent.Application.Models.Agent;
using BudgetAgent.Application.Options;
using BudgetAgent.Domain.Grounding;
using FluentValidation;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BudgetAgent.Application.Agent;

public class AgentRunner(
    IAgentToolbox toolbox,
    IConversationRunner conversation,
    IRunProposalHandler proposalHandler,
    IAuditLog audit,
    IOptions<AgentOptions> agentOptions,
    IPromptProvider promptProvider,
    IValidator<AgentRunRequest> requestValidator,
    ILogger<AgentRunner> logger) : IAgentRunner
{
    private const int MaxAuditedResultLength = 8_000;
    private const string TruncationSuffix = "...(truncated)";

    public async Task<AgentRunResult> RunAsync(AgentRunRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        await requestValidator.ValidateAndThrowAsync(request, cancellationToken);

        var options = agentOptions.Value;
        var runId = $"run-{Guid.NewGuid():N}"[..16];
        var stopwatch = Stopwatch.StartNew();
        var budget = new RunTokenBudget(options.MaxTokensPerRun);

        // Owned here so calls recorded before a failure or timeout are still audited.
        var toolCalls = new List<ToolCallRecord>();

        audit.StartRun(runId, request.UserId, new { request.UserId, request.Trigger, request.BrandId, promptVersion = promptProvider.Version, message = request.Message });

        var result = new ConversationResult(string.Empty, RunOutcome.Failed, new GroundingResult(true, [], 0));

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromMinutes(options.TimeoutInMinutes));

        try
        {
            await using var session = await toolbox.OpenAsync(request.UserId, timeout.Token);

            var chatOptions = new ChatOptions
            {
                Tools = [.. session.Tools],
                ToolMode = ChatToolMode.Auto,
                AdditionalProperties = new() { [RunTokenBudget.OptionsKey] = budget }
            };

            result = await conversation.RunAsync(runId, request.Message, chatOptions, toolCalls, timeout.Token);
        }
        catch (TokenBudgetExceededException ex)
        {
            result = result with { Outcome = RunOutcome.TokenBudgetExceeded, Answer = ex.Message };
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            result = result with { Outcome = RunOutcome.TimedOut, Answer = $"The agent did not finish within {options.TimeoutInMinutes} minute(s)." };
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Agent run {RunId} failed", runId);
            result = result with { Outcome = RunOutcome.Failed, Answer = $"The agent could not complete the request: {ex.Message}" };
        }

        AuditToolCalls(runId, toolCalls);

        var proposal = await proposalHandler.HandleAsync(runId, request, result.Outcome, result.Grounding, toolCalls, cancellationToken);

        stopwatch.Stop();
        var usage = new RunUsage(budget.InputTokens, budget.OutputTokens, budget.TotalTokens, budget.ModelCalls);
        audit.Write(runId, AuditEventType.RunCompleted, new
        {
            outcome = result.Outcome,
            answer = result.Answer,
            grounding = result.Grounding,
            proposalId = proposal?.Id,
            usage,
            latencyMs = stopwatch.ElapsedMilliseconds
        });

        return new AgentRunResult(
            runId,
            result.Outcome,
            result.Answer,
            result.Grounding.IsGrounded,
            result.Grounding.UngroundedFigures,
            proposal,
            usage,
            toolCalls,
            stopwatch.ElapsedMilliseconds);
    }

    private void AuditToolCalls(string runId, IEnumerable<ToolCallRecord> toolCalls)
    {
        foreach (var call in toolCalls)
        {
            audit.Write(runId, AuditEventType.ToolCall, call with { Result = Truncate(call.Result) });
        }
    }

    private static string Truncate(string value)
    {
        return value.Length <= MaxAuditedResultLength ? value : value[..MaxAuditedResultLength] + TruncationSuffix;
    }
}
