using BudgetAgent.Application.Agent.Models;
using BudgetAgent.Application.Exceptions;
using Microsoft.Extensions.AI;

namespace BudgetAgent.Infrastructure.Llm;

internal sealed class TokenBudgetChatClient(IChatClient innerClient) : DelegatingChatClient(innerClient)
{
    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var budget = options?.AdditionalProperties?.TryGetValue(RunTokenBudget.OptionsKey, out var value) == true
            ? value as RunTokenBudget
            : null;

        if (budget?.Exhausted == true)
        {
            throw new TokenBudgetExceededException(budget);
        }

        var response = await base.GetResponseAsync(messages, options, cancellationToken);
        budget?.Add(response.Usage);
        return response;
    }
}
