using App.Framework.Domain.Entities;

namespace App.Core.Domain.Common.CashBoxes
{
    public class CashBoxBalanceSnapshot : Entity<int>
    {
        private CashBoxBalanceSnapshot()
        {
        }

        public CashBoxBalanceSnapshot(short cashBoxId, short financialPeriodId)
        {
            CashBoxId = cashBoxId;
            FinancialPeriodId = financialPeriodId;
            TotalDebits = 0;
            TotalCredits = 0;
        }

        public short CashBoxId { get; private set; }
        public short FinancialPeriodId { get; private set; }
        public decimal TotalDebits { get; private set; }
        public decimal TotalCredits { get; private set; }
        public decimal CurrentBalance => TotalDebits - TotalCredits;
    }
}
