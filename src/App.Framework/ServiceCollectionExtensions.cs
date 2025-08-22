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

        #region default messages

        public static FrameworkConfiguration SetDefaultMessage(this FrameworkConfiguration frameworkConfiguration, string key, string value) 
        {   
            DefaultMessages.SetMessage(key, value);
            return frameworkConfiguration;
        }

        public static FrameworkConfiguration SetDefaultMessages(this FrameworkConfiguration frameworkConfiguration, Dictionary<string, string> messages)
        {
            foreach (var item in messages)
            {
                DefaultMessages.SetMessage(item.Key, item.Value);
            }
            return frameworkConfiguration;
        }

        public static FrameworkConfiguration SetInternalErrorDefaultMessage(this FrameworkConfiguration frameworkConfiguration, string value)
        {
            DefaultMessages.SetMessage(DefaultMessages.Keys.Errors.Internal, value);
            return frameworkConfiguration;
        }

        public static FrameworkConfiguration SetNotFoundErrorDefaultMessage(this FrameworkConfiguration frameworkConfiguration, string value)
        {
            DefaultMessages.SetMessage(DefaultMessages.Keys.Errors.NotFound, value);
            return frameworkConfiguration;
        }

        public static FrameworkConfiguration SetBadRequestErrorDefaultMessage(this FrameworkConfiguration frameworkConfiguration, string value)
        {
            DefaultMessages.SetMessage(DefaultMessages.Keys.Errors.BadRequest, value);
            return frameworkConfiguration;
        }

        public static FrameworkConfiguration SetUnauthorizedErrorDefaultMessage(this FrameworkConfiguration frameworkConfiguration, string value)
        {
            DefaultMessages.SetMessage(DefaultMessages.Keys.Errors.Unauthorized, value);
            return frameworkConfiguration;
        }

        public static FrameworkConfiguration SetUnprocessableEntityErrorDefaultMessage(this FrameworkConfiguration frameworkConfiguration, string value)
        {
            DefaultMessages.SetMessage(DefaultMessages.Keys.Errors.UnprocessableEntity, value);
            return frameworkConfiguration;
        }

        public static FrameworkConfiguration SetConflictErrorDefaultMessage(this FrameworkConfiguration frameworkConfiguration, string value)
        {
            DefaultMessages.SetMessage(DefaultMessages.Keys.Errors.Conflict, value);
            return frameworkConfiguration;
        }

        public static FrameworkConfiguration SetConcurrencyErrorDefaultMessage(this FrameworkConfiguration frameworkConfiguration, string value)
        {
            DefaultMessages.SetMessage(DefaultMessages.Keys.Errors.Concurrency, value);
            return frameworkConfiguration;
        }

        public static FrameworkConfiguration SetPreconditionFailedDefaultMessage(this FrameworkConfiguration frameworkConfiguration, string value)
        {
            DefaultMessages.SetMessage(DefaultMessages.Keys.Errors.PreconditionFailed, value);
            return frameworkConfiguration;
        }

        #endregion
    }
}
