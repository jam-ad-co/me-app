using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Treasury.Receipts
{
    public static class ReceiptExceptions 
    {
        public static FieldConflictException NumberConflictException()
            => FieldConflictException.Create("رسید دریافت", "شماره");
    }
}
