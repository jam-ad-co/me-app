using App.Shared.Domain.Entites;

namespace App.Core.Domain.Treasury.PayableCheckTransactions
{

    public class PayableCheckTransaction : ProcessableAuditableAggregateRoot<PayableCheckTransaction, long>, IHaveNumber
    {
        public const int SecondaryNumberMaxLength = 64;
        public const int DescriptionMaxLength = 1024;

        private PayableCheckTransaction()
        {
        }

        public PayableCheckTransaction(long id, long number, string secondaryNumber, PayableCheckTransactionType type,
            long payableCheckId, int detailAccountId, DateOnly issueDate, string description, short fiscalPeriodId)
        {
            Id = id;
            Number = number;
            SecondaryNumber = secondaryNumber;
            Type = type;
            PayableCheckId = payableCheckId;
            DetailAccountId = detailAccountId;
            IssueDate = issueDate;
            Description = description;
            FiscalPeriodId = fiscalPeriodId;
        }

        public long Number { get; private set; }
        public string SecondaryNumber { get; private set; }
        public PayableCheckTransactionType Type { get; private set; }
        public long PayableCheckId { get; private set; }
        public int DetailAccountId { get; private set; }
        public DateOnly IssueDate { get; private set; }
        public string Description { get; private set; }
        public short FiscalPeriodId { get; private set; }

        public void Delete()
        {
            RaiseDeletedEvent();
        }
    }

    public enum PayableCheckTransactionType 
    {
        Clear = 1,
        Return = 2
    }
}
