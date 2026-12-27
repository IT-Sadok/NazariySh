using CompanyManagement.Application.Interfaces;

namespace CompanyManagement.Api.Extensions;

public static class ApplicationBuilderExtensions
{
    public static async Task<IApplicationBuilder> InitializeDatabaseAsync(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();

        var applicationLifetime = scope.ServiceProvider.GetRequiredService<IHostApplicationLifetime>();
        var seeder = scope.ServiceProvider.GetRequiredService<IDatabaseSeeder>();

        await seeder.InitializeAsync(applicationLifetime.ApplicationStopping);

        return app;
    }
}
