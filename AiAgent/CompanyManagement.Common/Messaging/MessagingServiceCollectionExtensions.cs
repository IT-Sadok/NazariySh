using System.Reflection;
using CompanyManagement.Common.Messaging.Behaviors;
using Microsoft.Extensions.DependencyInjection;

namespace CompanyManagement.Common.Messaging;

public static class MessagingServiceCollectionExtensions
{
    public static IServiceCollection AddMessaging(this IServiceCollection services, params Assembly[] handlerAssemblies)
    {
        ArgumentNullException.ThrowIfNull(handlerAssemblies);

        if (handlerAssemblies.Length == 0)
        {
            throw new ArgumentException("At least one assembly to scan for handlers is required.", nameof(handlerAssemblies));
        }

        services.AddScoped<ISender, Sender>();

        services.Scan(scan => scan.FromAssemblies(handlerAssemblies)
            .AddClasses(classes => classes.AssignableTo(typeof(IQueryHandler<,>)), publicOnly: false)
                .AsImplementedInterfaces()
                .WithScopedLifetime()
            .AddClasses(classes => classes.AssignableTo(typeof(ICommandHandler<>)), publicOnly: false)
                .AsImplementedInterfaces()
                .WithScopedLifetime()
            .AddClasses(classes => classes.AssignableTo(typeof(ICommandHandler<,>)), publicOnly: false)
                .AsImplementedInterfaces()
                .WithScopedLifetime());

        services.TryDecorate(typeof(ICommandHandler<,>), typeof(ValidationCommandHandlerDecorator<,>));
        services.TryDecorate(typeof(ICommandHandler<>), typeof(ValidationCommandBaseHandlerDecorator<>));

        return services;
    }
}
