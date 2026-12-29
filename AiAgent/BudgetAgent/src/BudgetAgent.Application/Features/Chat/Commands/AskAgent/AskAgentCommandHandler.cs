using BudgetAgent.Application.Agent;
using BudgetAgent.Application.Agent.Models;
using BudgetAgent.Application.Agent.Services;
using BudgetAgent.Application.Mapping;
using BudgetAgent.Application.Models.Chat;
using BudgetAgent.Domain.Enums;
using BudgetAgent.Domain.Exceptions;
using BudgetAgent.Domain.Options;
using CompanyManagement.Common.Mediator;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BudgetAgent.Application.Features.Chat.Commands.AskAgent;

internal sealed class AskAgentCommandHandler(
    IChatClient chatClient,
    IAgentToolbox toolbox,
    IPromptProvider promptProvider,
    IToolCallExtractor toolCallExtractor,
    IAgentOutcomeResolver outcomeResolver,
    IOptions<AgentOptions> agentOptions,
    TimeProvider timeProvider,
    ILogger<AskAgentCommandHandler> logger) : ICommandHandler<AskAgentCommand, ChatMessageResponse>
{
    private const string RefusedAnswer = "The agent declined to answer this request.";
    private const string LoopLimitAnswer = "The agent stopped after {0} tool-call rounds without reaching a final answer.";
    private const string LimitReachedAnswer = "The agent reached its usage limit before finishing. Try a narrower question.";
    private const string TimedOutAnswer = "The agent did not finish within {0} seconds.";
    private const string FailedAnswer = "The agent could not complete the request.";

    public async Task<ChatMessageResponse> HandleAsync(AskAgentCommand command, CancellationToken cancellationToken)
    {
        var options = agentOptions.Value;
        var budget = new RunTokenBudget(options.MaxTokensPerRun);

        using var timeout = new CancellationTokenSource(options.Timeout, timeProvider);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeout.Token);

        AgentLoopResult result;

        try
        {
            result = await RunLoopAsync(command.Request.Message, budget, options, linked.Token);
        }
        catch (TokenBudgetExceededException)
        {
            result = new AgentLoopResult(LimitReachedAnswer, AgentRunOutcome.LimitReached, []);
        }
        catch (OperationCanceledException) when (timeout.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
        {
            result = new AgentLoopResult(string.Format(TimedOutAnswer, options.TimeoutInSeconds), AgentRunOutcome.TimedOut, []);
        }
        catch (Exception exception) when (exception is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            logger.LogError(exception, "Agent run failed");
            result = new AgentLoopResult(FailedAnswer, AgentRunOutcome.Failed, []);
        }

        var runUsage = budget.ToUsage();

        logger.LogInformation(
            "Agent run finished with {Outcome} after {ModelCalls} model calls and {ToolCalls} tool calls, using {TotalTokens} tokens",
            result.Outcome,
            runUsage.ModelCalls,
            result.ToolCalls.Count,
            runUsage.TotalTokens);

        return result.ToResponse(runUsage);
    }

    private async Task<AgentLoopResult> RunLoopAsync(
        string userMessage,
        RunTokenBudget budget,
        AgentOptions options,
        CancellationToken cancellationToken)
    {
        await using var session = await toolbox.OpenAsync(cancellationToken);

        var chatOptions = new ChatOptions
        {
            Tools = [.. session.Tools],
            ToolMode = ChatToolMode.Auto,
            AdditionalProperties = new AdditionalPropertiesDictionary { [RunTokenBudget.OptionsKey] = budget }
        };

        List<ChatMessage> messages =
        [
            new(ChatRole.System, promptProvider.BuildSystemPrompt()),
            new(ChatRole.User, userMessage)
        ];

        var response = await chatClient.GetResponseAsync(messages, chatOptions, cancellationToken);
        var outcome = outcomeResolver.Resolve(response);

        return new AgentLoopResult(
            AnswerFor(outcome, response.Text, options),
            outcome,
            toolCallExtractor.Extract(response.Messages));
    }

    private static string AnswerFor(AgentRunOutcome outcome, string text, AgentOptions options)
    {
        return outcome switch
        {
            AgentRunOutcome.Answered => text.Trim(),
            AgentRunOutcome.Refused => string.IsNullOrWhiteSpace(text) ? RefusedAnswer : text.Trim(),
            AgentRunOutcome.LoopLimitReached => string.IsNullOrWhiteSpace(text) ? string.Format(LoopLimitAnswer, options.MaxIterations) : text.Trim(),
            _ => throw new ArgumentOutOfRangeException(nameof(outcome), outcome, null)
        };
    }
}
