namespace App.Shared.Domain.Entites
{
    public class AuditableApplicationAggregateRoot<T, TPrimaryKey> : ApplicationAggregateRoot<T, TPrimaryKey>, IAuditableEntity
    {
        public short CreatedBy { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public short ModifiedBy { get; private set; }
        public DateTime ModifiedAt { get; private set; }
    }
}
