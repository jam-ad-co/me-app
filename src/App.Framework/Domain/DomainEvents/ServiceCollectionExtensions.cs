using Microsoft.Extensions.DependencyInjection;
using Scrutor;
using System.Reflection;

namespace App.Framework.Domain.DomainEvents
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddDomainEventHandlers(this IServiceCollection services, params Assembly[] assembly)
        {
            services.Scan(source => source.FromAssemblies(assembly)
                .AddClasses(classes => classes.AssignableTo(typeof(IDomainEventHandler<>)))
                .UsingRegistrationStrategy(RegistrationStrategy.Append)
                .AsImplementedInterfaces()
                .WithScopedLifetime());

            return services;
        }
    }
}
