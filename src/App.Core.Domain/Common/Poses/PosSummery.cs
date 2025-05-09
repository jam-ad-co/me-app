using App.Framework.Domain.Entities;

namespace App.Core.Domain.Common.Poses
{
    public class PosSummery : Entity<short>
    {
        private PosSummery()
        {
        }

        public PosSummery(short posId, short financialPeriodId)
        {
            PosId = posId;
            FinancialPeriodId = financialPeriodId;
            TotalDebits = 0;
            TotalCredits = 0;
        }

        public short PosId { get; private set; }
        public short FinancialPeriodId { get; private set; }
        public decimal TotalDebits { get; private set; }
        public decimal TotalCredits { get; private set; }
        public decimal CurrentBalance => TotalDebits - TotalCredits;
    }
}
