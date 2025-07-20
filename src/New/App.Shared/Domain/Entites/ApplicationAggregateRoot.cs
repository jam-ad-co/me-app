using App.Shared.Domain.Events;
using App.Framework.Domain.Entities;

namespace App.Shared.Domain.Entites
{
    public class ApplicationAggregateRoot<T, TPrimaryKey> : AggregateRoot<TPrimaryKey>
    {
        protected virtual void RaiseCreatedEvent()
        {
            RaiseDomainEvent(new EntityCreated<T>((T)(object)this));
        }

        protected virtual void RaiseUpdatedEvent()
        {
            RaiseDomainEvent(new EntityUpdated<T>((T)(object)this));
        }

        protected virtual void RaiseDeletedEvent()
        {
            RaiseDomainEvent(new EntityDeleted<T>((T)(object)this));
        }
    }
}
