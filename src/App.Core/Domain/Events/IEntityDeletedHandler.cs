using App.Framework.Domain.DomainEvents;

namespace App.Core.Domain.Events
{
    public interface IEntityDeletedHandler<T> : IDomainEventHandler<EntityCreated<T>>
    {
    }
}
