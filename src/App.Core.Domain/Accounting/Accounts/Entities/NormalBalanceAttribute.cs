namespace App.Core.Domain.Accounting.Accounts.Entities
{
    public class NormalBalanceAttribute : Attribute
    {
        public NormalBalanceAttribute(AccountNormalBalance normalBalance)
        {
            NormalBalance = normalBalance;
        }

        public AccountNormalBalance NormalBalance { get; set; }
    }
}
