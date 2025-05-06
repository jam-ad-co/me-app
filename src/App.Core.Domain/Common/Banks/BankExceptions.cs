using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Common.Banks
{
    public static class BankExceptions
    {
        public static FieldConflictException BankCodeConflictException() => FieldConflictException.Create("شماره حساب", "کد");

        public static FieldConflictException BankTitleConflictException() => FieldConflictException.Create("شماره حساب", "عنوان");
    }
}
