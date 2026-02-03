using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Expenses.ExpenseInvoices
{
    public class ExpenseInvoiceExceptions 
    {
        public static FieldConflictException NumberConflictException()
            => FieldConflictException.Create("صورت حساب هزینه", "شماره");
    }
}
