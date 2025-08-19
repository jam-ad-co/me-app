using App.Framework.Domain.Entities;

namespace App.Core.Domain.Common.CashDesks
{
    public class CashDeskOpening : Entity<int>
    {
        private CashDeskOpening()
        {
        }

        public CashDeskOpening(int cashDeskId, short fiscalPeriodId, decimal balance, bool isFromClosing)
        {
            CashDeskId = cashDeskId;
            FiscalPeriodId = fiscalPeriodId;
            Balance = balance;
            IsFromClosing = isFromClosing;
        }

        public int CashDeskId { get; private set; }
        public short FiscalPeriodId { get; private set; }
        public decimal Balance { get; private set; }
        public bool IsFromClosing { get; private set; }

        public void Update(decimal balance)
        {
            Balance = balance;
        }
    }
}
