using App.Framework.Domain.DomainEvents;

namespace App.Core.Domain.Events
{
    public class EntityUpdated<T> : IDomainEvent
    {
        public EntityUpdated(T entity)
        {
            Entity = entity;
        }

        public T Entity { get; set; }
    }
}
