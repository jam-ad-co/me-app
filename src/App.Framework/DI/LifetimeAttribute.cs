namespace App.Framework.DI
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class LifetimeAttribute<T> : Attribute 
    {
        public Type InjectionType => typeof(T);
        public ServiceLifetime Lifetime { get; }

        public LifetimeAttribute(ServiceLifetime lifetime = ServiceLifetime.Transient)
        {
            Lifetime = lifetime;
        }
    }
}
