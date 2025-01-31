using App.Framework.Domain.DomainEvents;

namespace App.Core.Domain.Events
{
    public class EntityDeleted<T> : IDomainEvent
    {
        public EntityDeleted(T entity)
        {
            Entity = entity;
        }

        public T Entity { get; set; }

    }
}
