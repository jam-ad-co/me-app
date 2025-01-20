using App.Framework.DI;
using App.Framework.Domain.DomainEvents;
using Microsoft.Extensions.DependencyInjection;

namespace App.Framework
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddFramework(this IServiceCollection services, Action<FrameworkConfiguration> action) 
        {
            var configuration = new FrameworkConfiguration(services);
            action?.Invoke(configuration);

            services.AddDomainEventHandlers(configuration.Assemblies.ToArray());
            services.RegisterServicesByAttribute(configuration.Assemblies.ToArray());

            return services;
        }
    }
}
