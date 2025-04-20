using App.Framework.Exceptions;

namespace App.Core.Domain.Common.BankAccountTransactionHistories
{
    public static class BankAccountTransactionHistoryExceptions
    {
        public static ConflictException DuplicateReferenceException() =>
            ConflictException.Create("تراکنشی با این شناسه مرجع و نوع از قبل ثبت شده است.");
    }

}
