using App.Core.Domain.Exceptions;

namespace App.Core.Domain.Common.Banks
{
    public static class BankExceptions
    {
        public static FieldConflictExceptions BankCodeConflictException() => FieldConflictExceptions.Create("شماره حساب", "کد");

        public static FieldConflictExceptions BankTitleConflictException() => FieldConflictExceptions.Create("شماره حساب", "عنوان");
    }
}
