using CompanyManagement.Common.Mediator;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace BudgetAgent.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var currentAssembly = typeof(DependencyInjection).Assembly;

        services.AddMediator(currentAssembly);
        services.AddValidatorsFromAssembly(currentAssembly, includeInternalTypes: true);

        return services;
    }
}
