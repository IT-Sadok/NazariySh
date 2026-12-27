using Anthropic;
using BudgetAgent.Application.Agent;
using BudgetAgent.Domain.Options;
using BudgetAgent.Infrastructure.Http;
using BudgetAgent.Infrastructure.Llm;
using BudgetAgent.Infrastructure.Mcp;
using BudgetAgent.Infrastructure.Mcp.ToolResultNormalizer;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BudgetAgent.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<AnthropicOptions>()
            .Bind(configuration.GetSection(AnthropicOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<ServicesOptions>()
            .Bind(configuration.GetSection(ServicesOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton(TimeProvider.System);

        services.AddChatClient(CreateAnthropicClient)
            .Use((innerClient, serviceProvider) => new FunctionInvokingChatClient(
                innerClient,
                serviceProvider.GetService<ILoggerFactory>(),
                serviceProvider)
            {
                MaximumIterationsPerRequest = serviceProvider.GetRequiredService<IOptions<AgentOptions>>().Value.MaxIterations
            })
            .Use(innerClient => new TokenBudgetChatClient(innerClient));

        services.AddHttpClient(HttpClientNames.Mcp);
        services.AddSingleton<IMcpClientFactory, McpClientFactory>();
        services.AddSingleton<IToolResultNormalizer, ToolResultNormalizer>();
        services.AddSingleton<IAgentToolbox, McpToolbox>();

        return services;
    }

    private static IChatClient CreateAnthropicClient(IServiceProvider serviceProvider)
    {
        var options = serviceProvider.GetRequiredService<IOptions<AnthropicOptions>>().Value;

        var client = string.IsNullOrWhiteSpace(options.ApiKey)
            ? new AnthropicClient()
            : new AnthropicClient { ApiKey = options.ApiKey };

        return client.AsIChatClient(options.Model, options.MaxOutputTokens);
    }
}
