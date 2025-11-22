namespace App.Shared.ApplicationsServices.ReadModels
{
    public class VersionableAuditableReadModel<TId> : AuditableReadModel<TId>
    {
        public int Version { get; set; }
    }
}
