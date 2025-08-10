using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Sales.SalesInvoices
{
    public static class SalesInvoiceExceptions
    {
        public static FieldConflictException NumberConflictException()
            => FieldConflictException.Create("فاکتور فروش", "شماره");
    }
}
