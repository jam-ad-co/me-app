using App.Framework.Domain.Entities;

namespace App.Core.Domain.Expenses.ExpenseInvoices
{
    public class ExpenseInvoiceClaim : Entity<long>
    {
        public const int KeyMaxLength = 64;
        public const int ValueMaxLenght = 4000;

        private ExpenseInvoiceClaim()
        {
        }

        public ExpenseInvoiceClaim(long expenseInvoiceId, string key, string value)
        {
            ExpenseInvoiceId = expenseInvoiceId;
            Key = key;
            Value = value;
        }

        public long ExpenseInvoiceId { get; private set; }
        public string Key { get; private set; }
        public string Value { get; private set; }

        public void Update(string key, string value)
        {
            Key = key;
            Value = value;
        }
    }
}
