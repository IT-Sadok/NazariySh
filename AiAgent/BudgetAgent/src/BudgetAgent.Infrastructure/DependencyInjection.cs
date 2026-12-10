using Anthropic;
using BudgetAgent.Application.Agent;
using BudgetAgent.Application.Audit;
using BudgetAgent.Application.Budget;
using BudgetAgent.Application.Common;
using BudgetAgent.Application.Execution;
using BudgetAgent.Application.Notifications;
using BudgetAgent.Application.Options;
using BudgetAgent.Application.Proposals;
using BudgetAgent.Infrastructure.Audit;
using BudgetAgent.Infrastructure.Auth;
using BudgetAgent.Infrastructure.CompanyApi;
using BudgetAgent.Infrastructure.Http;
using BudgetAgent.Infrastructure.Llm;
using BudgetAgent.Infrastructure.Mcp;
using BudgetAgent.Infrastructure.Options;
using BudgetAgent.Infrastructure.Persistence;
using CompanyManagement.Common.Time;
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
        services.Configure<AnthropicOptions>(configuration.GetSection(AnthropicOptions.SectionName));
        services.Configure<ServicesOptions>(configuration.GetSection(ServicesOptions.SectionName));
        services.Configure<AuditOptions>(configuration.GetSection(AuditOptions.SectionName));
        services.Configure<SystemAgentOptions>(configuration.GetSection(SystemAgentOptions.SectionName));

        services
            .AddChatClient(CreateAnthropicClient)
            .Use((inner, sp) => new FunctionInvokingChatClient(inner, sp.GetService<ILoggerFactory>(), sp)
            {
                MaximumIterationsPerRequest = sp.GetRequiredService<IOptions<AgentOptions>>().Value.MaxIterations
            })
            .Use(inner => new TokenBudgetChatClient(inner))
            .UseLogging();

        services.AddHttpClient(HttpClientNames.Mcp);
        services.AddSingleton<IMcpClientFactory, McpClientFactory>();
        services.AddSingleton<IAgentToolbox, McpToolbox>();
        services.AddSingleton<IBudgetDataReader, McpBudgetDataReader>();

        services.AddTransient<BearerTokenHandler>();
        services.AddHttpClient(HttpClientNames.CompanyApi, ConfigureCompanyApiClient).AddHttpMessageHandler<BearerTokenHandler>();
        services.AddHttpClient(HttpClientNames.CompanyAuth, ConfigureCompanyApiClient);
        services.AddSingleton<ISystemTokenProvider, SystemTokenProvider>();
        services.AddSingleton<ICompanyOrderGateway, CompanyApiOrderGateway>();

        services.AddSingleton<ITimeProvider, SystemTimeProvider>();
        services.AddSingleton<IAuditLog, AuditLog>();
        services.AddSingleton<INotificationStore, InMemoryNotificationStore>();
        services.AddSingleton<IProposalStore, InMemoryProposalStore>();

        return services;
    }

    private static void ConfigureCompanyApiClient(IServiceProvider serviceProvider, HttpClient client)
    {
        var baseUrl = serviceProvider.GetRequiredService<IOptions<ServicesOptions>>().Value.CompanyApi;
        client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/api/");
    }

    private static IChatClient CreateAnthropicClient(IServiceProvider serviceProvider)
    {
        var settings = serviceProvider.GetRequiredService<IOptions<AnthropicOptions>>().Value;

        var client = string.IsNullOrWhiteSpace(settings.ApiKey) ? new AnthropicClient() : new AnthropicClient { ApiKey = settings.ApiKey };
        return client.AsIChatClient(settings.Model, settings.MaxOutputTokens);
    }
}
