using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Trade.PurchaseReturnInvoices
{
    public static class PurchaseReturnInvoiceExceptions
    {
        public static FieldConflictException NumberConflictException()
            => FieldConflictException.Create("فاکتور برگشتی خرید", "شماره");
    }
}
