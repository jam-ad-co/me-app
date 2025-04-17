using App.Core.Domain.Events;
using App.Framework.Domain.Entities;

namespace App.Core.Domain.Entites
{
    [Obsolete("Use VersionedApplicationAggregateRoot<T, TKey> insted of BaseAggregateRoot.")]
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

    public class AuditableApplicationAggregateRoot<T, TPrimaryKey> : ApplicationAggregateRoot<T, TPrimaryKey>, IAuditableEntity
    {
        public short CreatedBy { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public short ModifiedBy { get; private set; }
        public DateTime ModifiedAt { get; private set; }
    }

    public class VersionedApplicationAggregateRoot<TEntiyt, TKey> : ApplicationAggregateRoot<TEntiyt, TKey>, IHaveNumberVersion
    {
        public int Version { get; private set; }
    }

    public class AuditableVersionedApplicationAggregateRoot<TEntiyt, TKey> : AuditableApplicationAggregateRoot<TEntiyt, TKey>, IHaveNumberVersion
    {
        public int Version { get; private set; }
    }
}
