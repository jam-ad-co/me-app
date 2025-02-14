using App.Framework.Extensions.Enums;

namespace App.Core.Domain.Accounting.Accounts.Entities
{
    public enum AccountType
    {
        [Title("ترازنامه‌ای - دارایی")]
        [NormalBalance(AccountNormalBalance.Debit)]
        Asset = 1,

        [Title("ترازنامه‌ای - بدهی")]
        [NormalBalance(AccountNormalBalance.Credit)]
        Liability = 2,

        [Title("ترازنامه‌ای - سرمایه")]
        [NormalBalance(AccountNormalBalance.Credit)]
        Equity = 3,

        [Title("موقت - درآمد")]
        [NormalBalance(AccountNormalBalance.Credit)]
        Revenue = 4,

        [Title("موقت - هزینه")]
        [NormalBalance(AccountNormalBalance.Debit)]
        Expense = 5 
    }
}
