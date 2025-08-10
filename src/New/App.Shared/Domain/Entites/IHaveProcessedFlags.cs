namespace App.Shared.Domain.Entites
{
    public interface IHaveProcessedFlags 
    {
        ProcessedFlag ProcessedFlags { get; }
        void MarkProcessed(ProcessedFlag flag);
        void ResetProcessedFlags();
        bool HasProcessed(ProcessedFlag flag);
    }

    [Flags]
    public enum ProcessedFlag
    {
        None = 0,
        Processor1 = 1 << 0,   // 1
        Processor2 = 1 << 1,   // 2
        Processor3 = 1 << 2,   // 4
        Processor4 = 1 << 3,   // 8
        Processor5 = 1 << 4,   // 16
        Processor6 = 1 << 5,   // 32
        Processor7 = 1 << 6,   // 64
        Processor8 = 1 << 7,   // 128
        Processor9 = 1 << 8,   // 256
        Processor10 = 1 << 9   // 512
    }
}
