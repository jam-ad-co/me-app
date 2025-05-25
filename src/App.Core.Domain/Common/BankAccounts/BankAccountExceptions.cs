using App.Core.Domain.Exceptions;
using App.Framework.Exceptions;

namespace App.Core.Domain.Common.BankAccounts
{
    public static class BankAccountExceptions
    {
        public static FieldConflictException BankCodeConflictException() => FieldConflictException.Create("شماره حساب", "کد");

        public static FieldConflictException BankTitleConflictException() => FieldConflictException.Create("شماره حساب", "عنوان");
        public static BadRequestException InvalidBankException() => BadRequestException.Create("بانک انتخاب شده معتبر نیست.");
    }
}
