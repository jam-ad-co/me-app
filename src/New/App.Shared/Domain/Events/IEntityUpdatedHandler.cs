using App.Framework.Domain.DomainEvents;

namespace App.Shared.Domain.Events
{
    public interface IEntityUpdatedHandler<T> : IDomainEventHandler<EntityUpdated<T>>
    {
    }
}
