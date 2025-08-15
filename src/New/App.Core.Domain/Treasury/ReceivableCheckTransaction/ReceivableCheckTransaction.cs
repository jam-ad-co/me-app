using App.Shared.Domain.Entites;

namespace App.Core.Domain.Treasury.ReceivableCheckBankings
{
    public class ReceivableCheckTransaction : VersionableAuditableApplicationAggregateRoot<ReceivableCheckTransaction, long>, IHaveNumber
    {
        public const int DescriptionMaxLength = 1024;
        public const int SecondaryNumberMaxLength = 64;

        private ReceivableCheckTransaction()
        {
        }

        public ReceivableCheckTransaction(long id, long number, string secondaryNumber, long receivableCheckId, 
            ReceivableCheckTransactionType type, int debtorNpodeId, int creditorNodeId, DateOnly issueDate, 
            string description, short fiscalPeriodId)
        {
            ReceivableCheckId = receivableCheckId;
            Type = type;
            DebtorNpodeId = debtorNpodeId;
            CreditorNodeId = creditorNodeId;
            Number = number;
            SecondaryNumber = secondaryNumber;
            IssueDate = issueDate;
            Description = description;
            FiscalPeriodId = fiscalPeriodId;

            RaiseCreatedEvent();
        }

        public long Number { get; private set; }
        public string SecondaryNumber { get; private set; }
        public  long ReceivableCheckId { get; private set; }
        public ReceivableCheckTransactionType Type { get; private set; }
        public int DebtorNpodeId { get; private set; }
        public int CreditorNodeId { get; private set; }
        public DateOnly IssueDate { get; private set; }
        public string Description { get; private set; }
        public short FiscalPeriodId { get; private set; }

        public void Delete() 
        {
            RaiseCreatedEvent();
        }
    }
}
