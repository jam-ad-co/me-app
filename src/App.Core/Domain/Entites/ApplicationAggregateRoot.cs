using App.Core.Domain.Events;
using App.Framework.Domain.Entities;

namespace App.Core.Domain.Entites
{
    public class BaseAggregateRoot<T> : AggregateRoot<long>, IHaveNumberVersion
    {
        public int Version { get; private set; }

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

    public class VersionedApplicationAggregateRoot<TEntiyt, TKey> : ApplicationAggregateRoot<TEntiyt, TKey>, IHaveNumberVersion
    {
        public int Version { get; private set; }
    }
}
