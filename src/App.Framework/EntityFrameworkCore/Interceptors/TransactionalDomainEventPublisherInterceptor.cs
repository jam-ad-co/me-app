using App.Framework.Domain.DomainEvents;
using App.Framework.Domain.Entities;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace App.Framework.EntityFrameworkCore.Interceptors
{
    public class TransactionalDomainEventPublisherInterceptor : SaveChangesInterceptor
    {
        private readonly IDomainEventPublisher domainEventPublisher;

        public TransactionalDomainEventPublisherInterceptor(IDomainEventPublisher domainEventPublisher)
        {
            this.domainEventPublisher = domainEventPublisher;
        }

        public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
        {
            var domainEvents = extractDomainEvents(eventData);
            foreach (var domainEvent in domainEvents)
                domainEventPublisher.Publish(domainEvent);

            return base.SavedChanges(eventData, result);
        }

        public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
        {
            var domainEvents = extractDomainEvents(eventData);
            foreach (var domainEvent in domainEvents)
                await domainEventPublisher.PublishAsync(domainEvent, cancellationToken);

            return await base.SavedChangesAsync(eventData, result, cancellationToken);
        }

        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            var domainEvents = extractDomainEvents(eventData);
            foreach (var domainEvent in domainEvents)
                await domainEventPublisher.PublishAsync(domainEvent, cancellationToken);

            return await base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        private List<IDomainEvent> extractDomainEvents(DbContextEventData eventData)
        {
            return eventData.Context.ChangeTracker
                .Entries<IAggregateRoot>()
                .Select(entry => entry.Entity)
                .SelectMany(entry =>
                {
                    List<IDomainEvent> domainEvents = [.. entry.DomainEvents];
                    entry.ClearDomainEvents();
                    return domainEvents;
                })
                .ToList();
        }
    }
}
