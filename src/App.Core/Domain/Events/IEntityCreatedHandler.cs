using App.Framework.Domain.DomainEvents;

namespace App.Core.Domain.Events
{
    public interface IEntityCreatedHandler<T> : IDomainEventHandler<EntityCreated<T>> 
    {
    }
}
