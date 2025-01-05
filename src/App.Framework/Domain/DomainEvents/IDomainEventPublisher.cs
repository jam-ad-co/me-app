using System.Collections.Concurrent;

namespace App.Framework.Domain.DomainEvents
{
    public interface IDomainEventPublisher
    {
        void Publish(IDomainEvent domainEvent);
        Task PublishAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default);
    }
}
