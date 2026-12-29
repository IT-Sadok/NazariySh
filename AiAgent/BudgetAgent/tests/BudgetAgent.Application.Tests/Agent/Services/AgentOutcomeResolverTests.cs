using BudgetAgent.Application.Agent.Services;
using BudgetAgent.Domain.Enums;
using BudgetAgent.Domain.Options;
using Microsoft.Extensions.AI;

namespace BudgetAgent.Application.Tests.Agent.Services;

public class AgentOutcomeResolverTests
{
    private const int MaxIterations = 3;

    private readonly AgentOutcomeResolver _resolver = new(
        Microsoft.Extensions.Options.Options.Create(new AgentOptions { MaxIterations = MaxIterations }));

    [Fact]
    public void Resolve_Should_ReturnAnswered_When_ModelRepliedWithText()
    {
        var response = new ChatResponse(new ChatMessage(ChatRole.Assistant, "The budget is on plan."));

        _resolver.Resolve(response).ShouldBe(AgentRunOutcome.Answered);
    }

    [Fact]
    public void Resolve_Should_ReturnAnswered_When_ModelFinishedBeforeLastIteration()
    {
        var response = new ChatResponse([.. ToolRound("call-1"), new ChatMessage(ChatRole.Assistant, "The budget is on plan.")]);

        _resolver.Resolve(response).ShouldBe(AgentRunOutcome.Answered);
    }

    [Fact]
    public void Resolve_Should_ReturnRefused_When_FinishReasonIsContentFilter()
    {
        var response = new ChatResponse(new ChatMessage(ChatRole.Assistant, "I can't help with that."))
        {
            FinishReason = ChatFinishReason.ContentFilter
        };

        _resolver.Resolve(response).ShouldBe(AgentRunOutcome.Refused);
    }

    [Fact]
    public void Resolve_Should_ReturnLoopLimitReached_When_ToolRoundsUsedAllIterations()
    {
        var response = new ChatResponse(
        [
            .. ToolRound("call-1"),
            .. ToolRound("call-2"),
            new ChatMessage(ChatRole.Assistant, "Partial answer forced on the last iteration.")
        ]);

        _resolver.Resolve(response).ShouldBe(AgentRunOutcome.LoopLimitReached);
    }

    [Fact]
    public void Resolve_Should_ReturnLoopLimitReached_When_ResponseEndsOnToolCall()
    {
        var response = new ChatResponse(new ChatMessage(ChatRole.Assistant, [new FunctionCallContent("call-1", "ping")]));

        _resolver.Resolve(response).ShouldBe(AgentRunOutcome.LoopLimitReached);
    }

    [Fact]
    public void Resolve_Should_ReturnLoopLimitReached_When_AnswerIsEmpty()
    {
        var response = new ChatResponse(new ChatMessage(ChatRole.Assistant, string.Empty));

        _resolver.Resolve(response).ShouldBe(AgentRunOutcome.LoopLimitReached);
    }

    private static ChatMessage[] ToolRound(string callId)
    {
        return
        [
            new ChatMessage(ChatRole.Assistant, [new FunctionCallContent(callId, "ping")]),
            new ChatMessage(ChatRole.Tool, [new FunctionResultContent(callId, "pong")])
        ];
    }
}
