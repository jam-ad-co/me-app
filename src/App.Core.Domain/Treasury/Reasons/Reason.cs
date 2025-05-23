using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Entites;

namespace App.Core.Domain.Treasury.Reasons
{
    public class Reason : AuditableVersionedApplicationAggregateRoot<Reason, short>
    {
        public string Title { get; set; }
        public short SubsidiaryAccountId { get; set; }
        public DetailedAccountType DetailedAccountType { get; set; }
        public bool IsActive { get; set; }
    }
}
