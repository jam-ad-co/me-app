namespace App.Shared.Domain.Entites
{
    public class ProcessableAuditableAggregateRoot<TEntiyt, TKey> : VersionableAuditableApplicationAggregateRoot<TEntiyt, TKey>, IHaveProcessedFlags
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
