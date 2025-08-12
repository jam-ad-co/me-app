using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Common.BankAccounts
{
    public static class BankAccountExceptions
    {
        public static FieldConflictException BankAccountCodeConflictException() 
            => FieldConflictException.Create("شماره حساب", "کد");

        public static FieldConflictException BankAccountTitleConflictException() 
            => FieldConflictException.Create("شماره حساب", "عنوان");
    }
}
