namespace App.Framework.Domain.Entities
{
    public interface IHaveVersion
    {
        public int Version { get; }
        void IncrementVersion();
        bool IsCurrentVersion(int version);
    }
}
