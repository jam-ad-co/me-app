using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Trade.SalesReturnInvoices
{
    public static class SalesReturnInvoiceExceptions
    {
        public static FieldConflictException NumberConflictException()
            => FieldConflictException.Create("فاکتور برگشتی فروش", "شماره");
    }
}
