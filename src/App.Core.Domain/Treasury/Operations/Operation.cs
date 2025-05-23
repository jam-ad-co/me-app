using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Entites;

namespace App.Core.Domain.Treasury.Operations
{
    public class Operation : AuditableVersionedApplicationAggregateRoot<Operation, short>
    {
        public string Title { get; set; }
        public FinancialTransactionType TransactionType { get; set; }
        public InstrumentType InstrumentType { get; set; }
        public short SubsidiaryAccountId { get; set; }
        public DetailedAccountType DetailedAccountType { get; set; }
        public bool IsActive { get; set; }
    }

    public enum FinancialTransactionType
    {
        Receipt = 1,
        Payment = 2
    }

    public enum InstrumentType
    {
        Cash = 1,
        Bank = 2,
        Cheque = 3,
    }
}
