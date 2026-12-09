using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Services;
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

        services.AddScoped<IOrderLedger, OrderLedger>();
        services.AddScoped<ICampaignBudgetService, CampaignBudgetService>();
        services.AddScoped<IPlacementOrderService, PlacementOrderService>();
        services.AddScoped<ISupplierSwitchService, SupplierSwitchService>();

        services.AddScoped<IDemoDataService, DemoDataService>();

        return services;
    }
}
