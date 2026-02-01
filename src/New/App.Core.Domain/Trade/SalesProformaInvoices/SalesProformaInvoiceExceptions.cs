using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Trade.SalesProformaInvoices
{
    public class SalesProformaInvoiceExceptions
    {
        public static FieldConflictException NumberConflictException()
            => FieldConflictException.Create("پیش فاکتور فروش", "شماره");
    }
}
