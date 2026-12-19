using BudgetAgent.Application.Agent;
using BudgetAgent.Application.Execution;
using BudgetAgent.Application.Monitoring;
using BudgetAgent.Application.Options;
using BudgetAgent.Application.Policy;
using BudgetAgent.Application.Proposals;
using BudgetAgent.Domain.Grounding;
using BudgetAgent.Domain.Options;
using BudgetAgent.Domain.Policy;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BudgetAgent.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<AgentOptions>(configuration.GetSection(AgentOptions.SectionName));
        services.Configure<PolicyOptions>(configuration.GetSection(PolicyOptions.SectionName));
        services.Configure<PromptOptions>(configuration.GetSection(PromptOptions.SectionName));

        services.AddSingleton<IPolicyState, PolicyState>();
        services.AddSingleton<IPolicyEngine, PolicyEngine>();
        services.AddSingleton<IConfidenceCalculator, ConfidenceCalculator>();
        services.AddSingleton<IBaselineRecommender, BaselineRecommender>();
        services.AddSingleton<INumberGroundingValidator, NumberGroundingValidator>();

        services.AddSingleton<IPromptProvider, PromptProvider>();
        services.AddScoped<IProposalExecutor, ProposalExecutor>();
        services.AddScoped<IProposalService, ProposalService>();
        services.AddSingleton<IToolCallExtractor, ToolCallExtractor>();
        services.AddSingleton<IActionDraftParser, ActionDraftParser>();
        services.AddSingleton<IAnswerGroundingService, AnswerGroundingService>();
        services.AddSingleton<IConversationRunner, ConversationRunner>();
        services.AddScoped<IRunProposalHandler, RunProposalHandler>();
        services.AddScoped<IAgentRunner, AgentRunner>();
        services.AddScoped<IMonitoringService, MonitoringService>();

        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        return services;
    }
}
