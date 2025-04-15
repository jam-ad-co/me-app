namespace App.Core.Domain.Core.Sequences
{
    /// <summary>
    /// This is not a real business entity and will use just for creating Ids entities.
    /// </summary>
    public class Sequence
    {
        private Sequence()
        { 
        }

        public string Name { get; private set; }
        public long CurrentValue { get; private set; }
    }
}
