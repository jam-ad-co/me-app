using App.Framework.Domain.Entities;

namespace App.Core.Domain.Common.BankAccounts
{
    public class BankAccountOpening : Entity<int> 
    {
        private BankAccountOpening()
        {
        }

        public BankAccountOpening(int bankAccountId, short fiscalPeriodId, decimal balance, bool isFromClosing)
        {
            BankAccountId = bankAccountId;
            FiscalPeriodId = fiscalPeriodId;
            Balance = balance;
            IsFromClosing = isFromClosing;
        }

        public int BankAccountId { get; private set; }
        public short FiscalPeriodId { get; private set; }
        public decimal Balance { get; private set; }
        public bool IsFromClosing { get; private set; }

        public void Update(decimal balance) 
        {
            Balance = balance;
        }
    }
}
