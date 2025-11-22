namespace App.Shared.ApplicationsServices.ReadModels
{

    public class AuditableReadModel<TId> : ReadModel<TId>
    {
        public int CreatedById { get; set;  }
        public string CreatedByName { get; set; }
        public DateTime CreatedAt { get; set; }
        public int ModifiedById { get; set; }
        public string ModifiedByName { get; set; }
        public DateTime ModifiedAt { get; set; }
    }
}
