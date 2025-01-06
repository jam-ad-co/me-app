using Microsoft.Extensions.DependencyInjection;

namespace App.Framework.DI
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
    public class ServiceRegistrationAttribute : Attribute 
    {
        public ServiceRegistrationAttribute(Type serviceType, ServiceLifetime lifetime = ServiceLifetime.Transient)
        {
            ServiceType = serviceType;
            Lifetime = lifetime;
        }

        public Type ServiceType { get; }
        public ServiceLifetime Lifetime { get; }
    }
}
