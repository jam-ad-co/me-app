using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Common.BankAccounts
{
    public static class BankAccountExceptions
    {
        public static FieldConflictExceptions BankAccountCodeConflictException()
            => FieldConflictExceptions.Create("شماره حساب", "کد");
    }
}
