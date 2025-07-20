using App.Framework.Domain.DomainEvents;

namespace App.Shared.Domain.Events
{
    public abstract class EntityDomainEvent<T> : IDomainEvent 
    {
        public EntityDomainEvent(T entity)
        {
            Entity = entity;
        }

        public T Entity { get; set; }
    }
}
