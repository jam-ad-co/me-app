using App.Framework.Domain.Entities;

namespace App.Core.Domain.Entites
{
    public class VersionedApplicationAggregateRoot<TEntiyt, TKey> : ApplicationAggregateRoot<TEntiyt, TKey>, IHaveVersion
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
