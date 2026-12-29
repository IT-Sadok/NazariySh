using BudgetAgent.Application.Agent.Constants;
using BudgetAgent.Application.Agent.Services;
using Microsoft.Extensions.AI;

namespace BudgetAgent.Application.Tests.Agent.Services;

public class ToolCallExtractorTests
{
    private readonly ToolCallExtractor _extractor = new();

    [Fact]
    public void Extract_Should_PairEachResultWithItsCall()
    {
        ChatMessage[] messages =
        [
            new(ChatRole.Assistant, [new FunctionCallContent("call-1", "get_budget_snapshot", new Dictionary<string, object?> { ["brandId"] = 2 })]),
            new(ChatRole.Tool, [new FunctionResultContent("call-1", "{\"allocated\":1000}")])
        ];

        var record = _extractor.Extract(messages).ShouldHaveSingleItem();

        record.CallId.ShouldBe("call-1");
        record.Name.ShouldBe("get_budget_snapshot");
        record.Arguments.ShouldBe("{\"brandId\":2}");
        record.Result.ShouldBe("{\"allocated\":1000}");
        record.IsError.ShouldBeFalse();
    }

    [Fact]
    public void Extract_Should_FlagCallAsError_When_ResultHasErrorMarker()
    {
        ChatMessage[] messages =
        [
            new(ChatRole.Assistant, [new FunctionCallContent("call-1", "ping")]),
            new(ChatRole.Tool, [new FunctionResultContent("call-1", ToolResultMarkers.ErrorPrefix + "upstream unavailable")])
        ];

        _extractor.Extract(messages).ShouldHaveSingleItem().IsError.ShouldBeTrue();
    }
}
