using App.Framework.Domain.Entities;

namespace App.Core.Domain.Common.BankAccounts
{
    public class BankAccountOpening : Entity<int> 
    {
        private BankAccountOpening() 
        {
        }

        public BankAccountOpening(int bankId, short financialPeriodId, decimal openingBalance, bool isFeedFromClosingOperation, DateOnly openingDate)
        {
            BankId = bankId;
            FinancialPeriodId = financialPeriodId;
            OpeningBalance = openingBalance;
            IsFeedFromClosingOperation = isFeedFromClosingOperation;
            OpeningDate = openingDate;
        }

        public int BankId { get; private set; }
        public short FinancialPeriodId { get; private set; }
        public decimal OpeningBalance { get; private set; }
        public bool IsFeedFromClosingOperation { get; private set; }
        public DateOnly OpeningDate { get; private set; }
    }
}
