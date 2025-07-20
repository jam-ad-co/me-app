namespace App.Shared.Domain.Events
{
    public class EntityUpdated<T> : EntityDomainEvent<T>
    {
        public EntityUpdated(T entity) : base(entity)
        {
        }
    }
}
