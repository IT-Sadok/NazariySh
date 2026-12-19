using CompanyManagement.Common.Time;
using CompanyManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CompanyManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<CompanyDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString("CompanyManagement")
                ?? throw new InvalidOperationException("ConnectionStrings:CompanyManagement is not configured.");

            options.UseNpgsql(connectionString);
        });

        services.AddSingleton<ITimeProvider, SystemTimeProvider>();

        return services;
    }
}
