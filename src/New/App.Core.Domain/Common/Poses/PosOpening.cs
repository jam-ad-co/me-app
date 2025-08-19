using App.Framework.Domain.Entities;

namespace App.Core.Domain.Common.Poses
{
    public class PosOpening : Entity<int>
    {
        private PosOpening()
        {
        }

        public PosOpening(int posId, short fiscalPeriodId, decimal balance, bool isFromClosing)
        {
            PosId = posId;
            FiscalPeriodId = fiscalPeriodId;
            Balance = balance;
            IsFromClosing = isFromClosing;
        }

        public int PosId { get; private set; }
        public short FiscalPeriodId { get; private set; }
        public decimal Balance { get; private set; }
        public bool IsFromClosing { get; private set; }
    }
}
