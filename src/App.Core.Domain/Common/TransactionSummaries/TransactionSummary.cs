using App.Core.Domain.Entites;

namespace App.Core.Domain.Common.TransactionSummaries
{
    public class TransactionSummary : ApplicationAggregateRoot<TransactionSummary, long>
    {
        private TransactionSummary()
        {
        }

        public TransactionSummary(long id, int detailedAccountId, short financialPeriodId, decimal totalDebits, decimal totalCredits)
        {
            Id = id;
            DetailedAccountId = detailedAccountId;
            FinancialPeriodId = financialPeriodId;
            TotalDebits = totalDebits;
            TotalCredits = totalCredits;
        }

        public int DetailedAccountId { get; private set; }
        public short FinancialPeriodId { get; private set; }
        public decimal TotalDebits { get; private set; }
        public decimal TotalCredits { get; private set; }
        public decimal CurrentBalance => TotalDebits - TotalCredits;
    }
}
