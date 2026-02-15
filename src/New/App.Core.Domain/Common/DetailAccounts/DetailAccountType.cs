using App.Framework.Extensions.Enums;

namespace App.Core.Domain.Common.DetailAccounts
{
    public enum DetailAccountType 
    {
        [Title("صندوق")]
        CashDesk = 1,

        [Title("حساب بانکی")]
        BankAccount = 2,

        [Title("کارتخوان")]
        Pos = 4,

        [Title("طرف حساب")]
        Party = 8,

        [Title("مرکز هزینه")]
        Expense = 16
    }
}
