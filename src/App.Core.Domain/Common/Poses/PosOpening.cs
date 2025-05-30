using App.Framework.Domain.Entities;

namespace App.Core.Domain.Common.Poses
{
    public class PosOpening : Entity<short> 
    {
        private PosOpening()
        {
        }

        public PosOpening(int posId, short financialPeriodId, decimal openingBalance, bool isFeedFromClosingOperation, DateOnly openingDate)
        {
            PosId = posId;
            FinancialPeriodId = financialPeriodId;
            OpeningBalance = openingBalance;
            IsFeedFromClosingOperation = isFeedFromClosingOperation;
            OpeningDate = openingDate;
        }

        public int PosId { get; private set; }
        public short FinancialPeriodId { get; private set; }
        public decimal OpeningBalance { get; private set; }
        public bool IsFeedFromClosingOperation { get; private set; }
        public DateOnly OpeningDate { get; private set; }
    }
}
