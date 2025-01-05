using Microsoft.Extensions.DependencyInjection;

namespace App.Framework.Domain.DomainEvents
{
    public class InMemoryDomainEventPublisher : IDomainEventPublisher
    {
        private readonly IServiceProvider serviceProvider;

        public InMemoryDomainEventPublisher(IServiceProvider serviceProvider)
        {
            this.serviceProvider = serviceProvider;
        }

        public void Publish(IDomainEvent domainEvent)
        {
            ArgumentNullException.ThrowIfNull(domainEvent);

            var handlers = getHandlers(domainEvent.GetType());
            foreach (var handler in handlers)
            {
                var method = handler.GetType().GetMethod(nameof(IDomainEventHandler<IDomainEvent>.HandleAsync));
                method?.Invoke(handler, [domainEvent, CancellationToken.None]);
            }
        }

        public async Task PublishAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(domainEvent);

            var handlers = getHandlers(domainEvent.GetType());
            foreach (var handler in handlers)
            {
                var method = handler.GetType().GetMethod(nameof(IDomainEventHandler<IDomainEvent>.HandleAsync));
                if (method != null) 
                {
                    var task = (Task)method.Invoke(handler, [domainEvent, cancellationToken]);
                    await task.ConfigureAwait(false);
                }
            }
        }

        private IEnumerable<object> getHandlers(Type domainEventType) 
        {
            var handlerType = typeof(IDomainEventHandler<>).MakeGenericType(domainEventType);
            return serviceProvider.GetServices(handlerType);
        }
    }
}
