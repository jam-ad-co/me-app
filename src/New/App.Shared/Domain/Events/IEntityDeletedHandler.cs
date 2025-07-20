using App.Framework.Domain.DomainEvents;

namespace App.Shared.Domain.Events
{
    public interface IEntityDeletedHandler<T> : IDomainEventHandler<EntityDeleted<T>>
    {
    }
}
