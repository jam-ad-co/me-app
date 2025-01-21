using App.Framework.DI;
using App.Framework.Domain.DomainEvents;
using Microsoft.Extensions.DependencyInjection;

namespace App.Framework
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddFramework(this IServiceCollection services, Action<FrameworkConfiguration> configure) 
        {
            var configuration = new FrameworkConfiguration(services);
            configure?.Invoke(configuration);

            services.AddDomainEventHandlers(configuration.Assemblies.ToArray());
            services.RegisterServicesByAttribute(configuration.Assemblies.ToArray());

            return services;
        }
    }
}
