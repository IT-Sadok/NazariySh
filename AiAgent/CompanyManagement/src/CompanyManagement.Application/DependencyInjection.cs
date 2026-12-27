using CompanyManagement.Application.Interfaces;
using CompanyManagement.Application.Services;
using CompanyManagement.Common.Mediator;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace CompanyManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var currentAssembly = typeof(DependencyInjection).Assembly;

        services.AddMediator(currentAssembly);
        services.AddScoped<IAuthTokenService, AuthTokenService>();

        services.AddValidatorsFromAssembly(currentAssembly, includeInternalTypes: true);

        return services;
    }
}
