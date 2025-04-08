namespace App.Core.Domain.Events
{
    public class EntityDeleted<T> : EntityDomainEvent<T>
    {
        public EntityDeleted(T entity) : base(entity)
        {
        }
    }
}
