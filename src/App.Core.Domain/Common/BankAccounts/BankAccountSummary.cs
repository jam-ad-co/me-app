using App.Framework.Domain.Entities;

namespace App.Core.Domain.Common.BankAccounts
{
    public class BankAccountSummary : Entity<int> 
    {
        private BankAccountSummary() 
        {
        }

        public BankAccountSummary(int bankId, short financialPeriodId)
        {
            BankId = bankId;
            FinancialPeriodId = financialPeriodId;
            TotalDebits = 0;
            TotalCredits = 0;
        }

        public int BankId { get; private set; }
        public short FinancialPeriodId { get; private set; }
        public decimal TotalDebits { get; private set; }
        public decimal TotalCredits { get; private set; }
        public decimal CurrentBalance => TotalDebits - TotalCredits;
    }
}
