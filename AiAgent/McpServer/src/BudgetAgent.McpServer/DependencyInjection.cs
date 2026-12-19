using BudgetAgent.McpServer.CompanyApi;
using BudgetAgent.McpServer.Interfaces;
using BudgetAgent.McpServer.Metrics;
using BudgetAgent.McpServer.Options;
using BudgetAgent.McpServer.Services;
using CompanyManagement.Common.Time;
using Microsoft.Extensions.Options;

namespace BudgetAgent.McpServer;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<MetricsOptions>(configuration.GetSection(MetricsOptions.SectionName));

        services.AddSingleton<IEffectivenessCalculator, EffectivenessCalculator>();
        services.AddSingleton<IMetricsCalculator, MetricsCalculator>();

        services.AddScoped<ISnapshotService, SnapshotService>();
        services.AddScoped<IBrandService, BrandService>();
        services.AddScoped<IInvoiceService, InvoiceService>();
        services.AddScoped<IPerformanceService, PerformanceService>();
        services.AddScoped<IProposalService, ProposalService>();
        services.AddScoped<IPurchaseOrderService, PurchaseOrderService>();
        services.AddScoped<ICampaignService, CampaignService>();

        return services;
    }

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ServicesOptions>(configuration.GetSection(ServicesOptions.SectionName));

        services.AddHttpClient<ICompanyApiClient, CompanyApiClient>((sp, client) =>
        {
            var baseUrl = sp.GetRequiredService<IOptions<ServicesOptions>>().Value.CompanyApi
                ?? throw new InvalidOperationException("Services:CompanyApi is not configured.");

            client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/api/");
        });

        services.AddSingleton<ITimeProvider, SystemTimeProvider>();

        return services;
    }
}
