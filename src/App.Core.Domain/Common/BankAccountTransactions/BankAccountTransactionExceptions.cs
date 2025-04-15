using App.Framework.Exceptions;

namespace App.Core.Domain.Common.BankAccountTransactions
{
    public static class BankAccountTransactionExceptions
    {
        public static ConflictException DuplicateReferenceException() =>
            new ConflictException("تراکنشی با این شناسه مرجع و نوع از قبل ثبت شده است.");
    }

}
