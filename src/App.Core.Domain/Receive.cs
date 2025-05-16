using App.Core.Domain.Entites;
using App.Framework.Domain.Entities;

namespace App.Core.Domain
{
    public class Receive : AuditableVersionedApplicationAggregateRoot<Receive, long>
    {
        public long Number { get; set; }
        public DateOnly TransactionDate { get; set; }
        public short FinantialPeriodId { get; set; }
        public decimal TotalAmount { get; set; }
        public long ContextualAccountMappingId { get; set; }
        public long SubsidiaryAccountId { get; set; }
        public long DetailedAccountId { get; set; }
        public List<ReceiveCashe> Cashes = [];
    }

    public class ReceiveCashe : Entity<long>
    {
        public long ReceiveId { get; set; }
        public short PredefinedAccountMappingId { get; set; }
        public short SubsidiaryAccountId { get; set; }
        public long CashBoxId { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
    }
}
