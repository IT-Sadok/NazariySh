using BudgetAgent.Application.Agent.Services;
using BudgetAgent.Domain.Options;
using CompanyManagement.Common.Mediator;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BudgetAgent.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        var currentAssembly = typeof(DependencyInjection).Assembly;

        services.AddOptions<AgentOptions>()
            .Bind(configuration.GetSection(AgentOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<PromptOptions>()
            .Bind(configuration.GetSection(PromptOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<IPromptProvider, PromptProvider>();
        services.AddSingleton<IAgentOutcomeResolver, AgentOutcomeResolver>();
        services.AddSingleton<IToolCallExtractor, ToolCallExtractor>();

        services.AddMediator(currentAssembly);
        services.AddValidatorsFromAssembly(currentAssembly, includeInternalTypes: true);

        return services;
    }
}
