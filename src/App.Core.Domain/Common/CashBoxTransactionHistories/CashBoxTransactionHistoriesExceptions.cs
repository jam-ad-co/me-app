using App.Framework.Exceptions;

namespace App.Core.Domain.Common.CashBoxTransactionHistories
{
    public static class CashBoxTransactionHistoriesExceptions
    {
        public static ConflictException TypeAndReferenceIdConflictException() =>
            ConflictException.Create("تراکنشی با این شناسه مرجع و نوع از قبل ثبت شده است.");
    }
}
