using App.Framework.Domain.Entities;

namespace App.Shared.Domain.Entites
{
    public class AuditableVersionedApplicationAggregateRoot<TEntiyt, TKey> : AuditableApplicationAggregateRoot<TEntiyt, TKey>, IHaveNumberVersion
    {
        public int Version { get; private set; }
    }

    public class ProcessableAuditableAggregateRoot<TEntiyt, TKey> : AuditableVersionedApplicationAggregateRoot<TEntiyt, TKey>, IHaveProcessedFlags
    {
        public ProcessedFlag ProcessedFlags { get; private set; }

        public void MarkProcessed(ProcessedFlag flag)
        {
            ProcessedFlags |= flag;
        }

        public void ResetProcessedFlags()
        {
            ProcessedFlags = ProcessedFlag.None;
        }

        public bool HasProcessed(ProcessedFlag flag)
        {
            return (ProcessedFlags & flag) == flag;
        }
    }
}
