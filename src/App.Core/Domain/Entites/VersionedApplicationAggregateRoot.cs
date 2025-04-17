using App.Framework.Domain.Entities;

namespace App.Core.Domain.Entites
{
    public class VersionedApplicationAggregateRoot<TEntiyt, TKey> : ApplicationAggregateRoot<TEntiyt, TKey>, IHaveNumberVersion
    {
        public int Version { get; private set; }
    }
}
