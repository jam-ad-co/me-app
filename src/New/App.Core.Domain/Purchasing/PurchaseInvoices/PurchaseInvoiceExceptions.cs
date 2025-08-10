using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Purchasing.PurchaseInvoices
{
    public static class PurchaseInvoiceExceptions
    {
        public static FieldConflictException NumberConflictException()
            => FieldConflictException.Create("فاکتور خرید", "شماره");
    }
}
