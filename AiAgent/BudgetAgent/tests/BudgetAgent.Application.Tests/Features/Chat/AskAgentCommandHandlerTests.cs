using BudgetAgent.Application.Agent;
using BudgetAgent.Application.Agent.Models;
using BudgetAgent.Application.Agent.Services;
using BudgetAgent.Application.Features.Chat.Commands.AskAgent;
using BudgetAgent.Application.Models.Chat;
using BudgetAgent.Domain.Enums;
using BudgetAgent.Domain.Exceptions;
using BudgetAgent.Domain.Options;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;

namespace BudgetAgent.Application.Tests.Features.Chat;

public class AskAgentCommandHandlerTests
{
    private const string SystemPrompt = "You are a budget analyst.";
    private const string Question = "How is the budget for Dermalux?";

    private readonly IChatClient _chatClient = Substitute.For<IChatClient>();
    private readonly IAgentToolbox _toolbox = Substitute.For<IAgentToolbox>();
    private readonly IAgentToolSession _session = Substitute.For<IAgentToolSession>();
    private readonly IPromptProvider _promptProvider = Substitute.For<IPromptProvider>();
    private readonly IToolCallExtractor _toolCallExtractor = Substitute.For<IToolCallExtractor>();
    private readonly IAgentOutcomeResolver _outcomeResolver = Substitute.For<IAgentOutcomeResolver>();
    private readonly FakeTimeProvider _clock = new();
    private readonly AgentOptions _options = new() { MaxIterations = 4, TimeoutInSeconds = 30, MaxTokensPerRun = 50_000 };
    private readonly AITool _tool = AIFunctionFactory.Create(() => "pong", "ping");

    public AskAgentCommandHandlerTests()
    {
        _session.Tools.Returns([_tool]);
        _toolbox.OpenAsync(Arg.Any<CancellationToken>()).Returns(_session);
        _promptProvider.BuildSystemPrompt().Returns(SystemPrompt);
        _toolCallExtractor.Extract(Arg.Any<IEnumerable<ChatMessage>>()).Returns([]);
    }

    [Fact]
    public async Task HandleAsync_Should_RunModelWithPromptAndSessionTools_When_ModelAnswers()
    {
        _chatClient.GetResponseAsync(Arg.Any<IEnumerable<ChatMessage>>(), Arg.Any<ChatOptions?>(), Arg.Any<CancellationToken>())
            .Returns(new ChatResponse(new ChatMessage(ChatRole.Assistant, " Dermalux is on plan. ")));
        _outcomeResolver.Resolve(Arg.Any<ChatResponse>()).Returns(AgentRunOutcome.Answered);
        _toolCallExtractor.Extract(Arg.Any<IEnumerable<ChatMessage>>())
            .Returns([new ToolCallRecord("call-1", "ping", "{}", "pong", IsError: false)]);

        var response = await CreateHandler().HandleAsync(CreateCommand(), CancellationToken.None);

        response.Answer.ShouldBe("Dermalux is on plan.");
        response.Outcome.ShouldBe(AgentRunOutcome.Answered);
        response.ToolCalls.ShouldBe([new ToolCallResponse("ping", IsError: false)]);

        await _chatClient.Received(1).GetResponseAsync(
            Arg.Is<IEnumerable<ChatMessage>>(messages => HasSystemPromptAndQuestion(messages)),
            Arg.Is<ChatOptions?>(options => UsesSessionToolsAndBudget(options)),
            Arg.Any<CancellationToken>());
        await _session.Received(1).DisposeAsync();
    }

    [Fact]
    public async Task HandleAsync_Should_ReturnLoopLimitMessage_When_LoopEndsWithoutAnswer()
    {
        _chatClient.GetResponseAsync(Arg.Any<IEnumerable<ChatMessage>>(), Arg.Any<ChatOptions?>(), Arg.Any<CancellationToken>())
            .Returns(new ChatResponse(new ChatMessage(ChatRole.Assistant, [new FunctionCallContent("call-9", "ping")])));
        _outcomeResolver.Resolve(Arg.Any<ChatResponse>()).Returns(AgentRunOutcome.LoopLimitReached);

        var response = await CreateHandler().HandleAsync(CreateCommand(), CancellationToken.None);

        response.Outcome.ShouldBe(AgentRunOutcome.LoopLimitReached);
        response.Answer.ShouldContain(_options.MaxIterations.ToString());
    }

