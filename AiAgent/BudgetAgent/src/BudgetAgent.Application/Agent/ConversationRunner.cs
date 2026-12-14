using BudgetAgent.Application.Agent.Constants;
using BudgetAgent.Application.Agent.Models;
using BudgetAgent.Application.Audit;
using BudgetAgent.Domain.Grounding;
using CompanyManagement.Common.Time;
using Microsoft.Extensions.AI;

namespace BudgetAgent.Application.Agent;

public class ConversationRunner(
    IChatClient chatClient,
    IPromptProvider promptProvider,
    IToolCallExtractor toolCallExtractor,
    IAnswerGroundingService groundingService,
    IAuditLog audit,
    ITimeProvider clock) : IConversationRunner
{
    public async Task<ConversationResult> RunAsync(
        string runId,
        string userMessage,
        ChatOptions chatOptions,
        List<ToolCallRecord> toolCalls,
        CancellationToken cancellationToken)
    {
        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, promptProvider.System(clock.UtcNow)),
            new(ChatRole.User, userMessage)
        };

        var (answer, outcome) = await AskModelAsync(messages, chatOptions, toolCalls, cancellationToken);
        if (outcome != RunOutcome.Answered)
        {
            return new ConversationResult(answer, outcome, new GroundingResult(true, [], 0));
        }

        var grounding = groundingService.Check(answer, toolCalls, userMessage);
        if (grounding.IsGrounded)
        {
            return new ConversationResult(answer, outcome, grounding);
        }

        audit.Write(runId, AuditEventType.GroundingFailed, new { attempt = 1, grounding.UngroundedFigures });
        messages.Add(new ChatMessage(ChatRole.User, promptProvider.GroundingCorrection(grounding.UngroundedFigures)));

        (answer, outcome) = await AskModelAsync(messages, chatOptions, toolCalls, cancellationToken);
        grounding = groundingService.Check(answer, toolCalls, userMessage);
        if (!grounding.IsGrounded)
        {
            audit.Write(runId, AuditEventType.GroundingFailed, new { attempt = 2, grounding.UngroundedFigures });
        }

        return new ConversationResult(answer, outcome, grounding);
    }

    private async Task<(string Answer, string Outcome)> AskModelAsync(
        List<ChatMessage> messages,
        ChatOptions chatOptions,
        List<ToolCallRecord> toolCalls,
        CancellationToken cancellationToken)
    {
        var response = await chatClient.GetResponseAsync(messages, chatOptions, cancellationToken);
        messages.AddRange(response.Messages);
        toolCalls.AddRange(toolCallExtractor.Extract(response.Messages));

        var answer = response.Text.Trim();
        return (answer, OutcomeOf(response, answer));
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
}
