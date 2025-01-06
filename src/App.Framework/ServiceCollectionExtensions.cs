using App.Framework.DI;
using Microsoft.Extensions.DependencyInjection;

namespace App.Framework
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddFramework(this IServiceCollection services, Action<FrameworkConfiguration> action) 
        {
            var configuration = new FrameworkConfiguration(services);
            action?.Invoke(configuration);

            return services;
        }

        public static FrameworkConfiguration ConfigureServices(this FrameworkConfiguration configuration) 
        {
            configuration.Services.ConfigureServices(configuration.Assemblies.ToArray());
            return configuration;
        }
    }
}