    [Fact]
    public async Task HandleAsync_Should_KeepForcedAnswer_When_LoopLimitIsReachedWithText()
    {
        _chatClient.GetResponseAsync(Arg.Any<IEnumerable<ChatMessage>>(), Arg.Any<ChatOptions?>(), Arg.Any<CancellationToken>())
            .Returns(new ChatResponse(new ChatMessage(ChatRole.Assistant, " Partial answer from the data gathered so far. ")));
        _outcomeResolver.Resolve(Arg.Any<ChatResponse>()).Returns(AgentRunOutcome.LoopLimitReached);

        var response = await CreateHandler().HandleAsync(CreateCommand(), CancellationToken.None);

        response.Outcome.ShouldBe(AgentRunOutcome.LoopLimitReached);
        response.Answer.ShouldBe("Partial answer from the data gathered so far.");
    }

    [Fact]
    public async Task HandleAsync_Should_ReturnLimitReached_When_TokenBudgetRunsOut()
    {
        _chatClient.GetResponseAsync(Arg.Any<IEnumerable<ChatMessage>>(), Arg.Any<ChatOptions?>(), Arg.Any<CancellationToken>())
            .Returns<Task<ChatResponse>>(_ => throw new TokenBudgetExceededException(_options.MaxTokensPerRun, _options.MaxTokensPerRun));

        var response = await CreateHandler().HandleAsync(CreateCommand(), CancellationToken.None);

        response.Outcome.ShouldBe(AgentRunOutcome.LimitReached);
        response.Answer.ShouldNotContain("token");
        await _session.Received(1).DisposeAsync();
    }

    [Fact]
    public async Task HandleAsync_Should_ReturnTimedOut_When_ModelDoesNotFinishInTime()
    {
        _chatClient.GetResponseAsync(Arg.Any<IEnumerable<ChatMessage>>(), Arg.Any<ChatOptions?>(), Arg.Any<CancellationToken>())
            .Returns(async callInfo =>
            {
                await Task.Delay(Timeout.InfiniteTimeSpan, callInfo.ArgAt<CancellationToken>(2));
                return new ChatResponse();
            });

        var handling = CreateHandler().HandleAsync(CreateCommand(), CancellationToken.None);
        _clock.Advance(_options.Timeout);
        var response = await handling;

        response.Outcome.ShouldBe(AgentRunOutcome.TimedOut);
    }

    [Fact]
    public async Task HandleAsync_Should_ReturnFailed_When_ToolServerIsUnreachable()
    {
        _toolbox.OpenAsync(Arg.Any<CancellationToken>())
            .Returns<Task<IAgentToolSession>>(_ => throw new HttpRequestException("Connection refused"));

        var response = await CreateHandler().HandleAsync(CreateCommand(), CancellationToken.None);

        response.Outcome.ShouldBe(AgentRunOutcome.Failed);
        response.Answer.ShouldNotContain("Connection refused");
    }

    [Fact]
    public async Task HandleAsync_Should_ReturnFailed_When_CancellationComesFromNeitherCallerNorTimeout()
    {
        _toolbox.OpenAsync(Arg.Any<CancellationToken>())
            .Returns<Task<IAgentToolSession>>(_ => throw new TaskCanceledException("The request was canceled due to the configured HttpClient.Timeout."));

        var response = await CreateHandler().HandleAsync(CreateCommand(), CancellationToken.None);

        response.Outcome.ShouldBe(AgentRunOutcome.Failed);
    }

    [Fact]
    public async Task HandleAsync_Should_Rethrow_When_CallerCancels()
    {
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();
        _toolbox.OpenAsync(Arg.Any<CancellationToken>())
            .Returns<Task<IAgentToolSession>>(callInfo => Task.FromCanceled<IAgentToolSession>(callInfo.Arg<CancellationToken>()));

        await Should.ThrowAsync<OperationCanceledException>(() => CreateHandler().HandleAsync(CreateCommand(), cancellation.Token));
    }

    private static AskAgentCommand CreateCommand()
    {
        return new AskAgentCommand(new ChatMessageRequest(Question));
    }

    private static bool HasSystemPromptAndQuestion(IEnumerable<ChatMessage> messages)
    {
        var list = messages.ToList();

        return list.Count == 2
            && list[0].Role == ChatRole.System && list[0].Text == SystemPrompt
            && list[1].Role == ChatRole.User && list[1].Text == Question;
    }

    private bool UsesSessionToolsAndBudget(ChatOptions? options)
    {
        return options?.Tools is [var tool] && tool == _tool
            && options.AdditionalProperties?.TryGetValue(RunTokenBudget.OptionsKey, out var budget) == true
            && budget is RunTokenBudget { MaxTokens: var maxTokens } && maxTokens == _options.MaxTokensPerRun;
    }

    private AskAgentCommandHandler CreateHandler()
    {
        return new AskAgentCommandHandler(
            _chatClient,
            _toolbox,
            _promptProvider,
            _toolCallExtractor,
            _outcomeResolver,
            Microsoft.Extensions.Options.Options.Create(_options),
            _clock,
            NullLogger<AskAgentCommandHandler>.Instance);
    }
}
