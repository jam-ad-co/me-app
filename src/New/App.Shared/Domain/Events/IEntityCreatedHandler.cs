using App.Framework.Domain.DomainEvents;

namespace App.Shared.Domain.Events
{
    public interface IEntityCreatedHandler<T> : IDomainEventHandler<EntityCreated<T>> 
    {
    }
}
