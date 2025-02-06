using App.Framework.Domain.DomainEvents;

namespace App.Framework.Domain.Entities
{
    public interface IAggregateRoot : IEntity
    {
        public IEnumerable<IDomainEvent> DomainEvents { get; }
        public void ClearDomainEvents();
        public void RaiseDomainEvent(IDomainEvent domainEvent);
    }

    public abstract class AggregateRoot<TPrimaryKey> : Entity<TPrimaryKey>, IAggregateRoot
    {
        private readonly List<IDomainEvent> domainEvents = [];
        public IEnumerable<IDomainEvent> DomainEvents => domainEvents;

        public void ClearDomainEvents()
        {
            domainEvents.Clear();
        }

        public void RaiseDomainEvent(IDomainEvent domainEvent)
        {
            domainEvents.Add(domainEvent); ;
        }
    }
}
