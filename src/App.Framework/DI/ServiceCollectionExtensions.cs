using Microsoft.Extensions.DependencyInjection;
using Scrutor;
using System.Reflection;

namespace App.Framework.DI
{
    public static class ServiceCollectionExtensions 
    {
        public static IServiceCollection ConfigureServices(this IServiceCollection services, params Assembly[] assembly)
        {
            services.Scan(source => source.FromAssemblies(assembly)
                .AddClasses(classes => classes.WithoutAttribute<ServiceRegistrationAttribute>())
                .UsingRegistrationStrategy(RegistrationStrategy.Skip)
                .As(type =>
                {
                    var attribute = type.GetCustomAttribute<ServiceRegistrationAttribute>();
                    return [attribute.ServiceType];
                })
                .WithLifetime(type =>
                {
                    var attribute = type.GetCustomAttribute<ServiceRegistrationAttribute>();
                    return attribute.Lifetime;
                }));

            return services;
        }
    }
}
