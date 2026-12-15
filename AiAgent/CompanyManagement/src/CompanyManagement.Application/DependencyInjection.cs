using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Services;
using CompanyManagement.Application.Utilities;
using CompanyManagement.Application.Validation;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace CompanyManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IClientService, ClientService>();
        services.AddScoped<IBrandService, BrandService>();
        services.AddScoped<IPoBalanceService, PoBalanceService>();
        services.AddScoped<IPurchaseOrderService, PurchaseOrderService>();
        services.AddScoped<ICampaignService, CampaignService>();
        services.AddScoped<IDeliveryService, DeliveryService>();
        services.AddScoped<IInvoiceService, InvoiceService>();
        services.AddScoped<ISupplierService, SupplierService>();
        services.AddScoped<IPlacementService, PlacementService>();
        services.AddScoped<IUserAccessService, UserAccessService>();

        services.AddSingleton<ICommittedSpendCalculator, CommittedSpendCalculator>();
        services.AddSingleton<ISpendValidator, SpendValidator>();

        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<ICampaignBudgetService, CampaignBudgetService>();
        services.AddScoped<IPlacementOrderService, PlacementOrderService>();
        services.AddScoped<ISupplierSwitchService, SupplierSwitchService>();

        services.AddScoped<IDemoDataService, DemoDataService>();

        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        return services;
    }
}
