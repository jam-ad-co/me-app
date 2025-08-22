using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Treasury.Receipts
{
    public static class ReceiptExceptions 
    {
        public static FieldConflictException NumberConflictException()
            => FieldConflictException.Create("رسید دریافت", "شماره");

        public static BusinessException InvalidLineForOpeningReceipt()
            => BusinessException.Create("در دریافت استقراری فقط امکان دریافت چک وجود دارد.");

        public static BusinessException OpeningReceiptNotInFirstPeriodException()
            => BusinessException.Create("فقط در ادوین دوره مالی امکان ثبت دریافت استقراری وجود دارد.");
    }
}
