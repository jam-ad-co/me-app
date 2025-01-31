using App.Framework.Domain.DomainEvents;

namespace App.Core.Domain.Events
{
    public class EntityCreated<T> : IDomainEvent
    {
        public EntityCreated(T entity)
        {
            Entity = entity;
        }

        public T Entity { get; set; }
    }
}
