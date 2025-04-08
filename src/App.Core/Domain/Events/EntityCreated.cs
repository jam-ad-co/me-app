namespace App.Core.Domain.Events
{
    public class EntityCreated<T> : EntityDomainEvent<T>
    {
        public EntityCreated(T entity) : base(entity)
        {
        }
    }
}
