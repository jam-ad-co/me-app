using App.Shared.Domain;
using App.Shared.Domain.Entites;

namespace App.Core.Domain.Treasury.PayableCheckTransactions
{
    public interface IPayableCheckTransactionRepository : INumberedEntityRepository<PayableCheckTransaction, long>
    {
    }

    public class PayableCheckTransaction : ProcessableAuditableAggregateRoot<PayableCheckTransaction, long>, IHaveNumber
    {
        public PayableCheckTransaction(long id, long number, string secondaryNumber, 
            int detailAccountId, DateOnly issueDate, string description, short fiscalPeriodId)
        {
            Id = id;
            Number = number;
            SecondaryNumber = secondaryNumber;
            DetailAccountId = detailAccountId;
            IssueDate = issueDate;
            Description = description;
            FiscalPeriodId = fiscalPeriodId;
        }

        public long Number { get; private set; }
        public string SecondaryNumber { get; private set; }
        public int DetailAccountId { get; private set; }
        public DateOnly IssueDate { get; private set; }
        public string Description { get; private set; }
        public short FiscalPeriodId { get; private set; }

        public void Delete()
        {
            RaiseDeletedEvent();
        }
    }
}
