using BudgetAgent.Application.Agent;
using BudgetAgent.Domain.Enums;
using Microsoft.Extensions.AI;

namespace BudgetAgent.Application.Tests.Agent;

public class AgentOutcomeResolverTests
{
    private readonly AgentOutcomeResolver _resolver = new();

    [Fact]
    public void Resolve_Should_ReturnAnswered_When_ModelRepliedWithText()
    {
        var response = new ChatResponse(new ChatMessage(ChatRole.Assistant, "The budget is on plan."));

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
}
