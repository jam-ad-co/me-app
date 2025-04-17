namespace App.Core.Domain.Entites
{
    public interface IAuditableEntity
    {
        short CreatedBy { get; }
        DateTime CreatedAt { get; }
        short ModifiedBy { get; }
        DateTime ModifiedAt { get; }
    }
}
