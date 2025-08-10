using App.Framework.Domain.Entities;

namespace App.Core.Domain.Entites
{
    public class AuditableVersionedApplicationAggregateRoot<TEntiyt, TKey> : AuditableApplicationAggregateRoot<TEntiyt, TKey>, IHaveVersion
    {
        public int Version { get; private set; }

        public void IncrementVersion()
        {
            Version++;
        }

        public bool IsCurrentVersion(int version)
        {
            return Version == version;
        }
    }
}
