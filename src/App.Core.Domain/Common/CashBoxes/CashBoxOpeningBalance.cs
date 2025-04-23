using App.Framework.Domain.Entities;

namespace App.Core.Domain.Common.CashBoxes
{
    public class CashBoxOpeningBalance : Entity<short>
    {
        private CashBoxOpeningBalance()
        {
        }

        public CashBoxOpeningBalance(short cashBoxId, short financialPeriodId, decimal openingBalance, DateOnly openingDate, bool isFeedFromClosingOperation)
        {
            CashBoxId = cashBoxId;
            FinancialPeriodId = financialPeriodId;
            OpeningBalance = openingBalance;
            OpeningDate = openingDate;
            IsFeedFromClosingOperation = isFeedFromClosingOperation;
        }

        public short CashBoxId { get; private set; }
        public short FinancialPeriodId { get; private set; }
        public decimal OpeningBalance { get; private set; }
        public bool IsFeedFromClosingOperation { get; private set; }
        public DateOnly OpeningDate { get; private set; }
    }
}
