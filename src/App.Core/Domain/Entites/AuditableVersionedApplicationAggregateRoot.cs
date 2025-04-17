using App.Framework.Domain.Entities;

namespace App.Core.Domain.Entites
{
    public class AuditableVersionedApplicationAggregateRoot<TEntiyt, TKey> : AuditableApplicationAggregateRoot<TEntiyt, TKey>, IHaveNumberVersion
    {
        public int Version { get; private set; }
    }
}
