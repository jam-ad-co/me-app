namespace App.Shared.Domain.Events
{
    public class EntityDeleted<T> : EntityDomainEvent<T>
    {
        public EntityDeleted(T entity) : base(entity)
        {
        }
    }
}
