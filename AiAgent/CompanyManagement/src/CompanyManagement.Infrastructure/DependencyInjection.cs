using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Repositories;
using CompanyManagement.Infrastructure.Data;
using CompanyManagement.Infrastructure.Repositories;
using CompanyManagement.Infrastructure.Seeding;
using CompanyManagement.Infrastructure.Time;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CompanyManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("CompanyManagement")
            ?? throw new InvalidOperationException("ConnectionStrings:CompanyManagement is not configured.");

        services.AddDbContext<CompanyDbContext>(options => options.UseNpgsql(connectionString));

        services.AddSingleton<ITimeProvider, SystemTimeProvider>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IClientRepository, ClientRepository>();
        services.AddScoped<IBrandRepository, BrandRepository>();
        services.AddScoped<IPurchaseOrderRepository, PurchaseOrderRepository>();
        services.AddScoped<ICampaignRepository, CampaignRepository>();
        services.AddScoped<IDeliveryRepository, DeliveryRepository>();
        services.AddScoped<IInvoiceRepository, InvoiceRepository>();
        services.AddScoped<ISupplierRepository, SupplierRepository>();
        services.AddScoped<IPlacementRepository, PlacementRepository>();
        services.AddScoped<IUserClientRepository, UserClientRepository>();
        services.AddScoped<IExecutedOrderRepository, ExecutedOrderRepository>();

        services.AddSingleton<IOrderExecutionLock, OrderExecutionLock>();
        services.AddScoped<IDatabaseSeeder, DatabaseSeeder>();

        return services;
    }
}
