using App.Framework.Domain.DomainEvents;

namespace App.Core.Domain.Events
{
    public interface IEntityUpdatedHandler<T> : IDomainEventHandler<EntityUpdated<T>>
    {
    }
}
