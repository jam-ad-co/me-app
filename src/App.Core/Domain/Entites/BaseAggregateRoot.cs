using App.Core.Domain.Events;
using App.Framework.Domain.Entities;

namespace App.Core.Domain.Entites
{
    public class BaseAggregateRoot<T> : AggregateRoot<long>, IHaveNumberVersion
    {
        public int Version { get; private set; }

        protected virtual void Created()
        {
            RaiseDomainEvent(new EntityCreated<T>((T)(object)this));
        }

        protected virtual void Updated()
        {
            RaiseDomainEvent(new EntityUpdated<T>((T)(object)this));
        }

        protected virtual void Deleted()
        {
            RaiseDomainEvent(new EntityDeleted<T>((T)(object)this));
        }
    }

    public class BaseAggregateRoot<T, TPrimaryKey> : AggregateRoot<TPrimaryKey>, IHaveNumberVersion
    {
        public int Version { get; private set; }

        protected virtual void Created()
        {
            RaiseDomainEvent(new EntityCreated<T>((T)(object)this));
        }

        protected virtual void Updated()
        {
            RaiseDomainEvent(new EntityUpdated<T>((T)(object)this));
        }

        protected virtual void Deleted()
        {
            RaiseDomainEvent(new EntityDeleted<T>((T)(object)this));
        }
    }
}
