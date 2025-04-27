using App.Framework.Exceptions;

namespace App.Core.Domain.Common.BankTransactionHistories
{
    public static class BankTransactionHistoryExceptions
    {
        public static ConflictException DuplicateReferenceException() => ConflictException.Create("تراکنشی با این شناسه مرجع و نوع از قبل ثبت شده است.");
    }
}
