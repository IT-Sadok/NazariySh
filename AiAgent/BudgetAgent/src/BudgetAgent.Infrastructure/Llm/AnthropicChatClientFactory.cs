using Anthropic;
using BudgetAgent.Infrastructure.Options;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;

namespace BudgetAgent.Infrastructure.Llm;

internal sealed class AnthropicChatClientFactory(IOptions<AnthropicOptions> options) : IChatClientFactory
{
    public IChatClient Create()
    {
        var settings = options.Value;

        var client = string.IsNullOrWhiteSpace(settings.ApiKey) ? new AnthropicClient() : new AnthropicClient { ApiKey = settings.ApiKey };
        return client.AsIChatClient(settings.Model, settings.MaxOutputTokens);
    }
}
