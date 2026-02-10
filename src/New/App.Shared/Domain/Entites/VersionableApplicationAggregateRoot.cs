using App.Framework.Domain.Entities;
using App.Framework.Exceptions;

namespace App.Shared.Domain.Entites
{
    public class VersionableApplicationAggregateRoot<TEntiyt, TKey> : ApplicationAggregateRoot<TEntiyt, TKey>, IHaveVersion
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
