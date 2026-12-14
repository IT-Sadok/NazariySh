using System.Diagnostics;
using System.Text.Json;
using BudgetAgent.Application.Agent.Constants;
using BudgetAgent.Application.Agent.Models;
using BudgetAgent.Application.Audit;
using BudgetAgent.Application.Budget;
using BudgetAgent.Application.Common;
using BudgetAgent.Application.Models.Agent;
using BudgetAgent.Application.Models.Proposals;
using BudgetAgent.Application.Exceptions;
using BudgetAgent.Application.Options;
using BudgetAgent.Application.Proposals;
using BudgetAgent.Domain.Enums;
using BudgetAgent.Domain.Grounding;
using BudgetAgent.Domain.Models;
using CompanyManagement.Common.Time;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BudgetAgent.Application.Agent;

public class AgentRunner(
    IChatClient chatClient,
    IAgentToolbox toolbox,
    IProposalService proposalService,
    IAuditLog audit,
    IOptions<AgentOptions> agentOptions,
    IPromptProvider promptProvider,
    ITimeProvider clock,
    ILogger<AgentRunner> logger) : IAgentRunner
{
    private const int MaxAuditedResultLength = 8_000;
    private const string ProposeActionTool = "propose_action";

    public async Task<AgentRunResult> RunAsync(AgentRunRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var options = agentOptions.Value;
        var runId = $"run-{Guid.NewGuid():N}"[..16];
        var stopwatch = Stopwatch.StartNew();
        var budget = new RunTokenBudget(options.MaxTokensPerRun);
        var toolCalls = new List<ToolCallRecord>();

        audit.StartRun(runId, request.UserId, new { request.UserId, request.Trigger, request.BrandId, promptVersion = promptProvider.Version, message = request.Message });

        string outcome;
        var answer = string.Empty;
        GroundingResult grounding = new(true, [], 0);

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

            var messages = new List<ChatMessage>
            {
                new(ChatRole.System, promptProvider.System(clock.UtcNow)),
                new(ChatRole.User, request.Message)
            };

            (answer, outcome) = await AskModelAsync(messages, chatOptions, toolCalls, timeout.Token);

            if (outcome == RunOutcome.Answered)
            {
                grounding = Validate(answer, toolCalls, request.Message);
                if (!grounding.IsGrounded)
                {
                    audit.Write(runId, "GroundingFailed", new { attempt = 1, grounding.UngroundedFigures });
                    messages.Add(new ChatMessage(ChatRole.User, promptProvider.GroundingCorrection(grounding.UngroundedFigures)));

                    (answer, outcome) = await AskModelAsync(messages, chatOptions, toolCalls, timeout.Token);
                    grounding = Validate(answer, toolCalls, request.Message);
                    if (!grounding.IsGrounded)
                    {
                        audit.Write(runId, "GroundingFailed", new { attempt = 2, grounding.UngroundedFigures });
                    }
                }
            }
        }
        catch (TokenBudgetExceededException ex)
        {
            outcome = RunOutcome.TokenBudgetExceeded;
            answer = ex.Message;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            outcome = RunOutcome.TimedOut;
            answer = $"The agent did not finish within {options.TimeoutInMinutes} minute(s).";
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Agent run {RunId} failed", runId);
            outcome = RunOutcome.Failed;
            answer = $"The agent could not complete the request: {ex.Message}";
        }

        foreach (var call in toolCalls)
        {
            audit.Write(runId, "ToolCall", call with { Result = Truncate(call.Result) });
        }

        var proposal = await HandleProposalAsync(runId, request, outcome, grounding, toolCalls, cancellationToken);

        stopwatch.Stop();
        var usage = new RunUsage(budget.InputTokens, budget.OutputTokens, budget.TotalTokens, budget.ModelCalls);
        audit.Write(runId, "RunCompleted", new
        {
            outcome,
            answer,
            grounding,
            proposalId = proposal?.Id,
            usage,
            latencyMs = stopwatch.ElapsedMilliseconds
        });

        return new AgentRunResult(
            runId,
            outcome,
            answer,
            grounding.IsGrounded,
            grounding.UngroundedFigures,
            proposal,
            usage,
            toolCalls,
            stopwatch.ElapsedMilliseconds);
    }

    private async Task<(string Answer, string Outcome)> AskModelAsync(
        List<ChatMessage> messages,
        ChatOptions chatOptions,
        List<ToolCallRecord> toolCalls,
        CancellationToken cancellationToken)
    {
        var response = await chatClient.GetResponseAsync(messages, chatOptions, cancellationToken);
        messages.AddRange(response.Messages);
        toolCalls.AddRange(ExtractToolCalls(response.Messages));

        var answer = response.Text.Trim();
        return (answer, OutcomeOf(response, answer));
    }

    private async Task<ProposalView?> HandleProposalAsync(
        string runId,
        AgentRunRequest request,
        string outcome,
        GroundingResult grounding,
        List<ToolCallRecord> toolCalls,
        CancellationToken cancellationToken)
    {
        var drafts = toolCalls
            .Where(c => c.Name == ProposeActionTool && !c.IsError)
            .Select(c => ParseDraft(c.Result))
            .OfType<ActionDraft>()
            .ToList();

        if (drafts.Count == 0)
        {
            return null;
        }

        if (drafts.Count > 1)
        {
            audit.Write(runId, "ExtraProposalsIgnored", new { kept = drafts[0].DraftId, ignored = drafts.Skip(1).Select(d => d.DraftId) });
        }

        var draft = drafts[0];
        if (outcome != RunOutcome.Answered)
        {
            audit.Write(runId, "ProposalDiscarded", new { draft.DraftId, reason = $"Run ended with {outcome}." });
            return null;
        }

        if (draft.Type == ActionType.NoAction)
        {
            audit.Write(runId, "NoActionProposed", new { draft.DraftId, draft.Rationale });
            return null;
        }

        var evidence = toolCalls
            .Where(c => c.Name != ProposeActionTool && !c.IsError)
            .Select(c => $"{c.Name}#{c.CallId}")
            .Concat(draft.Evidence)
            .Distinct()
            .ToList();

        var forceNotify = grounding.IsGrounded
            ? null
            : $"Answer quoted figures not found in tool results ({string.Join(", ", grounding.UngroundedFigures)}).";

        try
        {
            return await proposalService.SubmitAsync(
                new SubmitProposalRequest(draft, evidence, new RunContext(runId, request.UserId, request.Trigger), forceNotify),
                cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Proposal {DraftId} from run {RunId} could not be submitted", draft.DraftId, runId);
            audit.Write(runId, "ProposalDiscarded", new { draft.DraftId, reason = ex.Message });
            return null;
        }
    }

    private static string OutcomeOf(ChatResponse response, string answer)
    {
        if (response.FinishReason == ChatFinishReason.ContentFilter)
        {
            return RunOutcome.Refused;
        }

        // The function-invocation loop stops at MaximumIterationsPerRequest and hands back pending tool calls.
        var last = response.Messages.LastOrDefault();
        var endedOnToolCall = last?.Contents.OfType<FunctionCallContent>().Any() == true;
        return endedOnToolCall || string.IsNullOrEmpty(answer) ? RunOutcome.LoopLimitReached : RunOutcome.Answered;
    }

    private static GroundingResult Validate(string answer, IEnumerable<ToolCallRecord> toolCalls, string userMessage)
    {
        return NumberGroundingValidator.Validate(answer, toolCalls.Where(c => !c.IsError).Select(GroundingSource).Append(userMessage));
    }

    // The propose_action result echoes the model's own rationale and evidence, so only the fields the tool validated may ground figures.
    private static string GroundingSource(ToolCallRecord call)
    {
        if (call.Name != ProposeActionTool)
        {
            return call.Result;
        }

        var draft = ParseDraft(call.Result);
        if (draft is null)
        {
            return string.Empty;
        }

        return JsonSerializer.Serialize(
            new { draft.Amount, draft.Currency, draft.BrandId, draft.PoId, draft.CampaignId, draft.PlacementId, draft.FromSupplierId, draft.ToSupplierId },
            JsonDefaults.Options);
    }

    private static List<ToolCallRecord> ExtractToolCalls(IEnumerable<ChatMessage> messages)
    {
        var calls = new Dictionary<string, FunctionCallContent>();
        var records = new List<ToolCallRecord>();

        foreach (var content in messages.SelectMany(m => m.Contents))
        {
            switch (content)
            {
                case FunctionCallContent call:
                    calls[call.CallId] = call;
                    break;
                case FunctionResultContent result:
                    calls.TryGetValue(result.CallId, out var matching);
                    var resultText = ResultText(result.Result);
                    records.Add(new ToolCallRecord(
                        result.CallId,
                        matching?.Name ?? "unknown",
                        matching?.Arguments is null ? "{}" : JsonSerializer.Serialize(matching.Arguments, JsonDefaults.Options),
                        resultText,
                        result.Exception is not null || resultText.StartsWith(ToolResultMarkers.ErrorPrefix, StringComparison.Ordinal)));
                    break;
            }
        }

        return records;
    }

    private static string ResultText(object? result)
    {
        return result switch
        {
            null => string.Empty,
            string text => text,
            JsonElement element => element.GetRawText(),
            _ => JsonSerializer.Serialize(result, JsonDefaults.Options)
        };
    }

    private static ActionDraft? ParseDraft(string resultText)
    {
        if (string.IsNullOrWhiteSpace(resultText))
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(resultText);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
            {
                return null;
            }

            var proposal = root.TryGetProperty("proposal", out var nested) ? nested : root;
            return proposal.Deserialize<ActionDraft>(JsonDefaults.Options);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static string Truncate(string value)
    {
        return value.Length <= MaxAuditedResultLength ? value : value[..MaxAuditedResultLength] + "...(truncated)";
    }
}
