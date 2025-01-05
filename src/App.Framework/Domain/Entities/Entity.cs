using App.Framework.Domain.DomainEvents;

namespace App.Framework.Domain.Entities
{
    public interface IEntity 
    {
        public IEnumerable<IDomainEvent> DomainEvents { get; }
        public void ClearDomainEvents();
        public void RaiseDomainEvent(IDomainEvent domainEvent);
    }
    public abstract class Entity<TPrimaryKey> : IEntity
    {
        private readonly List<IDomainEvent> domainEvents = [];
        public IEnumerable<IDomainEvent> DomainEvents => domainEvents;

        public TPrimaryKey Id { get; protected set; }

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
