using Microsoft.Extensions.DependencyInjection;
using Scrutor;
using System.Reflection;

namespace App.Framework.DI
{
    public static class ServiceCollectionExtensions 
    {
        public static IServiceCollection RegisterServicesByAttribute(this IServiceCollection services, params Assembly[] assembly)
        {
            services.Scan(source => source.FromAssemblies(assembly)
                .AddClasses(classes => classes.WithAttribute<ServiceRegistrationAttribute>())
                .UsingRegistrationStrategy(RegistrationStrategy.Append)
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

        public static bool IsRegistered(this IServiceCollection services, Type type)
        {
            return services.Any(x => x.ServiceType == type);
        }

        public static bool IsRegistered<TType>(this IServiceCollection services)
        {
            return services.Any(x => x.ServiceType == typeof(TType));
        }

        public static bool RegisterIfNot<TType, TImpl>(this IServiceCollection services, ServiceLifetime lifetime = ServiceLifetime.Singleton)
            where TType : class
            where TImpl : class, TType
        {
            if (services.IsRegistered<TType>())
            {
                return false;
            }

            switch (lifetime)
            {
                case ServiceLifetime.Singleton:
                    services.AddSingleton<TType, TImpl>();
                    break;
                case ServiceLifetime.Scoped:
                    services.AddScoped<TType, TImpl>();
                    break;
                case ServiceLifetime.Transient:
                    services.AddTransient<TType, TImpl>();
                    break;
                default:
                    break;
            }

            return true;
        }

        public static bool RegisterSingletoneIfNot<TType, TImpl>(this IServiceCollection services)
            where TType : class
            where TImpl : class, TType
        {
            return services.RegisterIfNot<TType, TImpl>(ServiceLifetime.Singleton);
        }

        public static bool RegisterScopedIfNot<TType, TImpl>(this IServiceCollection services)
            where TType : class
            where TImpl : class, TType
        {
            return services.RegisterIfNot<TType, TImpl>(ServiceLifetime.Scoped);
        }

        public static bool RegisterTransientIfNot<TType, TImpl>(this IServiceCollection services)
            where TType : class
            where TImpl : class, TType
        {
            return services.RegisterIfNot<TType, TImpl>(ServiceLifetime.Transient);
        }
    }
}
